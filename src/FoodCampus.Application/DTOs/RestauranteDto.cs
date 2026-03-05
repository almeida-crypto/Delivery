using System;

namespace FoodCampus.Application.DTOs;

public record RestauranteDto(
    int Id,
    string Nombre,
    string? Especialidad,
    TimeOnly HorarioApertura,
    TimeOnly HorarioCierre
);

public record RegistrarRestauranteDto(
    string Nombre,
    string? Especialidad,
    TimeOnly HorarioApertura,
    TimeOnly HorarioCierre
);
