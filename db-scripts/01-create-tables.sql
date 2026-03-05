-- =============================================
-- FoodCampus - DDL (Creación de Tablas)
-- Objetivo: Sistema de Delivery Universitario
-- Host: Somee.com (Plan gratuito 30MB)
-- =============================================

-- 1. Tabla Restaurante
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Restaurante]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Restaurante] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [Nombre] NVARCHAR(100) NOT NULL,
        [Especialidad] NVARCHAR(100) NULL,
        [HorarioApertura] TIME(0) NOT NULL,
        [HorarioCierre] TIME(0) NOT NULL
    );
END

-- 2. Tabla Pedido (Maestro)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Pedido]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Pedido] (
        [IdPedido] INT IDENTITY(1,1) PRIMARY KEY,
        [IdUsuario] INT NOT NULL,
        [FechaHora] DATETIME2(0) DEFAULT GETDATE(),
        [CostoEnvio] DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
        CONSTRAINT CHK_CostoEnvio_NoNegativo CHECK ([CostoEnvio] >= 0)
    );
END

-- 3. Tabla DetallePedido (Detalle)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetallePedido]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DetallePedido] (
        [IdDetalle] INT IDENTITY(1,1) PRIMARY KEY,
        [IdPedido] INT NOT NULL,
        [IdPlatillo] INT NOT NULL,
        [Cantidad] INT NOT NULL,
        [Subtotal] DECIMAL(10, 2) NOT NULL,
        CONSTRAINT FK_Pedido_Detalle FOREIGN KEY ([IdPedido]) REFERENCES [dbo].[Pedido]([IdPedido]) ON DELETE CASCADE,
        CONSTRAINT CHK_Cantidad_Positiva CHECK ([Cantidad] > 0)
    );
END
GO
