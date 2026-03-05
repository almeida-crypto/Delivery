# Prompt: Interfaces e Implementaciones de Repositorios

## Contexto
Proyecto "FoodCampus". Implementación de Clean Architecture.

## Instrucciones
1. Genera las **interfaces** de repositorio en la capa de **Application**: `IRestauranteRepository`, `IPedidoRepository`.
2. Genera las **implementaciones** concretas en la capa de **Infrastructure** usando **Dapper** o **EF Core 10**.
3. Implementar métodos para:
   - Guardar (Crear)
   - Listar todos
   - Buscar por ID o Usuario.

## Restricciones Arquitectónicas
- Inyectar la cadena de conexión o el contexto de base de datos a través del constructor.
- Usar nombres de métodos semánticos y asíncronos si es posible.
- **Dapper**: Usar transacciones para el Pedido Maestro-Detalle.
