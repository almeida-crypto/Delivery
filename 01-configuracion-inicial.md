# 01 - Configuración Inicial y Estructura

## Objetivo
Establecer la base física del repositorio y la solución .NET.

## Estructura de Carpetas (Raíz)
- `/db-scripts`: Archivos SQL (DDL y DML).
- `/prompts`: Documentación de la ingeniería de prompts.
- `/src`: Código fuente de la solución.

## Proyectos en /src (Clean Architecture)
1. **Domain**: Entidades puras (sin dependencias).
2. **Application**: Lógica de negocio, interfaces y DTOs.
3. **Infrastructure**: EF Core 10, persistencia y repositorios.
4. **API (Consola)**: Interfaz de usuario y DI.

## Restricciones
- No referenciar `Infrastructure` desde la capa de `API`.
- Usar .NET 10 y C# 14.
