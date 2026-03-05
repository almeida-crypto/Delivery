# Prompt: Menú de Capa de Presentación (API)

## Contexto
Proyecto de Consola "FoodCampus" en .NET 10. Capa **API**.

## Instrucciones
Genera el punto de entrada `Program.cs` y el menú interactivo:
1. Configura la **Inyección de Dependencias** (Microsoft.Extensions.DependencyInjection).
2. Usa la sintaxis de **genéricos no vinculados** de C# 14 con `nameof` para registrar servicios genéricos (ej. `nameof(IRepository<>)`).
3. Implementa un menú interactivo con las opciones:
   - Registrar Restaurante.
   - Listar Restaurantes.
   - Crear Pedido (Maestro-Detalle).
   - Ver Pedidos por Usuario.

## Resiliencia y Robustez (Obligatorio)
- Usar `int.TryParse()` y otros métodos seguros para evitar cierres por errores de formato.
- Capturar excepciones y mostrar mensajes amigables en **Color Rojo** (`Console.ForegroundColor = ConsoleColor.Red`).
- **Restricción Estricta**: Prohibido referenciar la capa de `Infrastructure`. Solo interactúa con `Application`.
