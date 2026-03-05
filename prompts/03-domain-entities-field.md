# Prompt: Objetos de Negocio de Dominio (C# 14)

## Contexto
Estamos implementando la capa **Domain** en Clean Architecture para "FoodCampus". El proyecto usa .NET 10 y C# 14.

## Instrucciones
Genera las clases de entidad para `Restaurante`, `Pedido` y `DetallePedido`.
Debes aplicar estrictamente la característica **`field`** de C# 14 en los descriptores de acceso (`set`) para validaciones de negocio:
1. `Restaurante.Nombre`: No puede ser nulo o vacío.
2. `Pedido.CostoEnvio`: No puede ser negativo.
3. `DetallePedido.Cantidad`: Debe ser estrictamente mayor a 0.

## Restricciones Arquitectónicas
- Las entidades deben ser "puras" (POCOs) sin dependencias externas.
- Usar tipos de datos modernos (DateOnly/TimeOnly si aplica, o DateTime/TimeSpan).
- Implementar validaciones limpias usando la palabra clave `field`.
