# Prompt: Casos de Uso (Application Layer)

## Contexto
Capa **Application** de "FoodCampus". Prohibido referenciar UI o Persistencia directamente.

## Instrucciones
Implementa los casos de uso definidos en el requerimiento:
1. **RegistrarRestauranteService**: Lógica para validar y guardar un restaurante.
2. **ConsultarRestaurantesService**: Obtener lista de restaurantes.
3. **RegistrarPedidoService**: Lógica para registrar un pedido maestro con múltiples detalles.
4. **ConsultarPedidosUsuarioService**: Buscar pedidos por ID de usuario.

## Restricciones
- Solo debe referenciar a `Domain` y las interfaces de repositorio de `Application`.
- Retornar DTOs o tipos simples a la capa superior (API).
- Lanzar excepciones personalizadas para errores de lógica de negocio.
