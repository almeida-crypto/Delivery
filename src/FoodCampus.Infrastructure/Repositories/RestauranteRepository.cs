using System;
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

public class RestauranteRepository : IRestauranteRepository
{
    private readonly DbConnectionFactory _db;

    public RestauranteRepository(DbConnectionFactory db) => _db = db;

    public async Task<int> AddAsync(Restaurante restaurante)
    {
        const string sql = @"
            INSERT INTO Restaurante (Nombre, Especialidad, HorarioApertura, HorarioCierre)
            VALUES (@Nombre, @Especialidad, @HorarioApertura, @HorarioCierre);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        using var conn = _db.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(sql, new
        {
            restaurante.Nombre,
            restaurante.Especialidad,
            HorarioApertura = new TimeSpan(restaurante.HorarioApertura.Ticks),
            HorarioCierre = new TimeSpan(restaurante.HorarioCierre.Ticks)
        });
    }

    public async Task<IEnumerable<Restaurante>> GetAllAsync()
    {
        const string sql = "SELECT * FROM Restaurante";
        using var conn = _db.CreateConnection();
        var entities = await conn.QueryAsync<RestauranteEntity>(sql);

        return entities.Select(e => new Restaurante
        {
            Id = e.Id,
            Nombre = e.Nombre,
            Especialidad = e.Especialidad,
            HorarioApertura = TimeOnly.FromTimeSpan(e.HorarioApertura),
            HorarioCierre = TimeOnly.FromTimeSpan(e.HorarioCierre)
        });
    }

    public async Task<Restaurante?> GetByIdAsync(int id)
    {
        const string sql = "SELECT * FROM Restaurante WHERE Id = @id";
        using var conn = _db.CreateConnection();
        var e = await conn.QueryFirstOrDefaultAsync<RestauranteEntity>(sql, new { id });
        
        if (e == null) return null;

        return new Restaurante
        {
            Id = e.Id,
            Nombre = e.Nombre,
            Especialidad = e.Especialidad,
            HorarioApertura = TimeOnly.FromTimeSpan(e.HorarioApertura),
            HorarioCierre = TimeOnly.FromTimeSpan(e.HorarioCierre)
        };
    }
}
