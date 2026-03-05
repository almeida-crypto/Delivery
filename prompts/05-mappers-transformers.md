# Prompt: Mappers y Transformadores de Objetos

## Contexto
Proyecto "FoodCampus". Capa de **Application**. Necesitamos transformar los datos que vienen de la infraestructura (modelos Dapper/EF) a entidades de Dominio y viceversa.

## Instrucciones
Implementa una clase o conjunto de extensiones para mapear:
1. `RestauranteEntity` <-> `Restaurante` (Dominio)
2. `PedidoEntity` <-> `Pedido` (Dominio)
3. `DetallePedidoEntity` <-> `DetallePedido` (Dominio)

## Restricciones
- El mapeo debe ser manual y eficiente (evitar librerías externas pesadas).
- Asegurar que todos los campos requeridos en el Dominio se llenen correctamente.
- Incluir manejo de nulos básico.
