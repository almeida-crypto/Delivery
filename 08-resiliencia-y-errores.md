# 08 - Resiliencia del Sistema

## Robustez
- No cerrar la app por excepciones de formato (Input de usuario).
- Manejar fallas de conexión (Somee timeouts).

## Implementación
- Uso extensivo de `TryParse()`.
- Bloques `try-catch` específicos.
- Mensajes de error amigables en **color rojo**.
