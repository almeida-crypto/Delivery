using System;

namespace FoodCampus.Infrastructure.Models;

public class PedidoEntity
{
    public int IdPedido { get; set; }
    public int IdUsuario { get; set; }
    public DateTime FechaHora { get; set; }
    public decimal CostoEnvio { get; set; }
}
