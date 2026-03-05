/*
==============================================================================
Script: 01_create_structure_utm_market.sql
Description: Database structure for UtmMarket (Products, Sales, Details).
Engine: SQL Server 2022 Express
Author: Senior Database Architect Agent
Date: 2026-02-26
==============================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Use the existing database
USE [develop-UTM];
GO

/*
------------------------------------------------------------------------------
1. Tabla [dbo].[Producto]
   Purpose: Stores information about products in the market.
   Constraints:
     - SKU is unique.
     - Price and Stock must be non-negative.
------------------------------------------------------------------------------
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Producto]') AND type in (N'U'))
BEGIN
    PRINT 'Creating table [dbo].[Producto]...';
    CREATE TABLE [dbo].[Producto] (
        [ProductoID] INT IDENTITY(1,1) NOT NULL,
        [Nombre]     NVARCHAR(100) NOT NULL,
        [SKU]        VARCHAR(20) NOT NULL,
        [Marca]      NVARCHAR(50) NULL,
        [Precio]     DECIMAL(19,4) NOT NULL,
        [Stock]      INT NOT NULL,
        CONSTRAINT [PK_Producto] PRIMARY KEY CLUSTERED ([ProductoID] ASC),
        CONSTRAINT [UQ_Producto_SKU] UNIQUE ([SKU]),
        CONSTRAINT [CHK_Producto_Precio] CHECK ([Precio] >= 0),
        CONSTRAINT [CHK_Producto_Stock] CHECK ([Stock] >= 0)
    );
    PRINT 'Table [dbo].[Producto] created successfully.';
END
ELSE
BEGIN
    PRINT 'Table [dbo].[Producto] already exists.';
END
GO

/*
------------------------------------------------------------------------------
2. Tabla [dbo].[Venta]
   Purpose: Stores general sale headers.
   Constraints:
     - Folio is unique.
     - Estatus (TINYINT): 1: Pendiente, 2: Completada, 3: Cancelada.
------------------------------------------------------------------------------
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Venta]') AND type in (N'U'))
BEGIN
    PRINT 'Creating table [dbo].[Venta]...';
    CREATE TABLE [dbo].[Venta] (
        [VentaID]        INT IDENTITY(1,1) NOT NULL,
        [Folio]          VARCHAR(20) NOT NULL,
        [FechaVenta]     DATETIME NOT NULL,
        [TotalArticulos] INT NOT NULL,
        [TotalVenta]     DECIMAL(19,4) NOT NULL,
        [Estatus]        TINYINT NOT NULL, -- 1: Pendiente, 2: Completada, 3: Cancelada
        CONSTRAINT [PK_Venta] PRIMARY KEY CLUSTERED ([VentaID] ASC),
        CONSTRAINT [UQ_Venta_Folio] UNIQUE ([Folio]),
        CONSTRAINT [CHK_Venta_Estatus] CHECK ([Estatus] IN (1, 2, 3))
    );
    PRINT 'Table [dbo].[Venta] created successfully.';
END
ELSE
BEGIN
    PRINT 'Table [dbo].[Venta] already exists.';
END
GO

/*
------------------------------------------------------------------------------
3. Tabla [dbo].[DetalleVenta]
   Purpose: Stores the detailed items for each sale.
   Relationships:
     - N:1 with Venta.
     - N:1 with Producto.
   Constraints:
     - Cantidad must be greater than 0.
     - PrecioUnitario must be non-negative.
------------------------------------------------------------------------------
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND type in (N'U'))
BEGIN
    PRINT 'Creating table [dbo].[DetalleVenta]...';
    CREATE TABLE [dbo].[DetalleVenta] (
        [DetalleID]      INT IDENTITY(1,1) NOT NULL,
        [VentaID]        INT NOT NULL,
        [ProductoID]     INT NOT NULL,
        [PrecioUnitario] DECIMAL(19,4) NOT NULL,
        [Cantidad]       INT NOT NULL,
        [TotalDetalle]   DECIMAL(19,4) NOT NULL,
        CONSTRAINT [PK_DetalleVenta] PRIMARY KEY CLUSTERED ([DetalleID] ASC),
        CONSTRAINT [FK_DetalleVenta_Venta] FOREIGN KEY ([VentaID]) 
            REFERENCES [dbo].[Venta] ([VentaID]) ON DELETE CASCADE,
        CONSTRAINT [FK_DetalleVenta_Producto] FOREIGN KEY ([ProductoID]) 
            REFERENCES [dbo].[Producto] ([ProductoID]),
        CONSTRAINT [CHK_DetalleVenta_Precio] CHECK ([PrecioUnitario] >= 0),
        CONSTRAINT [CHK_DetalleVenta_Cantidad] CHECK ([Cantidad] > 0)
    );
    PRINT 'Table [dbo].[DetalleVenta] created successfully.';
END
ELSE
BEGIN
    PRINT 'Table [dbo].[DetalleVenta] already exists.';
END
GO

/*
------------------------------------------------------------------------------
4. Tabla [dbo].[Cliente]
   Purpose: Stores customer information for loyalty and tracking.
   Constraints:
     - Email is unique and non-nullable.
------------------------------------------------------------------------------
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Cliente]') AND type in (N'U'))
BEGIN
    PRINT 'Creating table [dbo].[Cliente]...';
    CREATE TABLE [dbo].[Cliente] (
        [ClienteID]      INT IDENTITY(1,1) NOT NULL,
        [NombreCompleto] NVARCHAR(150) NOT NULL,
        [Email]          NVARCHAR(100) NOT NULL,
        [EsActivo]       BIT NOT NULL DEFAULT 1,
        CONSTRAINT [PK_Cliente] PRIMARY KEY CLUSTERED ([ClienteID] ASC),
        CONSTRAINT [UQ_Cliente_Email] UNIQUE ([Email])
    );
    PRINT 'Table [dbo].[Cliente] created successfully.';
END
ELSE
BEGIN
    PRINT 'Table [dbo].[Cliente] already exists.';
END
GO
