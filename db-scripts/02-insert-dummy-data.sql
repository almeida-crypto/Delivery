-- =============================================
-- FoodCampus - DML (Datos de Prueba)
-- Restricción: Máximo 15 restaurantes (Somee limits)
-- =============================================

-- Inserción de 15 Restaurantes Universitarios
INSERT INTO [dbo].[Restaurante] ([Nombre], [Especialidad], [HorarioApertura], [HorarioCierre])
VALUES 
('Comedor Central', 'Almuerzos Ejecutivos', '08:00:00', '16:00:00'),
('La Facultad de Pizza', 'Pizza y Pastas', '11:00:00', '21:00:00'),
('El Cubo del Taco', 'Tacos y Tortas', '10:00:00', '20:00:00'),
('Coffee Lab', 'Café y Repostería', '07:00:00', '22:00:00'),
('The Healthy Campus', 'Ensaladas y Jugos', '08:30:00', '18:00:00'),
('Burger Hall', 'Hamburguesas', '12:00:00', '22:00:00'),
('Wok University', 'Comida China', '12:00:00', '20:00:00'),
('Sub Station', 'Sandwiches', '09:00:00', '21:00:00'),
('Donas y Grados', 'Donas y Postres', '08:00:00', '19:00:00'),
('Parrilla Estudiantil', 'Carnes Asadas', '13:00:00', '21:00:00'),
('Sushi Master Campus', 'Sushi y Ramen', '12:00:00', '20:00:00'),
('El Rincón del Chilaquil', 'Desayunos Mexicanos', '07:30:00', '14:00:00'),
('Crepas de la Torre', 'Crepas Dulces y Saladas', '14:00:00', '22:00:00'),
('Juice Bar Fit', 'Batidos de Proteína', '06:00:00', '13:00:00'),
('La Tiendita de la Esquina', 'Snacks y Bebidas', '07:00:00', '23:00:00');

-- Inserción de Pedidos Históricos (Muestra)
INSERT INTO [dbo].[Pedido] ([IdUsuario], [FechaHora], [CostoEnvio])
VALUES 
(101, '2024-03-01 12:30:00', 15.00),
(102, '2024-03-02 14:45:00', 12.50),
(103, '2024-03-03 09:15:00', 10.00),
(104, '2024-03-04 19:20:00', 18.00),
(105, '2024-03-05 13:00:00', 0.00);

-- Inserción de Detalles de Pedidos
INSERT INTO [dbo].[DetallePedido] ([IdPedido], [IdPlatillo], [Cantidad], [Subtotal])
VALUES 
(1, 1, 2, 120.00),
(1, 2, 1, 45.00),
(2, 3, 3, 180.00),
(3, 4, 1, 55.00),
(4, 5, 2, 210.00),
(5, 6, 1, 85.00);
GO
