using System.Linq;
using FoodCampus.Application.DTOs;
using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.Mappers;

public static class FoodMapper
{
    public static Restaurante ToEntity(this RegistrarRestauranteDto dto) => new()
    {
        Nombre = dto.Nombre,
        Especialidad = dto.Especialidad,
        HorarioApertura = dto.HorarioApertura,
        HorarioCierre = dto.HorarioCierre
    };

    public static RestauranteDto ToDto(this Restaurante entity) => new(
        entity.Id,
        entity.Nombre,
        entity.Especialidad,
        entity.HorarioApertura,
        entity.HorarioCierre
    );

    public static Pedido ToEntity(this RegistrarPedidoDto dto) => new()
    {
        IdUsuario = dto.IdUsuario,
        CostoEnvio = dto.CostoEnvio,
        Detalles = dto.Detalles.Select(d => new DetallePedido
        {
            IdPlatillo = d.IdPlatillo,
            Cantidad = d.Cantidad,
            Subtotal = d.Subtotal
        }).ToList()
    };

    public static PedidoDto ToDto(this Pedido entity) => new(
        entity.IdPedido,
        entity.IdUsuario,
        entity.FechaHora,
        entity.CostoEnvio,
        entity.Detalles.Select(d => new DetallePedidoDto(
            d.IdDetalle,
            d.IdPedido,
            d.IdPlatillo,
            d.Cantidad,
            d.Subtotal
        )).ToList()
    );
}
