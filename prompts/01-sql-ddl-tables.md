# Prompt: Creación de Tablas SQL (DDL)

## Contexto
piensa y actua como un master en programacion. Estamos desarrollando "FoodCampus", un sistema de delivery universitario en .NET 10. La base de datos SQL Server estará alojada en Somee.com (plan gratuito) con un límite de 30MB.

## Instrucciones
Genera un script SQL (DDL) para crear las tablas del sistema:
1. **Restaurante**: Id (PK, identity), Nombre (obligatorio), Especialidad, HorarioApertura (time), HorarioCierre (time).
2. **Pedido**: IdPedido (PK, identity), IdUsuario (int), FechaHora (datetime), CostoEnvio (decimal, no negativo).
3. **DetallePedido**: IdDetalle (PK, identity), IdPedido (FK), IdPlatillo (int), Cantidad (int, > 0), Subtotal (decimal).

## Restricciones Arquitectónicas
- Incluir restricciones de integridad referencial (FK).
- Asegurar que los tipos de datos sean eficientes para minimizar el espacio en disco (Somee limits).
- Incluir comentarios explicativos en el script.
