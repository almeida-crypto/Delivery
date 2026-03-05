# 04 - Capa de Aplicación

## Componentes
- **Interfaces de Repositorio**: Definición de contratos (IRepository).
- **DTOs**: Objetos de transferencia para entrada/salida de datos.
- **Casos de Uso**:
  - Registrar restaurante.
  - Consultar restaurantes.
  - Registrar pedido (maestro-detalle).
  - Consultar pedidos por usuario.

## Restricciones
- Solo referencia al proyecto `Domain`.
- Prohibido referenciar UI o Persistencia.
