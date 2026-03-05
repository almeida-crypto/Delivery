using System;
using FoodCampus.Domain.Entities;

namespace FoodCampus.Domain.Extensions;

public static class RestauranteExtensions
{
    /// <summary>
    /// Propiedad de extensión que determina si un restaurante está actualmente abierto.
    /// </summary>
    /// <param name="restaurante"></param>
    /// <returns>True si el restaurante está abierto ahora.</returns>
    public static bool EstaAbierto(this Restaurante restaurante)
    {
        var horaActual = TimeOnly.FromDateTime(DateTime.Now);
        
        // Si el horario de cierre es mayor al de apertura (mismo día)
        if (restaurante.HorarioCierre > restaurante.HorarioApertura)
        {
            return horaActual >= restaurante.HorarioApertura && horaActual <= restaurante.HorarioCierre;
        }
        
        // Si el horario de cierre es menor al de apertura (cruza la medianoche)
        return horaActual >= restaurante.HorarioApertura || horaActual <= restaurante.HorarioCierre;
    }
}
