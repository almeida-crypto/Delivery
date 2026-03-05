# 02 - Modelo de Datos y Dominio

## Entidades Principales
1. **Restaurante**: Id, Nombre, Especialidad, HorarioApertura, HorarioCierre.
2. **Pedido (Maestro)**: IdPedido, IdUsuario, FechaHora, CostoEnvio.
3. **DetallePedido**: IdDetalle, IdPedido, IdPlatillo, Cantidad, Subtotal.

## Reglas de C# 14 (Obligatorio)
- **Palabra clave `field`**: Usar en los `set` de las propiedades para validaciones.
  - Ejemplo: `Cantidad` debe ser > 0.
  - Ejemplo: `CostoEnvio` no puede ser negativo.
  - Ejemplo: `Nombre` es obligatorio.
