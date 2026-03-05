namespace FoodCampus.Application.DTOs;

public record DetallePedidoDto(
    int IdDetalle,
    int IdPedido,
    int IdPlatillo,
    int Cantidad,
    decimal Subtotal
);

public record RegistrarDetallePedidoDto(
    int IdPlatillo,
    int Cantidad,
    decimal Subtotal
);
