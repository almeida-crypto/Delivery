# Prompt: Modelos de Persistencia Dapper

## Contexto
En la capa de **Infrastructure** de "FoodCampus", utilizaremos Dapper para algunas consultas rápidas y modelos de datos específicos para la base de datos SQL Server.

## Instrucciones
Genera las clases de modelo que representen fielmente las tablas de la base de datos para ser usadas con Dapper.
Estas clases deben servir como espejo de las tablas:
- `RestauranteEntity`
- `PedidoEntity`
- `DetallePedidoEntity`

## Restricciones
- No incluir lógica de negocio aquí (esta capa es solo para persistencia).
- Asegurar que los nombres de las propiedades coincidan con los nombres de las columnas en el script SQL DDL generado previamente.
- Incluir decoradores si son necesarios para mapeo, aunque se prefiere mapeo por convención.
