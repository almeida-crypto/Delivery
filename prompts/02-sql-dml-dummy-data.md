# Prompt: Generación de Datos Semilla (DML)

## Contexto
Base de datos SQL Server para "FoodCampus" en Somee.com. Tenemos una restricción estricta de 30MB para datos y logs.

## Instrucciones
Genera un script SQL (DML) para insertar datos de prueba:
1. Inserta exactamente **15 restaurantes** con nombres y especialidades realistas relacionados con un campus universitario.
2. Inserta un máximo de **5 pedidos históricos** con sus respectivos detalles para evitar saturar el log de transacciones.

## Restricciones
- Asegúrate de que los IDs coincidan con las relaciones de llaves foráneas.
- Los horarios de apertura y cierre deben ser coherentes (ej. 08:00 a 20:00).
- El script debe ser ejecutable en un solo bloque.
