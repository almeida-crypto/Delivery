using System;
using System.Collections.Generic;

namespace FoodCampus.Application.DTOs;

public record PedidoDto(
    int IdPedido,
    int IdUsuario,
    DateTime FechaHora,
    decimal CostoEnvio,
    List<DetallePedidoDto> Detalles
);

public record RegistrarPedidoDto(
    int IdUsuario,
    decimal CostoEnvio,
    List<RegistrarDetallePedidoDto> Detalles
);
