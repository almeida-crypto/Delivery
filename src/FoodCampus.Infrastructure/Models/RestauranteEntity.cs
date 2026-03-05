using System;

namespace FoodCampus.Infrastructure.Models;

public class RestauranteEntity
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Especialidad { get; set; }
    public TimeSpan HorarioApertura { get; set; }
    public TimeSpan HorarioCierre { get; set; }
}
