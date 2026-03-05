using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using FoodCampus.Application.Interfaces;
using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Models;
using FoodCampus.Infrastructure.Persistence;

namespace FoodCampus.Infrastructure.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly DbConnectionFactory _db;

    public PedidoRepository(DbConnectionFactory db) => _db = db;

    public async Task<int> AddAsync(Pedido pedido)
    {
        using var conn = _db.CreateConnection();
        conn.Open();
        using var transaction = conn.BeginTransaction();

        try
        {
            const string sqlPedido = @"
                INSERT INTO Pedido (IdUsuario, FechaHora, CostoEnvio)
                VALUES (@IdUsuario, @FechaHora, @CostoEnvio);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            var idPedido = await conn.ExecuteScalarAsync<int>(sqlPedido, pedido, transaction);

            const string sqlDetalle = @"
                INSERT INTO DetallePedido (IdPedido, IdPlatillo, Cantidad, Subtotal)
                VALUES (@IdPedido, @IdPlatillo, @Cantidad, @Subtotal);";

            foreach (var detalle in pedido.Detalles)
            {
                detalle.IdPedido = idPedido;
                await conn.ExecuteAsync(sqlDetalle, detalle, transaction);
            }

            transaction.Commit();
            return idPedido;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<IEnumerable<Pedido>> GetByUsuarioAsync(int idUsuario)
    {
        const string sql = @"
            SELECT p.*, d.* 
            FROM Pedido p 
            LEFT JOIN DetallePedido d ON p.IdPedido = d.IdPedido 
            WHERE p.IdUsuario = @idUsuario";

        using var conn = _db.CreateConnection();
        var pedidoDictionary = new Dictionary<int, Pedido>();

        var list = await conn.QueryAsync<PedidoEntity, DetallePedidoEntity, Pedido>(
            sql,
            (pedidoEntity, detalleEntity) =>
            {
                if (!pedidoDictionary.TryGetValue(pedidoEntity.IdPedido, out var pedido))
                {
                    pedido = new Pedido
                    {
                        IdPedido = pedidoEntity.IdPedido,
                        IdUsuario = pedidoEntity.IdUsuario,
                        FechaHora = pedidoEntity.FechaHora,
                        CostoEnvio = pedidoEntity.CostoEnvio,
                        Detalles = new List<DetallePedido>()
                    };
                    pedidoDictionary.Add(pedido.IdPedido, pedido);
                }

                if (detalleEntity != null)
                {
                    pedido.Detalles.Add(new DetallePedido
                    {
                        IdDetalle = detalleEntity.IdDetalle,
                        IdPedido = detalleEntity.IdPedido,
                        IdPlatillo = detalleEntity.IdPlatillo,
                        Cantidad = detalleEntity.Cantidad,
                        Subtotal = detalleEntity.Subtotal
                    });
                }

                return pedido;
            },
            new { idUsuario },
            splitOn: "IdDetalle"
        );

        return pedidoDictionary.Values;
    }
}
