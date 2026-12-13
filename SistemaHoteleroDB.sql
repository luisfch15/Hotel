-- =============================================================================
-- Script completo de Base de Datos: SistemaHoteleroDB
-- Generado desde SQL Server (localhost\SQLEXPRESS)
-- Incluye: Creacion de BD, Tablas, Claves, Indices, Restricciones y Datos
-- =============================================================================

IF DB_ID(N'SistemaHoteleroDB') IS NULL
BEGIN
    CREATE DATABASE [SistemaHoteleroDB];
END
GO

USE [SistemaHoteleroDB];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- =============================================================================
-- 1. TABLAS Y RESTRICCIONES PRIMARIAS / DEFAULT / CHECK
-- =============================================================================

IF OBJECT_ID(N'[dbo].[CategoriasPlatillo]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[CategoriasPlatillo] (
        [Id] [int] IDENTITY(1, 1) NOT NULL,
        [Nombre] [nvarchar](60) NOT NULL,
        [Descripcion] [nvarchar](250) NULL,
        [Activo] [bit] NOT NULL CONSTRAINT [DF_CategoriasPlatillo_Activo] DEFAULT ((1)),
        CONSTRAINT [PK_CategoriasPlatillo] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

IF OBJECT_ID(N'[dbo].[Clientes]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Clientes] (
        [Id] [int] IDENTITY(1, 1) NOT NULL,
        [TipoDocumento] [nvarchar](20) NOT NULL,
        [NumeroDocumento] [nvarchar](30) NOT NULL,
        [Nombres] [nvarchar](100) NOT NULL,
        [Apellidos] [nvarchar](100) NOT NULL,
        [Nacionalidad] [nvarchar](60) NOT NULL,
        [FechaNacimiento] [date] NOT NULL,
        [Email] [nvarchar](150) NOT NULL,
        [Telefono] [nvarchar](30) NOT NULL,
        [TelefonoEmergencia] [nvarchar](30) NULL,
        [DireccionResidencia] [nvarchar](250) NULL,
        [PreferenciasHabitacion] [nvarchar](250) NULL,
        [EsClienteFrecuente] [bit] NOT NULL CONSTRAINT [DF_Clientes_EsFrecuente] DEFAULT ((0)),
        [PorcentajeDescuento] [decimal](5, 2) NOT NULL CONSTRAINT [DF_Clientes_PorcDescuento] DEFAULT ((0.00)),
        [TotalFacturadoAcumulado] [decimal](18, 2) NOT NULL CONSTRAINT [DF_Clientes_TotalAcumulado] DEFAULT ((0.00)),
        [FechaRegistro] [datetime2](7) NOT NULL CONSTRAINT [DF_Clientes_FechaRegistro] DEFAULT (sysdatetime()),
        [Activo] [bit] NOT NULL CONSTRAINT [DF_Clientes_Activo] DEFAULT ((1)),
        CONSTRAINT [PK_Clientes] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

IF OBJECT_ID(N'[dbo].[Platillos]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Platillos] (
        [Id] [int] IDENTITY(1, 1) NOT NULL,
        [CategoriaId] [int] NOT NULL,
        [Nombre] [nvarchar](120) NOT NULL,
        [Descripcion] [nvarchar](300) NULL,
        [Precio] [decimal](18, 2) NOT NULL,
        [TiempoPreparacionMinutos] [int] NOT NULL,
        [ImagenUrl] [nvarchar](300) NULL,
        [Disponible] [bit] NOT NULL CONSTRAINT [DF_Platillos_Disponible] DEFAULT ((1)),
        [Activo] [bit] NOT NULL CONSTRAINT [DF_Platillos_Activo] DEFAULT ((1)),
        CONSTRAINT [PK_Platillos] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

IF OBJECT_ID(N'[dbo].[Roles]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Roles] (
        [Id] [int] IDENTITY(1, 1) NOT NULL,
        [Nombre] [nvarchar](50) NOT NULL,
        [TipoInterfaz] [nvarchar](30) NOT NULL,
        [Descripcion] [nvarchar](250) NULL,
        [Activo] [bit] NOT NULL CONSTRAINT [DF_Roles_Activo] DEFAULT ((1)),
        CONSTRAINT [PK_Roles] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

IF OBJECT_ID(N'[dbo].[Temporadas]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Temporadas] (
        [Id] [int] IDENTITY(1, 1) NOT NULL,
        [Nombre] [nvarchar](80) NOT NULL,
        [FechaInicio] [date] NOT NULL,
        [FechaFin] [date] NOT NULL,
        [FactorMultiplicador] [decimal](5, 2) NOT NULL CONSTRAINT [DF_Temporadas_Factor] DEFAULT ((1.00)),
        [SobretasaFinDeSemana] [decimal](5, 2) NOT NULL CONSTRAINT [DF_Temporadas_FinSemana] DEFAULT ((10.00)),
        [Descripcion] [nvarchar](200) NULL,
        [Activo] [bit] NOT NULL CONSTRAINT [DF_Temporadas_Activo] DEFAULT ((1)),
        CONSTRAINT [PK_Temporadas] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

IF OBJECT_ID(N'[dbo].[TiposHabitacion]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TiposHabitacion] (
        [Id] [int] IDENTITY(1, 1) NOT NULL,
        [Nombre] [nvarchar](60) NOT NULL,
        [Descripcion] [nvarchar](300) NULL,
        [CapacidadAdultos] [int] NOT NULL,
        [CapacidadNinos] [int] NOT NULL CONSTRAINT [DF_TiposHab_CapNinos] DEFAULT ((0)),
        [PrecioBasePorNoche] [decimal](18, 2) NOT NULL,
        [RecargoPersonaExtra] [decimal](18, 2) NOT NULL CONSTRAINT [DF_TiposHab_RecargoExtra] DEFAULT ((0.00)),
        [Activo] [bit] NOT NULL CONSTRAINT [DF_TiposHab_Activo] DEFAULT ((1)),
        CONSTRAINT [PK_TiposHabitacion] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

IF OBJECT_ID(N'[dbo].[Habitaciones]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Habitaciones] (
        [Id] [int] IDENTITY(1, 1) NOT NULL,
        [Numero] [nvarchar](15) NOT NULL,
        [Piso] [int] NOT NULL,
        [TipoHabitacionId] [int] NOT NULL,
        [EstadoOperativo] [nvarchar](30) NOT NULL CONSTRAINT [DF_Habitaciones_Estado] DEFAULT ('Disponible'),
        [TieneJacuzzi] [bit] NOT NULL CONSTRAINT [DF_Habitaciones_Jacuzzi] DEFAULT ((0)),
        [TieneVistaMar] [bit] NOT NULL CONSTRAINT [DF_Habitaciones_VistaMar] DEFAULT ((0)),
        [TieneWifi6] [bit] NOT NULL CONSTRAINT [DF_Habitaciones_Wifi6] DEFAULT ((1)),
        [TieneFrigobar] [bit] NOT NULL CONSTRAINT [DF_Habitaciones_Frigobar] DEFAULT ((0)),
        [ListaAmenidades] [nvarchar](300) NULL,
        [Observaciones] [nvarchar](250) NULL,
        [Activo] [bit] NOT NULL CONSTRAINT [DF_Habitaciones_Activo] DEFAULT ((1)),
        CONSTRAINT [PK_Habitaciones] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

IF OBJECT_ID(N'[dbo].[Usuarios]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Usuarios] (
        [Id] [int] IDENTITY(1, 1) NOT NULL,
        [RolId] [int] NOT NULL,
        [ClienteId] [int] NULL,
        [NombreUsuario] [nvarchar](50) NOT NULL,
        [PasswordHash] [nvarchar](256) NOT NULL,
        [Nombres] [nvarchar](100) NOT NULL,
        [Apellidos] [nvarchar](100) NOT NULL,
        [Email] [nvarchar](150) NOT NULL,
        [Telefono] [nvarchar](30) NULL,
        [UltimoAcceso] [datetime2](7) NULL,
        [FechaRegistro] [datetime2](7) NOT NULL CONSTRAINT [DF_Usuarios_FechaRegistro] DEFAULT (sysdatetime()),
        [Activo] [bit] NOT NULL CONSTRAINT [DF_Usuarios_Activo] DEFAULT ((1)),
        CONSTRAINT [PK_Usuarios] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

IF OBJECT_ID(N'[dbo].[Reservaciones]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Reservaciones] (
        [Id] [int] IDENTITY(1, 1) NOT NULL,
        [Codigo] [nvarchar](30) NOT NULL,
        [ClienteId] [int] NOT NULL,
        [HabitacionId] [int] NOT NULL,
        [TemporadaId] [int] NULL,
        [UsuarioRegistroId] [int] NULL,
        [FechaRegistro] [datetime2](7) NOT NULL CONSTRAINT [DF_Reservaciones_FechaReg] DEFAULT (sysdatetime()),
        [FechaInicio] [datetime2](7) NOT NULL,
        [FechaFin] [datetime2](7) NOT NULL,
        [CantidadAdultos] [int] NOT NULL CONSTRAINT [DF_Reservaciones_Adultos] DEFAULT ((1)),
        [CantidadNinos] [int] NOT NULL CONSTRAINT [DF_Reservaciones_Ninos] DEFAULT ((0)),
        [CantidadHuespedes] [int] NOT NULL CONSTRAINT [DF_Reservaciones_Huespedes] DEFAULT ((1)),
        [NochesHospedaje] [int] NOT NULL CONSTRAINT [DF_Reservaciones_Noches] DEFAULT ((1)),
        [Estado] [nvarchar](30) NOT NULL CONSTRAINT [DF_Reservaciones_Estado] DEFAULT ('Pendiente Pago'),
        [TarifaBasePorNoche] [decimal](18, 2) NOT NULL,
        [FactorTemporada] [decimal](5, 2) NOT NULL CONSTRAINT [DF_Reservaciones_FactorTemp] DEFAULT ((1.00)),
        [RecargoFinDeSemana] [decimal](18, 2) NOT NULL CONSTRAINT [DF_Reservaciones_RecFinSemana] DEFAULT ((0.00)),
        [RecargoPersonasExtra] [decimal](18, 2) NOT NULL CONSTRAINT [DF_Reservaciones_RecExtra] DEFAULT ((0.00)),
        [DescuentoCliente] [decimal](18, 2) NOT NULL CONSTRAINT [DF_Reservaciones_Descuento] DEFAULT ((0.00)),
        [SubtotalHospedaje] [decimal](18, 2) NOT NULL,
        [TotalConsumosRestaurante] [decimal](18, 2) NOT NULL CONSTRAINT [DF_Reservaciones_ConsRest] DEFAULT ((0.00)),
        [TotalConsumosMinibarOtros] [decimal](18, 2) NOT NULL CONSTRAINT [DF_Reservaciones_ConsMinibar] DEFAULT ((0.00)),
        [AjustesAutorizados] [decimal](18, 2) NOT NULL CONSTRAINT [DF_Reservaciones_Ajustes] DEFAULT ((0.00)),
        [PorcentajeIVA] [decimal](5, 2) NOT NULL CONSTRAINT [DF_Reservaciones_PorcIVA] DEFAULT ((13.00)),
        [MontoIVA] [decimal](18, 2) NOT NULL CONSTRAINT [DF_Reservaciones_MontoIVA] DEFAULT ((0.00)),
        [CostoTotal] [decimal](18, 2) NOT NULL,
        [PorcentajeAnticipo] [decimal](5, 2) NOT NULL CONSTRAINT [DF_Reservaciones_PorcAnticipo] DEFAULT ((30.00)),
        [MontoAnticipoRequerido] [decimal](18, 2) NOT NULL CONSTRAINT [DF_Reservaciones_Anticipo] DEFAULT ((0.00)),
        [TotalPagado] [decimal](18, 2) NOT NULL CONSTRAINT [DF_Reservaciones_TotalPagado] DEFAULT ((0.00)),
        [SaldoPendiente] [decimal](18, 2) NOT NULL CONSTRAINT [DF_Reservaciones_SaldoPendiente] DEFAULT ((0.00)),
        [FechaHoraCheckInReal] [datetime2](7) NULL,
        [FechaHoraCheckOutReal] [datetime2](7) NULL,
        [CodigoLlaveMagnetica] [nvarchar](50) NULL,
        [InspeccionHabitacionOk] [bit] NOT NULL CONSTRAINT [DF_Reservaciones_Inspeccion] DEFAULT ((0)),
        [ObservacionesCheckOut] [nvarchar](300) NULL,
        [Observaciones] [nvarchar](500) NULL,
        CONSTRAINT [PK_Reservaciones] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

IF OBJECT_ID(N'[dbo].[AcompanantesReserva]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AcompanantesReserva] (
        [Id] [int] IDENTITY(1, 1) NOT NULL,
        [ReservacionId] [int] NOT NULL,
        [TipoDocumento] [nvarchar](20) NOT NULL,
        [NumeroDocumento] [nvarchar](30) NOT NULL,
        [Nombres] [nvarchar](100) NOT NULL,
        [Apellidos] [nvarchar](100) NOT NULL,
        [EsMenorEdad] [bit] NOT NULL CONSTRAINT [DF_Acompanantes_Menor] DEFAULT ((0)),
        CONSTRAINT [PK_AcompanantesReserva] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

IF OBJECT_ID(N'[dbo].[ConsumosAdicionales]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ConsumosAdicionales] (
        [Id] [int] IDENTITY(1, 1) NOT NULL,
        [ReservacionId] [int] NOT NULL,
        [UsuarioRegistroId] [int] NULL,
        [Concepto] [nvarchar](60) NOT NULL,
        [Descripcion] [nvarchar](250) NOT NULL,
        [Cantidad] [int] NOT NULL CONSTRAINT [DF_Consumos_Cantidad] DEFAULT ((1)),
        [PrecioUnitario] [decimal](18, 2) NOT NULL,
        [Subtotal] [decimal](18, 2) NOT NULL,
        [FechaRegistro] [datetime2](7) NOT NULL CONSTRAINT [DF_Consumos_Fecha] DEFAULT (sysdatetime()),
        [Activo] [bit] NOT NULL CONSTRAINT [DF_Consumos_Activo] DEFAULT ((1)),
        CONSTRAINT [PK_ConsumosAdicionales] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

IF OBJECT_ID(N'[dbo].[Facturas]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Facturas] (
        [Id] [int] IDENTITY(1, 1) NOT NULL,
        [NumeroFactura] [nvarchar](40) NOT NULL,
        [ReservacionId] [int] NOT NULL,
        [ClienteId] [int] NOT NULL,
        [UsuarioEmisorId] [int] NULL,
        [FechaEmision] [datetime2](7) NOT NULL CONSTRAINT [DF_Facturas_Fecha] DEFAULT (sysdatetime()),
        [SubtotalHospedaje] [decimal](18, 2) NOT NULL,
        [SubtotalRestaurante] [decimal](18, 2) NOT NULL CONSTRAINT [DF_Facturas_SubRest] DEFAULT ((0.00)),
        [SubtotalConsumosAdicionales] [decimal](18, 2) NOT NULL CONSTRAINT [DF_Facturas_SubOtros] DEFAULT ((0.00)),
        [DescuentoTotal] [decimal](18, 2) NOT NULL CONSTRAINT [DF_Facturas_Descuento] DEFAULT ((0.00)),
        [PorcentajeIVA] [decimal](5, 2) NOT NULL CONSTRAINT [DF_Facturas_PorcIVA] DEFAULT ((13.00)),
        [MontoIVA] [decimal](18, 2) NOT NULL,
        [TotalFactura] [decimal](18, 2) NOT NULL,
        [EstadoFactura] [nvarchar](20) NOT NULL CONSTRAINT [DF_Facturas_Estado] DEFAULT ('Pagada'),
        CONSTRAINT [PK_Facturas] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

IF OBJECT_ID(N'[dbo].[DetalleFacturas]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DetalleFacturas] (
        [Id] [int] IDENTITY(1, 1) NOT NULL,
        [FacturaId] [int] NOT NULL,
        [CategoriaServicio] [nvarchar](40) NOT NULL,
        [Descripcion] [nvarchar](250) NOT NULL,
        [Cantidad] [int] NOT NULL CONSTRAINT [DF_DetalleFacturas_Cant] DEFAULT ((1)),
        [PrecioUnitario] [decimal](18, 2) NOT NULL,
        [Subtotal] [decimal](18, 2) NOT NULL,
        CONSTRAINT [PK_DetalleFacturas] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

IF OBJECT_ID(N'[dbo].[Pagos]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Pagos] (
        [Id] [int] IDENTITY(1, 1) NOT NULL,
        [ReservacionId] [int] NOT NULL,
        [UsuarioRegistroId] [int] NULL,
        [Monto] [decimal](18, 2) NOT NULL,
        [MetodoPago] [nvarchar](40) NOT NULL,
        [FechaPago] [datetime2](7) NOT NULL CONSTRAINT [DF_Pagos_FechaPago] DEFAULT (sysdatetime()),
        [ReferenciaTransaccion] [nvarchar](100) NULL,
        [TipoComprobante] [nvarchar](30) NOT NULL CONSTRAINT [DF_Pagos_TipoComp] DEFAULT ('Recibo'),
        [NumeroComprobante] [nvarchar](40) NOT NULL,
        [EstadoPago] [nvarchar](20) NOT NULL CONSTRAINT [DF_Pagos_Estado] DEFAULT ('Confirmado'),
        [Observaciones] [nvarchar](250) NULL,
        CONSTRAINT [PK_Pagos] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

IF OBJECT_ID(N'[dbo].[PedidosRestaurante]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PedidosRestaurante] (
        [Id] [int] IDENTITY(1, 1) NOT NULL,
        [CodigoPedido] [nvarchar](30) NOT NULL,
        [ReservacionId] [int] NOT NULL,
        [UsuarioSolicitanteId] [int] NULL,
        [FechaPedido] [datetime2](7) NOT NULL CONSTRAINT [DF_Pedidos_FechaPedido] DEFAULT (sysdatetime()),
        [FechaHoraDeseada] [datetime2](7) NOT NULL,
        [ModalidadPedido] [nvarchar](30) NOT NULL CONSTRAINT [DF_Pedidos_Modalidad] DEFAULT ('Room Service'),
        [EsRoomService] [bit] NOT NULL CONSTRAINT [DF_Pedidos_EsRoomService] DEFAULT ((1)),
        [NumeroMesa] [int] NULL,
        [CantidadComensales] [int] NOT NULL CONSTRAINT [DF_Pedidos_Comensales] DEFAULT ((1)),
        [EstadoPedido] [nvarchar](30) NOT NULL CONSTRAINT [DF_Pedidos_Estado] DEFAULT ('Recibido'),
        [InstruccionesEspeciales] [nvarchar](300) NULL,
        [Subtotal] [decimal](18, 2) NOT NULL CONSTRAINT [DF_Pedidos_Subtotal] DEFAULT ((0.00)),
        [RecargoRoomService] [decimal](18, 2) NOT NULL CONSTRAINT [DF_Pedidos_RecargoRS] DEFAULT ((0.00)),
        [Total] [decimal](18, 2) NOT NULL CONSTRAINT [DF_Pedidos_Total] DEFAULT ((0.00)),
        [CargadoAFolio] [bit] NOT NULL CONSTRAINT [DF_Pedidos_CargadoFolio] DEFAULT ((1)),
        CONSTRAINT [PK_PedidosRestaurante] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

IF OBJECT_ID(N'[dbo].[DetallePedidos]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DetallePedidos] (
        [Id] [int] IDENTITY(1, 1) NOT NULL,
        [PedidoId] [int] NOT NULL,
        [PlatilloId] [int] NOT NULL,
        [Cantidad] [int] NOT NULL,
        [PrecioUnitario] [decimal](18, 2) NOT NULL,
        [Subtotal] [decimal](18, 2) NOT NULL,
        [ComentariosPlatillo] [nvarchar](200) NULL,
        CONSTRAINT [PK_DetallePedidos] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

-- =============================================================================
-- 2. RESTRICCIONES UNIQUE E INDICES
-- =============================================================================

IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = N'UQ_CategoriasPlatillo_Nombre' AND parent_object_id = OBJECT_ID(N'[dbo].[CategoriasPlatillo]'))
    ALTER TABLE [dbo].[CategoriasPlatillo] ADD CONSTRAINT [UQ_CategoriasPlatillo_Nombre] UNIQUE ([Nombre] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Clientes_Busqueda' AND object_id = OBJECT_ID(N'[dbo].[Clientes]'))
    CREATE NONCLUSTERED INDEX [IX_Clientes_Busqueda] ON [dbo].[Clientes] ([NumeroDocumento] ASC, [Email] ASC, [Apellidos] ASC, [Nombres] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = N'UQ_Clientes_Email' AND parent_object_id = OBJECT_ID(N'[dbo].[Clientes]'))
    ALTER TABLE [dbo].[Clientes] ADD CONSTRAINT [UQ_Clientes_Email] UNIQUE ([Email] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = N'UQ_Clientes_NumeroDocumento' AND parent_object_id = OBJECT_ID(N'[dbo].[Clientes]'))
    ALTER TABLE [dbo].[Clientes] ADD CONSTRAINT [UQ_Clientes_NumeroDocumento] UNIQUE ([NumeroDocumento] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = N'UQ_Roles_Nombre' AND parent_object_id = OBJECT_ID(N'[dbo].[Roles]'))
    ALTER TABLE [dbo].[Roles] ADD CONSTRAINT [UQ_Roles_Nombre] UNIQUE ([Nombre] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = N'UQ_TiposHabitacion_Nombre' AND parent_object_id = OBJECT_ID(N'[dbo].[TiposHabitacion]'))
    ALTER TABLE [dbo].[TiposHabitacion] ADD CONSTRAINT [UQ_TiposHabitacion_Nombre] UNIQUE ([Nombre] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Habitaciones_Estado_Tipo' AND object_id = OBJECT_ID(N'[dbo].[Habitaciones]'))
    CREATE NONCLUSTERED INDEX [IX_Habitaciones_Estado_Tipo] ON [dbo].[Habitaciones] ([EstadoOperativo] ASC, [Activo] ASC, [TipoHabitacionId] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = N'UQ_Habitaciones_Numero' AND parent_object_id = OBJECT_ID(N'[dbo].[Habitaciones]'))
    ALTER TABLE [dbo].[Habitaciones] ADD CONSTRAINT [UQ_Habitaciones_Numero] UNIQUE ([Numero] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ_Usuarios_ClienteId' AND object_id = OBJECT_ID(N'[dbo].[Usuarios]'))
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_Usuarios_ClienteId] ON [dbo].[Usuarios] ([ClienteId] ASC) WHERE ([ClienteId] IS NOT NULL);
GO
IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = N'UQ_Usuarios_Email' AND parent_object_id = OBJECT_ID(N'[dbo].[Usuarios]'))
    ALTER TABLE [dbo].[Usuarios] ADD CONSTRAINT [UQ_Usuarios_Email] UNIQUE ([Email] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = N'UQ_Usuarios_NombreUsuario' AND parent_object_id = OBJECT_ID(N'[dbo].[Usuarios]'))
    ALTER TABLE [dbo].[Usuarios] ADD CONSTRAINT [UQ_Usuarios_NombreUsuario] UNIQUE ([NombreUsuario] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Reservaciones_Cliente_Fechas' AND object_id = OBJECT_ID(N'[dbo].[Reservaciones]'))
    CREATE NONCLUSTERED INDEX [IX_Reservaciones_Cliente_Fechas] ON [dbo].[Reservaciones] ([ClienteId] ASC, [Estado] ASC, [FechaInicio] ASC, [FechaFin] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Reservaciones_Disponibilidad' AND object_id = OBJECT_ID(N'[dbo].[Reservaciones]'))
    CREATE NONCLUSTERED INDEX [IX_Reservaciones_Disponibilidad] ON [dbo].[Reservaciones] ([HabitacionId] ASC, [Estado] ASC, [FechaInicio] ASC, [FechaFin] ASC) INCLUDE ([Codigo], [ClienteId], [CantidadHuespedes]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = N'UQ_Reservaciones_Codigo' AND parent_object_id = OBJECT_ID(N'[dbo].[Reservaciones]'))
    ALTER TABLE [dbo].[Reservaciones] ADD CONSTRAINT [UQ_Reservaciones_Codigo] UNIQUE ([Codigo] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = N'UQ_Facturas_Numero' AND parent_object_id = OBJECT_ID(N'[dbo].[Facturas]'))
    ALTER TABLE [dbo].[Facturas] ADD CONSTRAINT [UQ_Facturas_Numero] UNIQUE ([NumeroFactura] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = N'UQ_Facturas_Reservacion' AND parent_object_id = OBJECT_ID(N'[dbo].[Facturas]'))
    ALTER TABLE [dbo].[Facturas] ADD CONSTRAINT [UQ_Facturas_Reservacion] UNIQUE ([ReservacionId] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = N'UQ_Pagos_NumeroComprobante' AND parent_object_id = OBJECT_ID(N'[dbo].[Pagos]'))
    ALTER TABLE [dbo].[Pagos] ADD CONSTRAINT [UQ_Pagos_NumeroComprobante] UNIQUE ([NumeroComprobante] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PedidosRestaurante_Consulta' AND object_id = OBJECT_ID(N'[dbo].[PedidosRestaurante]'))
    CREATE NONCLUSTERED INDEX [IX_PedidosRestaurante_Consulta] ON [dbo].[PedidosRestaurante] ([ReservacionId] ASC, [EstadoPedido] ASC, [FechaPedido] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = N'UQ_PedidosRestaurante_Codigo' AND parent_object_id = OBJECT_ID(N'[dbo].[PedidosRestaurante]'))
    ALTER TABLE [dbo].[PedidosRestaurante] ADD CONSTRAINT [UQ_PedidosRestaurante_Codigo] UNIQUE ([CodigoPedido] ASC);
GO

-- =============================================================================
-- 3. RESTRICCIONES CHECK
-- =============================================================================

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Clientes_Descuento' AND parent_object_id = OBJECT_ID(N'[dbo].[Clientes]'))
    ALTER TABLE [dbo].[Clientes] WITH CHECK ADD CONSTRAINT [CK_Clientes_Descuento] CHECK ([PorcentajeDescuento]>=(0) AND [PorcentajeDescuento]<=(100));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Clientes_TipoDocumento' AND parent_object_id = OBJECT_ID(N'[dbo].[Clientes]'))
    ALTER TABLE [dbo].[Clientes] WITH CHECK ADD CONSTRAINT [CK_Clientes_TipoDocumento] CHECK ([TipoDocumento]=N'Licencia' OR [TipoDocumento]=N'DIMEX' OR [TipoDocumento]=N'DNI' OR [TipoDocumento]=N'Pasaporte' OR [TipoDocumento]=N'Cedula' OR [TipoDocumento]=N'Cédula');
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_ConsumosAdicionales_Cantidad' AND parent_object_id = OBJECT_ID(N'[dbo].[ConsumosAdicionales]'))
    ALTER TABLE [dbo].[ConsumosAdicionales] WITH CHECK ADD CONSTRAINT [CK_ConsumosAdicionales_Cantidad] CHECK ([Cantidad]>(0));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_DetallePedidos_Cantidad' AND parent_object_id = OBJECT_ID(N'[dbo].[DetallePedidos]'))
    ALTER TABLE [dbo].[DetallePedidos] WITH CHECK ADD CONSTRAINT [CK_DetallePedidos_Cantidad] CHECK ([Cantidad]>(0));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_DetallePedidos_Precio' AND parent_object_id = OBJECT_ID(N'[dbo].[DetallePedidos]'))
    ALTER TABLE [dbo].[DetallePedidos] WITH CHECK ADD CONSTRAINT [CK_DetallePedidos_Precio] CHECK ([PrecioUnitario]>(0) AND [Subtotal]>(0));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Facturas_Estado' AND parent_object_id = OBJECT_ID(N'[dbo].[Facturas]'))
    ALTER TABLE [dbo].[Facturas] WITH CHECK ADD CONSTRAINT [CK_Facturas_Estado] CHECK ([EstadoFactura]='Anulada' OR [EstadoFactura]='Pagada' OR [EstadoFactura]='Emitida');
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Habitaciones_EstadoOperativo' AND parent_object_id = OBJECT_ID(N'[dbo].[Habitaciones]'))
    ALTER TABLE [dbo].[Habitaciones] WITH CHECK ADD CONSTRAINT [CK_Habitaciones_EstadoOperativo] CHECK ([EstadoOperativo]='Bloqueada' OR [EstadoOperativo]='En Mantenimiento' OR [EstadoOperativo]='En Limpieza' OR [EstadoOperativo]='Ocupada' OR [EstadoOperativo]='Reservada' OR [EstadoOperativo]='Disponible');
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Habitaciones_Piso' AND parent_object_id = OBJECT_ID(N'[dbo].[Habitaciones]'))
    ALTER TABLE [dbo].[Habitaciones] WITH CHECK ADD CONSTRAINT [CK_Habitaciones_Piso] CHECK ([Piso]>=(1));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Pagos_Estado' AND parent_object_id = OBJECT_ID(N'[dbo].[Pagos]'))
    ALTER TABLE [dbo].[Pagos] WITH CHECK ADD CONSTRAINT [CK_Pagos_Estado] CHECK ([EstadoPago]='Anulado' OR [EstadoPago]='Confirmado');
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Pagos_Metodo' AND parent_object_id = OBJECT_ID(N'[dbo].[Pagos]'))
    ALTER TABLE [dbo].[Pagos] WITH CHECK ADD CONSTRAINT [CK_Pagos_Metodo] CHECK ([MetodoPago]=N'SINPE Movil' OR [MetodoPago]=N'SINPE Móvil' OR [MetodoPago]=N'Transferencia Bancaria' OR [MetodoPago]=N'Tarjeta de Crédito/Débito' OR [MetodoPago]=N'Tarjeta de Débito' OR [MetodoPago]=N'Tarjeta de Crédito' OR [MetodoPago]=N'Efectivo');
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Pagos_Monto' AND parent_object_id = OBJECT_ID(N'[dbo].[Pagos]'))
    ALTER TABLE [dbo].[Pagos] WITH CHECK ADD CONSTRAINT [CK_Pagos_Monto] CHECK ([Monto]>(0));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_PedidosRestaurante_Estado' AND parent_object_id = OBJECT_ID(N'[dbo].[PedidosRestaurante]'))
    ALTER TABLE [dbo].[PedidosRestaurante] WITH CHECK ADD CONSTRAINT [CK_PedidosRestaurante_Estado] CHECK ([EstadoPedido]='Cancelado' OR [EstadoPedido]='Entregado' OR [EstadoPedido]='En Camino' OR [EstadoPedido]='Listo' OR [EstadoPedido]='En preparación' OR [EstadoPedido]='En Cocina' OR [EstadoPedido]='Confirmado' OR [EstadoPedido]='Pendiente' OR [EstadoPedido]='Recibido');
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_PedidosRestaurante_Totales' AND parent_object_id = OBJECT_ID(N'[dbo].[PedidosRestaurante]'))
    ALTER TABLE [dbo].[PedidosRestaurante] WITH CHECK ADD CONSTRAINT [CK_PedidosRestaurante_Totales] CHECK ([Subtotal]>=(0) AND [RecargoRoomService]>=(0) AND [Total]>=(0));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Platillos_Precio' AND parent_object_id = OBJECT_ID(N'[dbo].[Platillos]'))
    ALTER TABLE [dbo].[Platillos] WITH CHECK ADD CONSTRAINT [CK_Platillos_Precio] CHECK ([Precio]>(0));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Platillos_Tiempo' AND parent_object_id = OBJECT_ID(N'[dbo].[Platillos]'))
    ALTER TABLE [dbo].[Platillos] WITH CHECK ADD CONSTRAINT [CK_Platillos_Tiempo] CHECK ([TiempoPreparacionMinutos]>(0));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Reservaciones_Estado' AND parent_object_id = OBJECT_ID(N'[dbo].[Reservaciones]'))
    ALTER TABLE [dbo].[Reservaciones] WITH CHECK ADD CONSTRAINT [CK_Reservaciones_Estado] CHECK ([Estado]='Cancelada' OR [Estado]='Completada' OR [Estado]='EnCurso' OR [Estado]='Confirmada' OR [Estado]='Pendiente Pago');
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Reservaciones_Fechas' AND parent_object_id = OBJECT_ID(N'[dbo].[Reservaciones]'))
    ALTER TABLE [dbo].[Reservaciones] WITH CHECK ADD CONSTRAINT [CK_Reservaciones_Fechas] CHECK ([FechaInicio]<[FechaFin]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Reservaciones_Huespedes' AND parent_object_id = OBJECT_ID(N'[dbo].[Reservaciones]'))
    ALTER TABLE [dbo].[Reservaciones] WITH CHECK ADD CONSTRAINT [CK_Reservaciones_Huespedes] CHECK ([CantidadAdultos]>(0) AND [CantidadNinos]>=(0) AND [CantidadHuespedes]>(0));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Reservaciones_Noches' AND parent_object_id = OBJECT_ID(N'[dbo].[Reservaciones]'))
    ALTER TABLE [dbo].[Reservaciones] WITH CHECK ADD CONSTRAINT [CK_Reservaciones_Noches] CHECK ([NochesHospedaje]>(0));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Roles_TipoInterfaz' AND parent_object_id = OBJECT_ID(N'[dbo].[Roles]'))
    ALTER TABLE [dbo].[Roles] WITH CHECK ADD CONSTRAINT [CK_Roles_TipoInterfaz] CHECK ([TipoInterfaz]=N'Cliente' OR [TipoInterfaz]=N'Limpieza' OR [TipoInterfaz]=N'Cocina' OR [TipoInterfaz]=N'Recepcion' OR [TipoInterfaz]=N'Recepción' OR [TipoInterfaz]=N'Administrativa');
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Temporadas_Factor' AND parent_object_id = OBJECT_ID(N'[dbo].[Temporadas]'))
    ALTER TABLE [dbo].[Temporadas] WITH CHECK ADD CONSTRAINT [CK_Temporadas_Factor] CHECK ([FactorMultiplicador]>=(1.00));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Temporadas_Fechas' AND parent_object_id = OBJECT_ID(N'[dbo].[Temporadas]'))
    ALTER TABLE [dbo].[Temporadas] WITH CHECK ADD CONSTRAINT [CK_Temporadas_Fechas] CHECK ([FechaInicio]<=[FechaFin]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_TiposHabitacion_Capacidad' AND parent_object_id = OBJECT_ID(N'[dbo].[TiposHabitacion]'))
    ALTER TABLE [dbo].[TiposHabitacion] WITH CHECK ADD CONSTRAINT [CK_TiposHabitacion_Capacidad] CHECK ([CapacidadAdultos]>(0) AND [CapacidadNinos]>=(0));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_TiposHabitacion_Precio' AND parent_object_id = OBJECT_ID(N'[dbo].[TiposHabitacion]'))
    ALTER TABLE [dbo].[TiposHabitacion] WITH CHECK ADD CONSTRAINT [CK_TiposHabitacion_Precio] CHECK ([PrecioBasePorNoche]>(0) AND [RecargoPersonaExtra]>=(0));
GO

-- =============================================================================
-- 4. CLAVES FORANEAS (FOREIGN KEYS)
-- =============================================================================

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Acompanantes_Reservaciones' AND parent_object_id = OBJECT_ID(N'[dbo].[AcompanantesReserva]'))
    ALTER TABLE [dbo].[AcompanantesReserva] WITH CHECK ADD CONSTRAINT [FK_Acompanantes_Reservaciones] FOREIGN KEY ([ReservacionId]) REFERENCES [dbo].[Reservaciones] ([Id]) ON DELETE CASCADE;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ConsumosAdicionales_Reservaciones' AND parent_object_id = OBJECT_ID(N'[dbo].[ConsumosAdicionales]'))
    ALTER TABLE [dbo].[ConsumosAdicionales] WITH CHECK ADD CONSTRAINT [FK_ConsumosAdicionales_Reservaciones] FOREIGN KEY ([ReservacionId]) REFERENCES [dbo].[Reservaciones] ([Id]) ON DELETE CASCADE;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ConsumosAdicionales_Usuarios' AND parent_object_id = OBJECT_ID(N'[dbo].[ConsumosAdicionales]'))
    ALTER TABLE [dbo].[ConsumosAdicionales] WITH CHECK ADD CONSTRAINT [FK_ConsumosAdicionales_Usuarios] FOREIGN KEY ([UsuarioRegistroId]) REFERENCES [dbo].[Usuarios] ([Id]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_DetalleFacturas_Facturas' AND parent_object_id = OBJECT_ID(N'[dbo].[DetalleFacturas]'))
    ALTER TABLE [dbo].[DetalleFacturas] WITH CHECK ADD CONSTRAINT [FK_DetalleFacturas_Facturas] FOREIGN KEY ([FacturaId]) REFERENCES [dbo].[Facturas] ([Id]) ON DELETE CASCADE;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_DetallePedidos_Pedidos' AND parent_object_id = OBJECT_ID(N'[dbo].[DetallePedidos]'))
    ALTER TABLE [dbo].[DetallePedidos] WITH CHECK ADD CONSTRAINT [FK_DetallePedidos_Pedidos] FOREIGN KEY ([PedidoId]) REFERENCES [dbo].[PedidosRestaurante] ([Id]) ON DELETE CASCADE;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_DetallePedidos_Platillos' AND parent_object_id = OBJECT_ID(N'[dbo].[DetallePedidos]'))
    ALTER TABLE [dbo].[DetallePedidos] WITH CHECK ADD CONSTRAINT [FK_DetallePedidos_Platillos] FOREIGN KEY ([PlatilloId]) REFERENCES [dbo].[Platillos] ([Id]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Facturas_Clientes' AND parent_object_id = OBJECT_ID(N'[dbo].[Facturas]'))
    ALTER TABLE [dbo].[Facturas] WITH CHECK ADD CONSTRAINT [FK_Facturas_Clientes] FOREIGN KEY ([ClienteId]) REFERENCES [dbo].[Clientes] ([Id]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Facturas_Reservaciones' AND parent_object_id = OBJECT_ID(N'[dbo].[Facturas]'))
    ALTER TABLE [dbo].[Facturas] WITH CHECK ADD CONSTRAINT [FK_Facturas_Reservaciones] FOREIGN KEY ([ReservacionId]) REFERENCES [dbo].[Reservaciones] ([Id]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Facturas_Usuarios' AND parent_object_id = OBJECT_ID(N'[dbo].[Facturas]'))
    ALTER TABLE [dbo].[Facturas] WITH CHECK ADD CONSTRAINT [FK_Facturas_Usuarios] FOREIGN KEY ([UsuarioEmisorId]) REFERENCES [dbo].[Usuarios] ([Id]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Habitaciones_TiposHabitacion' AND parent_object_id = OBJECT_ID(N'[dbo].[Habitaciones]'))
    ALTER TABLE [dbo].[Habitaciones] WITH CHECK ADD CONSTRAINT [FK_Habitaciones_TiposHabitacion] FOREIGN KEY ([TipoHabitacionId]) REFERENCES [dbo].[TiposHabitacion] ([Id]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Pagos_Reservaciones' AND parent_object_id = OBJECT_ID(N'[dbo].[Pagos]'))
    ALTER TABLE [dbo].[Pagos] WITH CHECK ADD CONSTRAINT [FK_Pagos_Reservaciones] FOREIGN KEY ([ReservacionId]) REFERENCES [dbo].[Reservaciones] ([Id]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Pagos_Usuarios' AND parent_object_id = OBJECT_ID(N'[dbo].[Pagos]'))
    ALTER TABLE [dbo].[Pagos] WITH CHECK ADD CONSTRAINT [FK_Pagos_Usuarios] FOREIGN KEY ([UsuarioRegistroId]) REFERENCES [dbo].[Usuarios] ([Id]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_PedidosRestaurante_Reservaciones' AND parent_object_id = OBJECT_ID(N'[dbo].[PedidosRestaurante]'))
    ALTER TABLE [dbo].[PedidosRestaurante] WITH CHECK ADD CONSTRAINT [FK_PedidosRestaurante_Reservaciones] FOREIGN KEY ([ReservacionId]) REFERENCES [dbo].[Reservaciones] ([Id]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_PedidosRestaurante_Usuarios' AND parent_object_id = OBJECT_ID(N'[dbo].[PedidosRestaurante]'))
    ALTER TABLE [dbo].[PedidosRestaurante] WITH CHECK ADD CONSTRAINT [FK_PedidosRestaurante_Usuarios] FOREIGN KEY ([UsuarioSolicitanteId]) REFERENCES [dbo].[Usuarios] ([Id]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Platillos_Categorias' AND parent_object_id = OBJECT_ID(N'[dbo].[Platillos]'))
    ALTER TABLE [dbo].[Platillos] WITH CHECK ADD CONSTRAINT [FK_Platillos_Categorias] FOREIGN KEY ([CategoriaId]) REFERENCES [dbo].[CategoriasPlatillo] ([Id]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Reservaciones_Clientes' AND parent_object_id = OBJECT_ID(N'[dbo].[Reservaciones]'))
    ALTER TABLE [dbo].[Reservaciones] WITH CHECK ADD CONSTRAINT [FK_Reservaciones_Clientes] FOREIGN KEY ([ClienteId]) REFERENCES [dbo].[Clientes] ([Id]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Reservaciones_Habitaciones' AND parent_object_id = OBJECT_ID(N'[dbo].[Reservaciones]'))
    ALTER TABLE [dbo].[Reservaciones] WITH CHECK ADD CONSTRAINT [FK_Reservaciones_Habitaciones] FOREIGN KEY ([HabitacionId]) REFERENCES [dbo].[Habitaciones] ([Id]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Reservaciones_Temporadas' AND parent_object_id = OBJECT_ID(N'[dbo].[Reservaciones]'))
    ALTER TABLE [dbo].[Reservaciones] WITH CHECK ADD CONSTRAINT [FK_Reservaciones_Temporadas] FOREIGN KEY ([TemporadaId]) REFERENCES [dbo].[Temporadas] ([Id]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Reservaciones_Usuarios' AND parent_object_id = OBJECT_ID(N'[dbo].[Reservaciones]'))
    ALTER TABLE [dbo].[Reservaciones] WITH CHECK ADD CONSTRAINT [FK_Reservaciones_Usuarios] FOREIGN KEY ([UsuarioRegistroId]) REFERENCES [dbo].[Usuarios] ([Id]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Usuarios_Clientes' AND parent_object_id = OBJECT_ID(N'[dbo].[Usuarios]'))
    ALTER TABLE [dbo].[Usuarios] WITH CHECK ADD CONSTRAINT [FK_Usuarios_Clientes] FOREIGN KEY ([ClienteId]) REFERENCES [dbo].[Clientes] ([Id]);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Usuarios_Roles' AND parent_object_id = OBJECT_ID(N'[dbo].[Usuarios]'))
    ALTER TABLE [dbo].[Usuarios] WITH CHECK ADD CONSTRAINT [FK_Usuarios_Roles] FOREIGN KEY ([RolId]) REFERENCES [dbo].[Roles] ([Id]);
GO

-- =============================================================================
-- 6. DATOS DE LA BASE DE DATOS
-- =============================================================================

-- Tabla [dbo].[CategoriasPlatillo] (6 registros)
IF NOT EXISTS (SELECT 1 FROM [dbo].[CategoriasPlatillo])
BEGIN
    SET IDENTITY_INSERT [dbo].[CategoriasPlatillo] ON;
    INSERT INTO [dbo].[CategoriasPlatillo] ([Id], [Nombre], [Descripcion], [Activo]) VALUES (1, N'Entradas', N'Aperitivos gourmet, ceviches, sopas y ensaladas frescas.', 1);
    INSERT INTO [dbo].[CategoriasPlatillo] ([Id], [Nombre], [Descripcion], [Activo]) VALUES (2, N'Platos Fuertes', N'Cortes de carne importados, mariscos frescos y especialidades del chef.', 1);
    INSERT INTO [dbo].[CategoriasPlatillo] ([Id], [Nombre], [Descripcion], [Activo]) VALUES (3, N'Guarniciones', N'Acompañamientos selectos para complementar su plato fuerte.', 1);
    INSERT INTO [dbo].[CategoriasPlatillo] ([Id], [Nombre], [Descripcion], [Activo]) VALUES (4, N'Postres', N'Repostería artesanal y postres de la casa.', 1);
    INSERT INTO [dbo].[CategoriasPlatillo] ([Id], [Nombre], [Descripcion], [Activo]) VALUES (5, N'Bebidas', N'Jugos naturales, refrescos, cafés e infusiones.', 1);
    INSERT INTO [dbo].[CategoriasPlatillo] ([Id], [Nombre], [Descripcion], [Activo]) VALUES (6, N'Vinos', N'Selección de vinos tintos, blancos y espumosos de la cava del hotel.', 1);
    SET IDENTITY_INSERT [dbo].[CategoriasPlatillo] OFF;
END
GO

-- Tabla [dbo].[Clientes] (6 registros)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Clientes])
BEGIN
    SET IDENTITY_INSERT [dbo].[Clientes] ON;
    INSERT INTO [dbo].[Clientes] ([Id], [TipoDocumento], [NumeroDocumento], [Nombres], [Apellidos], [Nacionalidad], [FechaNacimiento], [Email], [Telefono], [TelefonoEmergencia], [DireccionResidencia], [PreferenciasHabitacion], [EsClienteFrecuente], [PorcentajeDescuento], [TotalFacturadoAcumulado], [FechaRegistro], [Activo]) VALUES (1, N'Cedula', N'1-1452-0896', N'Carlos Andrés', N'Mora Vargas', N'Costarricense', '1988-05-14', N'cmora@correo.cr', N'+506 8811-2233', N'+506 8899-0011', N'San José, Escazú', N'Piso alto, cama king, lejos del ascensor', 1, 10.00, 810838.80, '2026-11-15T21:17:57.722', 1);
    INSERT INTO [dbo].[Clientes] ([Id], [TipoDocumento], [NumeroDocumento], [Nombres], [Apellidos], [Nacionalidad], [FechaNacimiento], [Email], [Telefono], [TelefonoEmergencia], [DireccionResidencia], [PreferenciasHabitacion], [EsClienteFrecuente], [PorcentajeDescuento], [TotalFacturadoAcumulado], [FechaRegistro], [Activo]) VALUES (2, N'Pasaporte', N'US99482710', N'Sarah Elizabeth', N'Jenkins', N'Estadounidense', '1992-09-21', N'sjenkins@global.com', N'+1 305-555-0192', N'+1 305-555-0199', N'Miami, Florida, USA', N'Vista al mar, almohadas hipoalergénicas', 1, 15.00, 1744200.00, '2026-11-15T21:17:57.722', 1);
    INSERT INTO [dbo].[Clientes] ([Id], [TipoDocumento], [NumeroDocumento], [Nombres], [Apellidos], [Nacionalidad], [FechaNacimiento], [Email], [Telefono], [TelefonoEmergencia], [DireccionResidencia], [PreferenciasHabitacion], [EsClienteFrecuente], [PorcentajeDescuento], [TotalFacturadoAcumulado], [FechaRegistro], [Activo]) VALUES (3, N'DNI', N'45892103', N'Martín Alejandro', N'Gómez Ríos', N'Argentino', '1985-11-03', N'mgomez@correo.ar', N'+54 9 11 4455-66', NULL, N'Buenos Aires, Palermo', N'Cerca del restaurante', 0, 0.00, 0.00, '2026-11-15T21:17:57.722', 1);
    INSERT INTO [dbo].[Clientes] ([Id], [TipoDocumento], [NumeroDocumento], [Nombres], [Apellidos], [Nacionalidad], [FechaNacimiento], [Email], [Telefono], [TelefonoEmergencia], [DireccionResidencia], [PreferenciasHabitacion], [EsClienteFrecuente], [PorcentajeDescuento], [TotalFacturadoAcumulado], [FechaRegistro], [Activo]) VALUES (4, N'Cedula', N'2-0741-0963', N'Laura Sofía', N'Solís Rojas', N'Costarricense', '1995-02-18', N'lsolis@correo.cr', N'+506 7122-3344', N'+506 2440-1122', N'Alajuela Centro', N'Habitación silenciosa en primer piso', 0, 0.00, 229500.00, '2026-11-15T21:17:57.722', 1);
    INSERT INTO [dbo].[Clientes] ([Id], [TipoDocumento], [NumeroDocumento], [Nombres], [Apellidos], [Nacionalidad], [FechaNacimiento], [Email], [Telefono], [TelefonoEmergencia], [DireccionResidencia], [PreferenciasHabitacion], [EsClienteFrecuente], [PorcentajeDescuento], [TotalFacturadoAcumulado], [FechaRegistro], [Activo]) VALUES (5, N'Cédula', N'209040439', N'Luis Fabian', N'Cruz Herrea', N'Costarricense', '2008-05-15', N'luisfch1508@gmail.com', N'+506 8588-97587', N'', NULL, N'', 0, 0.00, 207137.50, '0001-01-01T00:00:00.000', 1);
    INSERT INTO [dbo].[Clientes] ([Id], [TipoDocumento], [NumeroDocumento], [Nombres], [Apellidos], [Nacionalidad], [FechaNacimiento], [Email], [Telefono], [TelefonoEmergencia], [DireccionResidencia], [PreferenciasHabitacion], [EsClienteFrecuente], [PorcentajeDescuento], [TotalFacturadoAcumulado], [FechaRegistro], [Activo]) VALUES (6, N'Cédula', N'106610424', N'Viviana', N'Herrera Corrales', N'Española', '1992-09-25', N'vivianahc82@gmail.com', N'+34 912 345 678', NULL, NULL, NULL, 0, 0.00, 229960.00, '2026-12-12T13:15:39.503', 1);
    SET IDENTITY_INSERT [dbo].[Clientes] OFF;
END
GO

-- Tabla [dbo].[Platillos] (11 registros)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Platillos])
BEGIN
    SET IDENTITY_INSERT [dbo].[Platillos] ON;
    INSERT INTO [dbo].[Platillos] ([Id], [CategoriaId], [Nombre], [Descripcion], [Precio], [TiempoPreparacionMinutos], [ImagenUrl], [Disponible], [Activo]) VALUES (1, 1, N'Ceviche de Corvina Tropical', N'Corvina fresca marinada en limón mandarino con chips de plátano.', 7395.00, 15, N'ceviche.jpg', 1, 1);
    INSERT INTO [dbo].[Platillos] ([Id], [CategoriaId], [Nombre], [Descripcion], [Precio], [TiempoPreparacionMinutos], [ImagenUrl], [Disponible], [Activo]) VALUES (2, 1, N'Carpaccio de Lomito al Parmesano', N'Finas láminas de res con aceite de trufa y lascas de parmesano.', 8160.00, 12, N'carpaccio.jpg', 1, 1);
    INSERT INTO [dbo].[Platillos] ([Id], [CategoriaId], [Nombre], [Descripcion], [Precio], [TiempoPreparacionMinutos], [ImagenUrl], [Disponible], [Activo]) VALUES (3, 2, N'Salmón Glaseado al Maracuyá', N'Filete de salmón noruego a la parrilla con salsa de maracuyá.', 14280.00, 25, N'salmon.jpg', 1, 1);
    INSERT INTO [dbo].[Platillos] ([Id], [CategoriaId], [Nombre], [Descripcion], [Precio], [TiempoPreparacionMinutos], [ImagenUrl], [Disponible], [Activo]) VALUES (4, 2, N'Lomito Prime en Salsa de Hongos', N'Corte de 300g a la parrilla con reducción cremosa de portobellos.', 17340.00, 30, N'lomito.jpg', 1, 1);
    INSERT INTO [dbo].[Platillos] ([Id], [CategoriaId], [Nombre], [Descripcion], [Precio], [TiempoPreparacionMinutos], [ImagenUrl], [Disponible], [Activo]) VALUES (5, 3, N'Puré Rústico de Papas al Ajo', N'Papas majadas con mantequilla clarificada y romero fresco.', 3315.00, 10, N'pure.jpg', 1, 1);
    INSERT INTO [dbo].[Platillos] ([Id], [CategoriaId], [Nombre], [Descripcion], [Precio], [TiempoPreparacionMinutos], [ImagenUrl], [Disponible], [Activo]) VALUES (6, 3, N'Espárragos Verdes a la Parrilla', N'Espárragos salteados con aceite de oliva extra virgen y sal marina.', 3825.00, 10, N'esparragos.jpg', 1, 1);
    INSERT INTO [dbo].[Platillos] ([Id], [CategoriaId], [Nombre], [Descripcion], [Precio], [TiempoPreparacionMinutos], [ImagenUrl], [Disponible], [Activo]) VALUES (7, 4, N'Volcán de Chocolate Belga', N'Bizcocho tibio de chocolate con centro líquido y helado artesanal.', 5610.00, 18, N'volcan.jpg', 1, 1);
    INSERT INTO [dbo].[Platillos] ([Id], [CategoriaId], [Nombre], [Descripcion], [Precio], [TiempoPreparacionMinutos], [ImagenUrl], [Disponible], [Activo]) VALUES (8, 4, N'Cheesecake de Frutos Rojos', N'Tarta cremosa de queso con coulis artesanal de fresas y moras.', 4845.00, 10, N'cheesecake.jpg', 1, 1);
    INSERT INTO [dbo].[Platillos] ([Id], [CategoriaId], [Nombre], [Descripcion], [Precio], [TiempoPreparacionMinutos], [ImagenUrl], [Disponible], [Activo]) VALUES (9, 5, N'Limonada Frappé con Hierbabuena', N'Bebida natural refrescante con hojas de menta fresca.', 2295.00, 5, N'limonada.jpg', 1, 1);
    INSERT INTO [dbo].[Platillos] ([Id], [CategoriaId], [Nombre], [Descripcion], [Precio], [TiempoPreparacionMinutos], [ImagenUrl], [Disponible], [Activo]) VALUES (10, 6, N'Copa de Vino Tinto Cabernet', N'Vino Reserva Especial cosecha seleccionada de la cava.', 6120.00, 3, N'vino_cabernet.jpg', 1, 1);
    INSERT INTO [dbo].[Platillos] ([Id], [CategoriaId], [Nombre], [Descripcion], [Precio], [TiempoPreparacionMinutos], [ImagenUrl], [Disponible], [Activo]) VALUES (11, 4, N'Postre de Piña', N'Piña picada en gajos pequeños bañados en leche condensada', 2000.00, 10, NULL, 1, 0);
    SET IDENTITY_INSERT [dbo].[Platillos] OFF;
END
GO

-- Tabla [dbo].[Roles] (4 registros)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Roles])
BEGIN
    SET IDENTITY_INSERT [dbo].[Roles] ON;
    INSERT INTO [dbo].[Roles] ([Id], [Nombre], [TipoInterfaz], [Descripcion], [Activo]) VALUES (1, N'Administrador', N'Administrativa', N'Control total del hotel, catálogo de habitaciones, tarifas, usuarios y reportes.', 1);
    INSERT INTO [dbo].[Roles] ([Id], [Nombre], [TipoInterfaz], [Descripcion], [Activo]) VALUES (2, N'Recepcionista', N'Administrativa', N'Gestión de reservas, check-in, check-out, cobros y facturación en recepción.', 1);
    INSERT INTO [dbo].[Roles] ([Id], [Nombre], [TipoInterfaz], [Descripcion], [Activo]) VALUES (3, N'Restaurante', N'Administrativa', N'Administración del menú de platillos y control de comandas de cocina/salón.', 1);
    INSERT INTO [dbo].[Roles] ([Id], [Nombre], [TipoInterfaz], [Descripcion], [Activo]) VALUES (4, N'Cliente', N'Cliente', N'Portal de autogestión para huéspedes: reservar habitaciones y pedir platillos.', 1);
    SET IDENTITY_INSERT [dbo].[Roles] OFF;
END
GO

-- Tabla [dbo].[Temporadas] (4 registros)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Temporadas])
BEGIN
    SET IDENTITY_INSERT [dbo].[Temporadas] ON;
    INSERT INTO [dbo].[Temporadas] ([Id], [Nombre], [FechaInicio], [FechaFin], [FactorMultiplicador], [SobretasaFinDeSemana], [Descripcion], [Activo]) VALUES (1, N'Temporada Regular 2026', '2026-01-01', '2026-12-31', 1.00, 10.00, N'Tarifa base estándar durante el año', 1);
    INSERT INTO [dbo].[Temporadas] ([Id], [Nombre], [FechaInicio], [FechaFin], [FactorMultiplicador], [SobretasaFinDeSemana], [Descripcion], [Activo]) VALUES (2, N'Semana Santa 2026', '2026-03-29', '2026-04-05', 1.30, 15.00, N'Temporada alta de Semana Santa (+30%)', 1);
    INSERT INTO [dbo].[Temporadas] ([Id], [Nombre], [FechaInicio], [FechaFin], [FactorMultiplicador], [SobretasaFinDeSemana], [Descripcion], [Activo]) VALUES (3, N'Temporada Alta de Verano 2026', '2026-07-01', '2026-08-31', 1.25, 15.00, N'Vacaciones de medio año (+25%)', 1);
    INSERT INTO [dbo].[Temporadas] ([Id], [Nombre], [FechaInicio], [FechaFin], [FactorMultiplicador], [SobretasaFinDeSemana], [Descripcion], [Activo]) VALUES (4, N'Temporada Navideña 2026', '2026-12-15', '2026-12-31', 1.40, 20.00, N'Temporada de Navidad y Fin de Año (+40%)', 1);
    SET IDENTITY_INSERT [dbo].[Temporadas] OFF;
END
GO

-- Tabla [dbo].[TiposHabitacion] (5 registros)
IF NOT EXISTS (SELECT 1 FROM [dbo].[TiposHabitacion])
BEGIN
    SET IDENTITY_INSERT [dbo].[TiposHabitacion] ON;
    INSERT INTO [dbo].[TiposHabitacion] ([Id], [Nombre], [Descripcion], [CapacidadAdultos], [CapacidadNinos], [PrecioBasePorNoche], [RecargoPersonaExtra], [Activo]) VALUES (1, N'Simple', N'Habitación individual ejecutiva con cama Queen y escritorio de trabajo.', 1, 1, 33150.00, 7650.00, 1);
    INSERT INTO [dbo].[TiposHabitacion] ([Id], [Nombre], [Descripcion], [CapacidadAdultos], [CapacidadNinos], [PrecioBasePorNoche], [RecargoPersonaExtra], [Activo]) VALUES (2, N'Doble Estándar', N'Habitación confortable equipada con dos camas matrimoniales.', 2, 2, 48450.00, 10200.00, 1);
    INSERT INTO [dbo].[TiposHabitacion] ([Id], [Nombre], [Descripcion], [CapacidadAdultos], [CapacidadNinos], [PrecioBasePorNoche], [RecargoPersonaExtra], [Activo]) VALUES (3, N'Familiar', N'Habitación amplia para familias con cama King y camarotes.', 4, 3, 73950.00, 10200.00, 1);
    INSERT INTO [dbo].[TiposHabitacion] ([Id], [Nombre], [Descripcion], [CapacidadAdultos], [CapacidadNinos], [PrecioBasePorNoche], [RecargoPersonaExtra], [Activo]) VALUES (4, N'Suite Ejecutiva', N'Suite de lujo con sala de estar independiente, minibar y vista al mar.', 2, 1, 91800.00, 15300.00, 1);
    INSERT INTO [dbo].[TiposHabitacion] ([Id], [Nombre], [Descripcion], [CapacidadAdultos], [CapacidadNinos], [PrecioBasePorNoche], [RecargoPersonaExtra], [Activo]) VALUES (5, N'Suite Presidencial', N'Penthouse de máximo lujo con jacuzzi privado, terraza al mar y comedor.', 4, 2, 178500.00, 25500.00, 1);
    SET IDENTITY_INSERT [dbo].[TiposHabitacion] OFF;
END
GO

-- Tabla [dbo].[Habitaciones] (11 registros)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Habitaciones])
BEGIN
    SET IDENTITY_INSERT [dbo].[Habitaciones] ON;
    INSERT INTO [dbo].[Habitaciones] ([Id], [Numero], [Piso], [TipoHabitacionId], [EstadoOperativo], [TieneJacuzzi], [TieneVistaMar], [TieneWifi6], [TieneFrigobar], [ListaAmenidades], [Observaciones], [Activo]) VALUES (1, N'101', 1, 1, N'Disponible', 0, 0, 1, 1, N'Wi-Fi 6, Frigobar', N'Cerca de recepción', 1);
    INSERT INTO [dbo].[Habitaciones] ([Id], [Numero], [Piso], [TipoHabitacionId], [EstadoOperativo], [TieneJacuzzi], [TieneVistaMar], [TieneWifi6], [TieneFrigobar], [ListaAmenidades], [Observaciones], [Activo]) VALUES (2, N'102', 1, 1, N'En Limpieza', 0, 0, 1, 1, N'Wi-Fi 6, Frigobar', N'Huésped en estadía activa', 1);
    INSERT INTO [dbo].[Habitaciones] ([Id], [Numero], [Piso], [TipoHabitacionId], [EstadoOperativo], [TieneJacuzzi], [TieneVistaMar], [TieneWifi6], [TieneFrigobar], [ListaAmenidades], [Observaciones], [Activo]) VALUES (3, N'103', 1, 2, N'Disponible', 0, 0, 1, 1, NULL, N'Recién desocupada', 1);
    INSERT INTO [dbo].[Habitaciones] ([Id], [Numero], [Piso], [TipoHabitacionId], [EstadoOperativo], [TieneJacuzzi], [TieneVistaMar], [TieneWifi6], [TieneFrigobar], [ListaAmenidades], [Observaciones], [Activo]) VALUES (4, N'201', 2, 2, N'Disponible', 0, 1, 1, 1, N'Vista al mar, Wi-Fi 6, Frigobar', N'Balcón lateral', 1);
    INSERT INTO [dbo].[Habitaciones] ([Id], [Numero], [Piso], [TipoHabitacionId], [EstadoOperativo], [TieneJacuzzi], [TieneVistaMar], [TieneWifi6], [TieneFrigobar], [ListaAmenidades], [Observaciones], [Activo]) VALUES (5, N'202', 2, 2, N'Reservada', 0, 1, 1, 1, N'Vista al mar, Wi-Fi 6, Frigobar', N'Reservada para próxima semana', 1);
    INSERT INTO [dbo].[Habitaciones] ([Id], [Numero], [Piso], [TipoHabitacionId], [EstadoOperativo], [TieneJacuzzi], [TieneVistaMar], [TieneWifi6], [TieneFrigobar], [ListaAmenidades], [Observaciones], [Activo]) VALUES (6, N'203', 2, 3, N'Reservada', 0, 1, 1, 1, N'Vista al mar, Wi-Fi 6, Frigobar', N'Especial para familias', 1);
    INSERT INTO [dbo].[Habitaciones] ([Id], [Numero], [Piso], [TipoHabitacionId], [EstadoOperativo], [TieneJacuzzi], [TieneVistaMar], [TieneWifi6], [TieneFrigobar], [ListaAmenidades], [Observaciones], [Activo]) VALUES (7, N'301', 3, 4, N'En Mantenimiento', 1, 1, 1, 1, NULL, N'Luz de pared', 1);
    INSERT INTO [dbo].[Habitaciones] ([Id], [Numero], [Piso], [TipoHabitacionId], [EstadoOperativo], [TieneJacuzzi], [TieneVistaMar], [TieneWifi6], [TieneFrigobar], [ListaAmenidades], [Observaciones], [Activo]) VALUES (8, N'302', 3, 4, N'En Mantenimiento', 1, 1, 1, 1, N'Jacuzzi, Vista al mar, Wi-Fi 6, Frigobar', N'Mantenimiento de A/C', 1);
    INSERT INTO [dbo].[Habitaciones] ([Id], [Numero], [Piso], [TipoHabitacionId], [EstadoOperativo], [TieneJacuzzi], [TieneVistaMar], [TieneWifi6], [TieneFrigobar], [ListaAmenidades], [Observaciones], [Activo]) VALUES (9, N'401', 4, 5, N'En Limpieza', 1, 1, 1, 1, N'Jacuzzi, Vista al mar, Wi-Fi 6, Frigobar', N'Suite Presidencial Norte', 1);
    INSERT INTO [dbo].[Habitaciones] ([Id], [Numero], [Piso], [TipoHabitacionId], [EstadoOperativo], [TieneJacuzzi], [TieneVistaMar], [TieneWifi6], [TieneFrigobar], [ListaAmenidades], [Observaciones], [Activo]) VALUES (10, N'402', 4, 5, N'Disponible', 1, 1, 1, 1, N'Jacuzzi, Vista al mar, Wi-Fi 6, Frigobar', N'Bloqueada por evento VIP', 1);
    INSERT INTO [dbo].[Habitaciones] ([Id], [Numero], [Piso], [TipoHabitacionId], [EstadoOperativo], [TieneJacuzzi], [TieneVistaMar], [TieneWifi6], [TieneFrigobar], [ListaAmenidades], [Observaciones], [Activo]) VALUES (11, N'104', 1, 1, N'En Limpieza', 1, 0, 1, 0, NULL, N'Cerca del bosque', 1);
    SET IDENTITY_INSERT [dbo].[Habitaciones] OFF;
END
GO

-- Tabla [dbo].[Usuarios] (9 registros)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Usuarios])
BEGIN
    SET IDENTITY_INSERT [dbo].[Usuarios] ON;
    INSERT INTO [dbo].[Usuarios] ([Id], [RolId], [ClienteId], [NombreUsuario], [PasswordHash], [Nombres], [Apellidos], [Email], [Telefono], [UltimoAcceso], [FechaRegistro], [Activo]) VALUES (1, 1, NULL, N'admin', N'03AC674216F3E15C761EE1A5E255F067953623C8B388B4459E13F978D7C846F4', N'Administrador', N'General', N'admin@hotel.com', N'+506 2200-0001', '2026-12-13T11:14:38.668', '2026-11-15T21:17:57.756', 1);
    INSERT INTO [dbo].[Usuarios] ([Id], [RolId], [ClienteId], [NombreUsuario], [PasswordHash], [Nombres], [Apellidos], [Email], [Telefono], [UltimoAcceso], [FechaRegistro], [Activo]) VALUES (2, 2, NULL, N'recepcion', N'03AC674216F3E15C761EE1A5E255F067953623C8B388B4459E13F978D7C846F4', N'Valeria', N'Castro', N'vcastro@hotel.com', N'+506 2200-0002', '2026-12-13T10:54:08.231', '2026-11-15T21:17:57.756', 1);
    INSERT INTO [dbo].[Usuarios] ([Id], [RolId], [ClienteId], [NombreUsuario], [PasswordHash], [Nombres], [Apellidos], [Email], [Telefono], [UltimoAcceso], [FechaRegistro], [Activo]) VALUES (3, 3, NULL, N'cocina', N'03AC674216F3E15C761EE1A5E255F067953623C8B388B4459E13F978D7C846F4', N'Roberto', N'Méndez', N'rmendez@hotel.com', N'+506 2200-0003', '2026-12-12T23:43:33.322', '2026-11-15T21:17:57.756', 1);
    INSERT INTO [dbo].[Usuarios] ([Id], [RolId], [ClienteId], [NombreUsuario], [PasswordHash], [Nombres], [Apellidos], [Email], [Telefono], [UltimoAcceso], [FechaRegistro], [Activo]) VALUES (4, 4, 1, N'cmora', N'123456', N'Carlos Andrés', N'Mora Vargas', N'cmora@correo.cr', N'+506 8811-2233', NULL, '2026-11-15T21:17:57.756', 1);
    INSERT INTO [dbo].[Usuarios] ([Id], [RolId], [ClienteId], [NombreUsuario], [PasswordHash], [Nombres], [Apellidos], [Email], [Telefono], [UltimoAcceso], [FechaRegistro], [Activo]) VALUES (5, 4, 2, N'sjenkins', N'123456', N'Sarah Elizabeth', N'Jenkins', N'sjenkins@global.com', N'+1 305-555-0192', NULL, '2026-11-15T21:17:57.756', 1);
    INSERT INTO [dbo].[Usuarios] ([Id], [RolId], [ClienteId], [NombreUsuario], [PasswordHash], [Nombres], [Apellidos], [Email], [Telefono], [UltimoAcceso], [FechaRegistro], [Activo]) VALUES (6, 4, 3, N'mgomez', N'123456', N'Martín Alejandro', N'Gómez Ríos', N'mgomez@correo.ar', N'+54 9 11 4455-66', NULL, '2026-11-15T21:17:57.756', 1);
    INSERT INTO [dbo].[Usuarios] ([Id], [RolId], [ClienteId], [NombreUsuario], [PasswordHash], [Nombres], [Apellidos], [Email], [Telefono], [UltimoAcceso], [FechaRegistro], [Activo]) VALUES (7, 4, 4, N'lsolis', N'123456', N'Laura Sofía', N'Solís Rojas', N'lsolis@correo.cr', N'+506 7122-3344', NULL, '2026-11-15T21:17:57.756', 1);
    INSERT INTO [dbo].[Usuarios] ([Id], [RolId], [ClienteId], [NombreUsuario], [PasswordHash], [Nombres], [Apellidos], [Email], [Telefono], [UltimoAcceso], [FechaRegistro], [Activo]) VALUES (8, 4, 5, N'luisfch', N'03AC674216F3E15C761EE1A5E255F067953623C8B388B4459E13F978D7C846F4', N'Luis Fabian', N'Cruz Herrea', N'luisfch1508@gmail.com', N'+506 8588-97587', '2026-12-13T10:53:08.941', '2026-12-08T23:08:33.592', 1);
    INSERT INTO [dbo].[Usuarios] ([Id], [RolId], [ClienteId], [NombreUsuario], [PasswordHash], [Nombres], [Apellidos], [Email], [Telefono], [UltimoAcceso], [FechaRegistro], [Activo]) VALUES (9, 4, 6, N'vivi', N'03AC674216F3E15C761EE1A5E255F067953623C8B388B4459E13F978D7C846F4', N'Viviana', N'Herrera Corrales', N'vivianahc82@gmail.com', N'+34 912 345 678', '2026-12-13T11:14:04.055', '2026-12-12T13:15:40.803', 1);
    SET IDENTITY_INSERT [dbo].[Usuarios] OFF;
END
GO

-- Tabla [dbo].[Reservaciones] (11 registros)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Reservaciones])
BEGIN
    SET IDENTITY_INSERT [dbo].[Reservaciones] ON;
    INSERT INTO [dbo].[Reservaciones] ([Id], [Codigo], [ClienteId], [HabitacionId], [TemporadaId], [UsuarioRegistroId], [FechaRegistro], [FechaInicio], [FechaFin], [CantidadAdultos], [CantidadNinos], [CantidadHuespedes], [NochesHospedaje], [Estado], [TarifaBasePorNoche], [FactorTemporada], [RecargoFinDeSemana], [RecargoPersonasExtra], [DescuentoCliente], [SubtotalHospedaje], [TotalConsumosRestaurante], [TotalConsumosMinibarOtros], [AjustesAutorizados], [PorcentajeIVA], [MontoIVA], [CostoTotal], [PorcentajeAnticipo], [MontoAnticipoRequerido], [TotalPagado], [SaldoPendiente], [FechaHoraCheckInReal], [FechaHoraCheckOutReal], [CodigoLlaveMagnetica], [InspeccionHabitacionOk], [ObservacionesCheckOut], [Observaciones]) VALUES (1, N'RES-2026-0001', 1, 2, 1, 4, '2026-11-15T21:17:57.863', '2026-11-13T21:17:57.863', '2026-11-17T21:17:57.863', 1, 0, 1, 4, N'Completada', 33150.00, 1.00, 0.00, 0.00, 13260.00, 119340.00, 23970.00, 6120.00, 0.00, 13.00, 15514.20, 164944.20, 30.00, 49483.26, 173338.80, 0.00, '2026-11-13T21:17:57.863', '2026-12-11T13:04:47.489', N'KEY-102-ACTIVE', 1, NULL, N'Reserva creada desde el portal de cliente. Huésped en habitación.');
    INSERT INTO [dbo].[Reservaciones] ([Id], [Codigo], [ClienteId], [HabitacionId], [TemporadaId], [UsuarioRegistroId], [FechaRegistro], [FechaInicio], [FechaFin], [CantidadAdultos], [CantidadNinos], [CantidadHuespedes], [NochesHospedaje], [Estado], [TarifaBasePorNoche], [FactorTemporada], [RecargoFinDeSemana], [RecargoPersonasExtra], [DescuentoCliente], [SubtotalHospedaje], [TotalConsumosRestaurante], [TotalConsumosMinibarOtros], [AjustesAutorizados], [PorcentajeIVA], [MontoIVA], [CostoTotal], [PorcentajeAnticipo], [MontoAnticipoRequerido], [TotalPagado], [SaldoPendiente], [FechaHoraCheckInReal], [FechaHoraCheckOutReal], [CodigoLlaveMagnetica], [InspeccionHabitacionOk], [ObservacionesCheckOut], [Observaciones]) VALUES (2, N'RES-2026-0002', 2, 5, 1, 5, '2026-11-15T21:17:57.863', '2026-11-18T21:17:57.863', '2026-11-21T21:17:57.863', 2, 1, 3, 3, N'Confirmada', 48450.00, 1.00, 0.00, 0.00, 21802.50, 123547.50, 0.00, 0.00, 0.00, 13.00, 16061.18, 139608.68, 30.00, 41882.60, 43350.00, 96258.68, NULL, NULL, NULL, 0, NULL, N'Reserva confirmada con anticipo pagado. Pendiente de Check-in.');
    INSERT INTO [dbo].[Reservaciones] ([Id], [Codigo], [ClienteId], [HabitacionId], [TemporadaId], [UsuarioRegistroId], [FechaRegistro], [FechaInicio], [FechaFin], [CantidadAdultos], [CantidadNinos], [CantidadHuespedes], [NochesHospedaje], [Estado], [TarifaBasePorNoche], [FactorTemporada], [RecargoFinDeSemana], [RecargoPersonasExtra], [DescuentoCliente], [SubtotalHospedaje], [TotalConsumosRestaurante], [TotalConsumosMinibarOtros], [AjustesAutorizados], [PorcentajeIVA], [MontoIVA], [CostoTotal], [PorcentajeAnticipo], [MontoAnticipoRequerido], [TotalPagado], [SaldoPendiente], [FechaHoraCheckInReal], [FechaHoraCheckOutReal], [CodigoLlaveMagnetica], [InspeccionHabitacionOk], [ObservacionesCheckOut], [Observaciones]) VALUES (3, N'RES-2026-8375', 5, 1, NULL, 8, '2026-12-09T20:52:18.719', '2026-12-11T00:00:00.000', '2026-12-13T00:00:00.000', 1, 0, 1, 2, N'Cancelada', 33150.00, 1.00, 0.00, 0.00, 0.00, 66300.00, 18105.00, 0.00, 0.00, 13.00, 8619.00, 93024.00, 30.00, 27907.20, 56508.00, 0.00, NULL, NULL, NULL, 0, NULL, N'Dejar muchos jabones');
    INSERT INTO [dbo].[Reservaciones] ([Id], [Codigo], [ClienteId], [HabitacionId], [TemporadaId], [UsuarioRegistroId], [FechaRegistro], [FechaInicio], [FechaFin], [CantidadAdultos], [CantidadNinos], [CantidadHuespedes], [NochesHospedaje], [Estado], [TarifaBasePorNoche], [FactorTemporada], [RecargoFinDeSemana], [RecargoPersonasExtra], [DescuentoCliente], [SubtotalHospedaje], [TotalConsumosRestaurante], [TotalConsumosMinibarOtros], [AjustesAutorizados], [PorcentajeIVA], [MontoIVA], [CostoTotal], [PorcentajeAnticipo], [MontoAnticipoRequerido], [TotalPagado], [SaldoPendiente], [FechaHoraCheckInReal], [FechaHoraCheckOutReal], [CodigoLlaveMagnetica], [InspeccionHabitacionOk], [ObservacionesCheckOut], [Observaciones]) VALUES (4, N'RES-2026-2650', 6, 7, NULL, 9, '2026-12-12T13:16:56.081', '2026-12-12T00:00:00.000', '2026-12-13T00:00:00.000', 2, 1, 3, 1, N'Cancelada', 91800.00, 1.00, 0.00, 0.00, 0.00, 91800.00, 0.00, 0.00, 0.00, 13.00, 11934.00, 103734.00, 30.00, 31120.20, 31120.20, 0.00, '2026-12-12T13:17:49.604', NULL, N'KEY-7-131749', 0, NULL, N'');
    INSERT INTO [dbo].[Reservaciones] ([Id], [Codigo], [ClienteId], [HabitacionId], [TemporadaId], [UsuarioRegistroId], [FechaRegistro], [FechaInicio], [FechaFin], [CantidadAdultos], [CantidadNinos], [CantidadHuespedes], [NochesHospedaje], [Estado], [TarifaBasePorNoche], [FactorTemporada], [RecargoFinDeSemana], [RecargoPersonasExtra], [DescuentoCliente], [SubtotalHospedaje], [TotalConsumosRestaurante], [TotalConsumosMinibarOtros], [AjustesAutorizados], [PorcentajeIVA], [MontoIVA], [CostoTotal], [PorcentajeAnticipo], [MontoAnticipoRequerido], [TotalPagado], [SaldoPendiente], [FechaHoraCheckInReal], [FechaHoraCheckOutReal], [CodigoLlaveMagnetica], [InspeccionHabitacionOk], [ObservacionesCheckOut], [Observaciones]) VALUES (5, N'RES-2026-5095', 6, 2, NULL, 9, '2026-12-12T13:18:46.513', '2026-12-13T00:00:00.000', '2026-12-15T00:00:00.000', 2, 0, 2, 2, N'Cancelada', 33150.00, 1.00, 0.00, 0.00, 0.00, 66300.00, 0.00, 0.00, 0.00, 13.00, 8619.00, 74919.00, 30.00, 22475.70, 0.00, 0.00, NULL, NULL, NULL, 0, NULL, N'');
    INSERT INTO [dbo].[Reservaciones] ([Id], [Codigo], [ClienteId], [HabitacionId], [TemporadaId], [UsuarioRegistroId], [FechaRegistro], [FechaInicio], [FechaFin], [CantidadAdultos], [CantidadNinos], [CantidadHuespedes], [NochesHospedaje], [Estado], [TarifaBasePorNoche], [FactorTemporada], [RecargoFinDeSemana], [RecargoPersonasExtra], [DescuentoCliente], [SubtotalHospedaje], [TotalConsumosRestaurante], [TotalConsumosMinibarOtros], [AjustesAutorizados], [PorcentajeIVA], [MontoIVA], [CostoTotal], [PorcentajeAnticipo], [MontoAnticipoRequerido], [TotalPagado], [SaldoPendiente], [FechaHoraCheckInReal], [FechaHoraCheckOutReal], [CodigoLlaveMagnetica], [InspeccionHabitacionOk], [ObservacionesCheckOut], [Observaciones]) VALUES (6, N'RES-2026-6048', 6, 7, NULL, 9, '2026-12-12T13:19:34.845', '2026-12-13T00:00:00.000', '2026-12-15T00:00:00.000', 2, 0, 2, 2, N'Cancelada', 91800.00, 1.00, 0.00, 0.00, 0.00, 183600.00, 0.00, 0.00, 0.00, 13.00, 23868.00, 207468.00, 30.00, 62240.40, 0.00, 0.00, NULL, NULL, NULL, 0, NULL, N'');
    INSERT INTO [dbo].[Reservaciones] ([Id], [Codigo], [ClienteId], [HabitacionId], [TemporadaId], [UsuarioRegistroId], [FechaRegistro], [FechaInicio], [FechaFin], [CantidadAdultos], [CantidadNinos], [CantidadHuespedes], [NochesHospedaje], [Estado], [TarifaBasePorNoche], [FactorTemporada], [RecargoFinDeSemana], [RecargoPersonasExtra], [DescuentoCliente], [SubtotalHospedaje], [TotalConsumosRestaurante], [TotalConsumosMinibarOtros], [AjustesAutorizados], [PorcentajeIVA], [MontoIVA], [CostoTotal], [PorcentajeAnticipo], [MontoAnticipoRequerido], [TotalPagado], [SaldoPendiente], [FechaHoraCheckInReal], [FechaHoraCheckOutReal], [CodigoLlaveMagnetica], [InspeccionHabitacionOk], [ObservacionesCheckOut], [Observaciones]) VALUES (7, N'RES-2026-9787', 6, 9, NULL, 9, '2026-12-12T14:16:40.252', '2026-12-12T00:00:00.000', '2026-12-13T00:00:00.000', 2, 2, 4, 1, N'Completada', 178500.00, 1.00, 0.00, 0.00, 0.00, 178500.00, 28255.00, 0.00, 0.00, 13.00, 23205.00, 229960.00, 30.00, 60511.50, 229960.00, 0.00, '2026-12-12T14:19:18.784', '2026-12-12T14:23:34.260', N'KEY-9-141918', 1, NULL, N'');
    INSERT INTO [dbo].[Reservaciones] ([Id], [Codigo], [ClienteId], [HabitacionId], [TemporadaId], [UsuarioRegistroId], [FechaRegistro], [FechaInicio], [FechaFin], [CantidadAdultos], [CantidadNinos], [CantidadHuespedes], [NochesHospedaje], [Estado], [TarifaBasePorNoche], [FactorTemporada], [RecargoFinDeSemana], [RecargoPersonasExtra], [DescuentoCliente], [SubtotalHospedaje], [TotalConsumosRestaurante], [TotalConsumosMinibarOtros], [AjustesAutorizados], [PorcentajeIVA], [MontoIVA], [CostoTotal], [PorcentajeAnticipo], [MontoAnticipoRequerido], [TotalPagado], [SaldoPendiente], [FechaHoraCheckInReal], [FechaHoraCheckOutReal], [CodigoLlaveMagnetica], [InspeccionHabitacionOk], [ObservacionesCheckOut], [Observaciones]) VALUES (8, N'RES-20261212-7564', 5, 2, NULL, 1, '2026-12-12T23:05:04.474', '2026-12-20T00:00:00.000', '2026-12-23T00:00:00.000', 2, 0, 2, 3, N'Completada', 33150.00, 1.00, 0.00, 0.00, 0.00, 99450.00, 0.00, 0.00, 0.00, 13.00, 12928.50, 112378.50, 30.00, 33713.55, 112378.50, 0.00, '2026-12-12T23:07:09.164', '2026-12-12T23:07:58.960', N'KEY-2-230709', 1, NULL, N'');
    INSERT INTO [dbo].[Reservaciones] ([Id], [Codigo], [ClienteId], [HabitacionId], [TemporadaId], [UsuarioRegistroId], [FechaRegistro], [FechaInicio], [FechaFin], [CantidadAdultos], [CantidadNinos], [CantidadHuespedes], [NochesHospedaje], [Estado], [TarifaBasePorNoche], [FactorTemporada], [RecargoFinDeSemana], [RecargoPersonasExtra], [DescuentoCliente], [SubtotalHospedaje], [TotalConsumosRestaurante], [TotalConsumosMinibarOtros], [AjustesAutorizados], [PorcentajeIVA], [MontoIVA], [CostoTotal], [PorcentajeAnticipo], [MontoAnticipoRequerido], [TotalPagado], [SaldoPendiente], [FechaHoraCheckInReal], [FechaHoraCheckOutReal], [CodigoLlaveMagnetica], [InspeccionHabitacionOk], [ObservacionesCheckOut], [Observaciones]) VALUES (9, N'RES-20261212-1880', 5, 11, NULL, 8, '2026-12-12T23:13:46.657', '2026-12-13T00:00:00.000', '2026-12-15T00:00:00.000', 2, 0, 2, 2, N'Completada', 33150.00, 1.00, 0.00, 0.00, 0.00, 66300.00, 19840.00, 0.00, 0.00, 13.00, 8619.00, 94759.00, 30.00, 22475.70, 94759.00, 0.00, '2026-12-13T10:54:15.951', '2026-12-13T10:54:32.832', N'KEY-11-105415', 1, NULL, N'');
    INSERT INTO [dbo].[Reservaciones] ([Id], [Codigo], [ClienteId], [HabitacionId], [TemporadaId], [UsuarioRegistroId], [FechaRegistro], [FechaInicio], [FechaFin], [CantidadAdultos], [CantidadNinos], [CantidadHuespedes], [NochesHospedaje], [Estado], [TarifaBasePorNoche], [FactorTemporada], [RecargoFinDeSemana], [RecargoPersonasExtra], [DescuentoCliente], [SubtotalHospedaje], [TotalConsumosRestaurante], [TotalConsumosMinibarOtros], [AjustesAutorizados], [PorcentajeIVA], [MontoIVA], [CostoTotal], [PorcentajeAnticipo], [MontoAnticipoRequerido], [TotalPagado], [SaldoPendiente], [FechaHoraCheckInReal], [FechaHoraCheckOutReal], [CodigoLlaveMagnetica], [InspeccionHabitacionOk], [ObservacionesCheckOut], [Observaciones]) VALUES (10, N'RES-20261213-1811', 6, 4, NULL, 9, '2026-12-13T11:00:22.258', '2026-12-14T00:00:00.000', '2026-12-16T00:00:00.000', 2, 0, 2, 2, N'Cancelada', 48450.00, 1.00, 0.00, 0.00, 0.00, 96900.00, 0.00, 0.00, 0.00, 13.00, 12597.00, 109497.00, 30.00, 32849.10, 32849.10, 0.00, NULL, NULL, NULL, 0, NULL, N'');
    INSERT INTO [dbo].[Reservaciones] ([Id], [Codigo], [ClienteId], [HabitacionId], [TemporadaId], [UsuarioRegistroId], [FechaRegistro], [FechaInicio], [FechaFin], [CantidadAdultos], [CantidadNinos], [CantidadHuespedes], [NochesHospedaje], [Estado], [TarifaBasePorNoche], [FactorTemporada], [RecargoFinDeSemana], [RecargoPersonasExtra], [DescuentoCliente], [SubtotalHospedaje], [TotalConsumosRestaurante], [TotalConsumosMinibarOtros], [AjustesAutorizados], [PorcentajeIVA], [MontoIVA], [CostoTotal], [PorcentajeAnticipo], [MontoAnticipoRequerido], [TotalPagado], [SaldoPendiente], [FechaHoraCheckInReal], [FechaHoraCheckOutReal], [CodigoLlaveMagnetica], [InspeccionHabitacionOk], [ObservacionesCheckOut], [Observaciones]) VALUES (11, N'RES-20261213-4121', 6, 6, NULL, 9, '2026-12-13T11:07:43.016', '2026-12-14T00:00:00.000', '2026-12-16T00:00:00.000', 2, 0, 2, 2, N'Confirmada', 73950.00, 1.00, 0.00, 0.00, 0.00, 147900.00, 0.00, 0.00, 0.00, 13.00, 19227.00, 167127.00, 30.00, 50138.10, 150138.10, 16988.90, NULL, NULL, NULL, 0, NULL, N'');
    SET IDENTITY_INSERT [dbo].[Reservaciones] OFF;
END
GO

-- Tabla [dbo].[ConsumosAdicionales] (1 registros)
IF NOT EXISTS (SELECT 1 FROM [dbo].[ConsumosAdicionales])
BEGIN
    SET IDENTITY_INSERT [dbo].[ConsumosAdicionales] ON;
    INSERT INTO [dbo].[ConsumosAdicionales] ([Id], [ReservacionId], [UsuarioRegistroId], [Concepto], [Descripcion], [Cantidad], [PrecioUnitario], [Subtotal], [FechaRegistro], [Activo]) VALUES (1, 1, 2, N'Minibar', N'2 Aguas minerales Perrier y 1 snack de almendras del frigobar', 1, 6120.00, 6120.00, '2026-11-15T21:17:57.870', 1);
    SET IDENTITY_INSERT [dbo].[ConsumosAdicionales] OFF;
END
GO

-- Tabla [dbo].[Facturas] (4 registros)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Facturas])
BEGIN
    SET IDENTITY_INSERT [dbo].[Facturas] ON;
    INSERT INTO [dbo].[Facturas] ([Id], [NumeroFactura], [ReservacionId], [ClienteId], [UsuarioEmisorId], [FechaEmision], [SubtotalHospedaje], [SubtotalRestaurante], [SubtotalConsumosAdicionales], [DescuentoTotal], [PorcentajeIVA], [MontoIVA], [TotalFactura], [EstadoFactura]) VALUES (1, N'FAC-20261211130356', 1, 1, 1, '2026-12-11T13:03:56.599', 119340.00, 23970.00, 6120.00, 13260.00, 13.00, 15514.20, 151684.20, N'Pagada');
    INSERT INTO [dbo].[Facturas] ([Id], [NumeroFactura], [ReservacionId], [ClienteId], [UsuarioEmisorId], [FechaEmision], [SubtotalHospedaje], [SubtotalRestaurante], [SubtotalConsumosAdicionales], [DescuentoTotal], [PorcentajeIVA], [MontoIVA], [TotalFactura], [EstadoFactura]) VALUES (2, N'FAC-20261212142402', 7, 6, 1, '2026-12-12T14:24:02.729', 178500.00, 28255.00, 0.00, 0.00, 13.00, 23205.00, 229960.00, N'Pagada');
    INSERT INTO [dbo].[Facturas] ([Id], [NumeroFactura], [ReservacionId], [ClienteId], [UsuarioEmisorId], [FechaEmision], [SubtotalHospedaje], [SubtotalRestaurante], [SubtotalConsumosAdicionales], [DescuentoTotal], [PorcentajeIVA], [MontoIVA], [TotalFactura], [EstadoFactura]) VALUES (3, N'FAC-20261212230816-272', 8, 5, 1, '2026-12-12T23:08:16.543', 99450.00, 0.00, 0.00, 0.00, 13.00, 12928.50, 112378.50, N'Pagada');
    INSERT INTO [dbo].[Facturas] ([Id], [NumeroFactura], [ReservacionId], [ClienteId], [UsuarioEmisorId], [FechaEmision], [SubtotalHospedaje], [SubtotalRestaurante], [SubtotalConsumosAdicionales], [DescuentoTotal], [PorcentajeIVA], [MontoIVA], [TotalFactura], [EstadoFactura]) VALUES (4, N'FAC-20261213105436-420', 9, 5, 2, '2026-12-13T10:54:36.251', 66300.00, 19840.00, 0.00, 0.00, 13.00, 8619.00, 94759.00, N'Pagada');
    SET IDENTITY_INSERT [dbo].[Facturas] OFF;
END
GO

-- Tabla [dbo].[DetalleFacturas] (16 registros)
IF NOT EXISTS (SELECT 1 FROM [dbo].[DetalleFacturas])
BEGIN
    SET IDENTITY_INSERT [dbo].[DetalleFacturas] ON;
    INSERT INTO [dbo].[DetalleFacturas] ([Id], [FacturaId], [CategoriaServicio], [Descripcion], [Cantidad], [PrecioUnitario], [Subtotal]) VALUES (1, 1, N'Hospedaje', N'Hab. #102 (Simple) (13/11 al 17/11)', 4, 33150.00, 132600.00);
    INSERT INTO [dbo].[DetalleFacturas] ([Id], [FacturaId], [CategoriaServicio], [Descripcion], [Cantidad], [PrecioUnitario], [Subtotal]) VALUES (2, 1, N'Descuento', N'Descuento cliente frecuente aplicado', 1, -13260.00, -13260.00);
    INSERT INTO [dbo].[DetalleFacturas] ([Id], [FacturaId], [CategoriaServicio], [Descripcion], [Cantidad], [PrecioUnitario], [Subtotal]) VALUES (3, 1, N'Restaurante', N'Lomito Prime en Salsa de Hongos (PED-2026-0001)', 1, 17340.00, 17340.00);
    INSERT INTO [dbo].[DetalleFacturas] ([Id], [FacturaId], [CategoriaServicio], [Descripcion], [Cantidad], [PrecioUnitario], [Subtotal]) VALUES (4, 1, N'Restaurante', N'Puré Rústico de Papas al Ajo (PED-2026-0001)', 1, 2040.00, 2040.00);
    INSERT INTO [dbo].[DetalleFacturas] ([Id], [FacturaId], [CategoriaServicio], [Descripcion], [Cantidad], [PrecioUnitario], [Subtotal]) VALUES (5, 1, N'Restaurante', N'Limonada Frappé con Hierbabuena (PED-2026-0001)', 1, 2295.00, 2295.00);
    INSERT INTO [dbo].[DetalleFacturas] ([Id], [FacturaId], [CategoriaServicio], [Descripcion], [Cantidad], [PrecioUnitario], [Subtotal]) VALUES (6, 1, N'Room Service', N'Servicio a la habitación (PED-2026-0001)', 1, 2295.00, 2295.00);
    INSERT INTO [dbo].[DetalleFacturas] ([Id], [FacturaId], [CategoriaServicio], [Descripcion], [Cantidad], [PrecioUnitario], [Subtotal]) VALUES (7, 1, N'Consumos Extra', N'Minibar y otros servicios adicionales', 1, 6120.00, 6120.00);
    INSERT INTO [dbo].[DetalleFacturas] ([Id], [FacturaId], [CategoriaServicio], [Descripcion], [Cantidad], [PrecioUnitario], [Subtotal]) VALUES (8, 2, N'Hospedaje', N'Hab. #401 (Suite Presidencial) (12/12 al 13/12)', 1, 178500.00, 178500.00);
    INSERT INTO [dbo].[DetalleFacturas] ([Id], [FacturaId], [CategoriaServicio], [Descripcion], [Cantidad], [PrecioUnitario], [Subtotal]) VALUES (9, 2, N'Restaurante', N'Carpaccio de Lomito al Parmesano (PED-20261212142034)', 2, 8160.00, 16320.00);
    INSERT INTO [dbo].[DetalleFacturas] ([Id], [FacturaId], [CategoriaServicio], [Descripcion], [Cantidad], [PrecioUnitario], [Subtotal]) VALUES (10, 2, N'Restaurante', N'Limonada Frappé con Hierbabuena (PED-20261212142034)', 2, 2295.00, 4590.00);
    INSERT INTO [dbo].[DetalleFacturas] ([Id], [FacturaId], [CategoriaServicio], [Descripcion], [Cantidad], [PrecioUnitario], [Subtotal]) VALUES (11, 2, N'Restaurante', N'Cheesecake de Frutos Rojos (PED-20261212142034)', 1, 4845.00, 4845.00);
    INSERT INTO [dbo].[DetalleFacturas] ([Id], [FacturaId], [CategoriaServicio], [Descripcion], [Cantidad], [PrecioUnitario], [Subtotal]) VALUES (12, 2, N'Room Service', N'Servicio a la habitación (PED-20261212142034)', 1, 2500.00, 2500.00);
    INSERT INTO [dbo].[DetalleFacturas] ([Id], [FacturaId], [CategoriaServicio], [Descripcion], [Cantidad], [PrecioUnitario], [Subtotal]) VALUES (13, 3, N'Hospedaje', N'Hab. #102 (Simple) (20/12 al 23/12)', 3, 33150.00, 99450.00);
    INSERT INTO [dbo].[DetalleFacturas] ([Id], [FacturaId], [CategoriaServicio], [Descripcion], [Cantidad], [PrecioUnitario], [Subtotal]) VALUES (14, 4, N'Hospedaje', N'Hab. #104 (Simple) (13/12 al 15/12)', 2, 33150.00, 66300.00);
    INSERT INTO [dbo].[DetalleFacturas] ([Id], [FacturaId], [CategoriaServicio], [Descripcion], [Cantidad], [PrecioUnitario], [Subtotal]) VALUES (15, 4, N'Restaurante', N'Lomito Prime en Salsa de Hongos (PED-20261212231546-503)', 1, 17340.00, 17340.00);
    INSERT INTO [dbo].[DetalleFacturas] ([Id], [FacturaId], [CategoriaServicio], [Descripcion], [Cantidad], [PrecioUnitario], [Subtotal]) VALUES (16, 4, N'Room Service', N'Servicio a la habitación (PED-20261212231546-503)', 1, 2500.00, 2500.00);
    SET IDENTITY_INSERT [dbo].[DetalleFacturas] OFF;
END
GO

-- Tabla [dbo].[Pagos] (15 registros)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Pagos])
BEGIN
    SET IDENTITY_INSERT [dbo].[Pagos] ON;
    INSERT INTO [dbo].[Pagos] ([Id], [ReservacionId], [UsuarioRegistroId], [Monto], [MetodoPago], [FechaPago], [ReferenciaTransaccion], [TipoComprobante], [NumeroComprobante], [EstadoPago], [Observaciones]) VALUES (1, 1, 4, 51000.00, N'Tarjeta de Crédito', '2026-11-15T21:17:57.905', N'AUTH-998123', N'Comprobante Anticipo', N'REC-2026-0001', N'Confirmado', N'Anticipo pagado por el cliente al reservar');
    INSERT INTO [dbo].[Pagos] ([Id], [ReservacionId], [UsuarioRegistroId], [Monto], [MetodoPago], [FechaPago], [ReferenciaTransaccion], [TipoComprobante], [NumeroComprobante], [EstadoPago], [Observaciones]) VALUES (2, 2, 5, 43350.00, N'Transferencia Bancaria', '2026-11-15T21:17:57.905', N'TF-77451200', N'Comprobante Anticipo', N'REC-2026-0002', N'Confirmado', N'Seña del 30% confirmada');
    INSERT INTO [dbo].[Pagos] ([Id], [ReservacionId], [UsuarioRegistroId], [Monto], [MetodoPago], [FechaPago], [ReferenciaTransaccion], [TipoComprobante], [NumeroComprobante], [EstadoPago], [Observaciones]) VALUES (3, 3, 1, 56508.00, N'Tarjeta de Crédito/Débito', '2026-12-09T21:42:17.138', N'Aut. 784512 - Tarjeta terminación 4821', N'Recibo', N'PAG-20261209214217', N'Confirmado', NULL);
    INSERT INTO [dbo].[Pagos] ([Id], [ReservacionId], [UsuarioRegistroId], [Monto], [MetodoPago], [FechaPago], [ReferenciaTransaccion], [TipoComprobante], [NumeroComprobante], [EstadoPago], [Observaciones]) VALUES (4, 1, 1, 122338.80, N'Efectivo', '2026-12-11T13:03:25.393', N'', N'Recibo', N'PAG-20261211130325', N'Confirmado', NULL);
    INSERT INTO [dbo].[Pagos] ([Id], [ReservacionId], [UsuarioRegistroId], [Monto], [MetodoPago], [FechaPago], [ReferenciaTransaccion], [TipoComprobante], [NumeroComprobante], [EstadoPago], [Observaciones]) VALUES (5, 4, 1, 31120.20, N'Tarjeta de Crédito/Débito', '2026-12-12T13:17:34.924', N'', N'Recibo', N'PAG-20261212131734', N'Confirmado', NULL);
    INSERT INTO [dbo].[Pagos] ([Id], [ReservacionId], [UsuarioRegistroId], [Monto], [MetodoPago], [FechaPago], [ReferenciaTransaccion], [TipoComprobante], [NumeroComprobante], [EstadoPago], [Observaciones]) VALUES (6, 7, 9, 60511.50, N'Transferencia Bancaria', '2026-12-12T14:17:52.279', N'123456789', N'Recibo', N'PAG-20261212141752', N'Confirmado', N'Abono / anticipo realizado por el cliente.');
    INSERT INTO [dbo].[Pagos] ([Id], [ReservacionId], [UsuarioRegistroId], [Monto], [MetodoPago], [FechaPago], [ReferenciaTransaccion], [TipoComprobante], [NumeroComprobante], [EstadoPago], [Observaciones]) VALUES (7, 7, 9, 160000.00, N'Transferencia Bancaria', '2026-12-12T14:22:27.073', N'987654321', N'Recibo', N'PAG-20261212142227', N'Confirmado', N'Abono / anticipo realizado por el cliente.');
    INSERT INTO [dbo].[Pagos] ([Id], [ReservacionId], [UsuarioRegistroId], [Monto], [MetodoPago], [FechaPago], [ReferenciaTransaccion], [TipoComprobante], [NumeroComprobante], [EstadoPago], [Observaciones]) VALUES (8, 7, 1, 9448.50, N'Efectivo', '2026-12-12T14:23:07.964', N'', N'Recibo', N'PAG-20261212142307', N'Confirmado', NULL);
    INSERT INTO [dbo].[Pagos] ([Id], [ReservacionId], [UsuarioRegistroId], [Monto], [MetodoPago], [FechaPago], [ReferenciaTransaccion], [TipoComprobante], [NumeroComprobante], [EstadoPago], [Observaciones]) VALUES (9, 8, 1, 33713.55, N'Efectivo', '2026-12-12T23:06:31.496', N'', N'Recibo', N'PAG-20261212230631-266', N'Confirmado', NULL);
    INSERT INTO [dbo].[Pagos] ([Id], [ReservacionId], [UsuarioRegistroId], [Monto], [MetodoPago], [FechaPago], [ReferenciaTransaccion], [TipoComprobante], [NumeroComprobante], [EstadoPago], [Observaciones]) VALUES (10, 8, 1, 78664.95, N'Efectivo', '2026-12-12T23:07:55.530', N'', N'Recibo', N'PAG-20261212230755-249', N'Confirmado', NULL);
    INSERT INTO [dbo].[Pagos] ([Id], [ReservacionId], [UsuarioRegistroId], [Monto], [MetodoPago], [FechaPago], [ReferenciaTransaccion], [TipoComprobante], [NumeroComprobante], [EstadoPago], [Observaciones]) VALUES (11, 9, 8, 22475.70, N'Transferencia Bancaria', '2026-12-12T23:14:30.055', N'12346789', N'Recibo', N'PAG-20261212231430-159', N'Confirmado', N'Abono / anticipo realizado por el cliente.');
    INSERT INTO [dbo].[Pagos] ([Id], [ReservacionId], [UsuarioRegistroId], [Monto], [MetodoPago], [FechaPago], [ReferenciaTransaccion], [TipoComprobante], [NumeroComprobante], [EstadoPago], [Observaciones]) VALUES (14, 9, 8, 72283.30, N'Transferencia Bancaria', '2026-12-13T10:53:44.984', N'123456', N'Recibo', N'PAG-20261213105344-810', N'Confirmado', N'Pago total realizado por el cliente.');
    INSERT INTO [dbo].[Pagos] ([Id], [ReservacionId], [UsuarioRegistroId], [Monto], [MetodoPago], [FechaPago], [ReferenciaTransaccion], [TipoComprobante], [NumeroComprobante], [EstadoPago], [Observaciones]) VALUES (16, 10, 9, 32849.10, N'Transferencia Bancaria', '2026-12-13T11:01:25.739', N'123456789', N'Recibo', N'PAG-20261213110125-497', N'Confirmado', N'Abono / anticipo realizado por el cliente.');
    INSERT INTO [dbo].[Pagos] ([Id], [ReservacionId], [UsuarioRegistroId], [Monto], [MetodoPago], [FechaPago], [ReferenciaTransaccion], [TipoComprobante], [NumeroComprobante], [EstadoPago], [Observaciones]) VALUES (17, 11, 9, 50138.10, N'Transferencia Bancaria', '2026-12-13T11:07:54.050', N'123456789', N'Recibo', N'PAG-20261213110754-546', N'Confirmado', N'Abono / anticipo realizado por el cliente.');
    INSERT INTO [dbo].[Pagos] ([Id], [ReservacionId], [UsuarioRegistroId], [Monto], [MetodoPago], [FechaPago], [ReferenciaTransaccion], [TipoComprobante], [NumeroComprobante], [EstadoPago], [Observaciones]) VALUES (18, 11, 9, 100000.00, N'SINPE Móvil', '2026-12-13T11:14:25.889', N'123456789', N'Recibo', N'PAG-20261213111425-153', N'Confirmado', N'Abono / anticipo realizado por el cliente.');
    SET IDENTITY_INSERT [dbo].[Pagos] OFF;
END
GO

-- Tabla [dbo].[PedidosRestaurante] (5 registros)
IF NOT EXISTS (SELECT 1 FROM [dbo].[PedidosRestaurante])
BEGIN
    SET IDENTITY_INSERT [dbo].[PedidosRestaurante] ON;
    INSERT INTO [dbo].[PedidosRestaurante] ([Id], [CodigoPedido], [ReservacionId], [UsuarioSolicitanteId], [FechaPedido], [FechaHoraDeseada], [ModalidadPedido], [EsRoomService], [NumeroMesa], [CantidadComensales], [EstadoPedido], [InstruccionesEspeciales], [Subtotal], [RecargoRoomService], [Total], [CargadoAFolio]) VALUES (1, N'PED-2026-0001', 1, 4, '2026-11-15T21:17:57.878', '2026-11-15T18:17:57.878', N'Room Service', 1, NULL, 1, N'Entregado', N'Término de la carne 3/4, traer cubiertos extra a la habitación 102.', 21675.00, 2295.00, 23970.00, 1);
    INSERT INTO [dbo].[PedidosRestaurante] ([Id], [CodigoPedido], [ReservacionId], [UsuarioSolicitanteId], [FechaPedido], [FechaHoraDeseada], [ModalidadPedido], [EsRoomService], [NumeroMesa], [CantidadComensales], [EstadoPedido], [InstruccionesEspeciales], [Subtotal], [RecargoRoomService], [Total], [CargadoAFolio]) VALUES (2, N'PED-20261209214307', 3, 8, '2026-12-09T21:43:07.841', '2026-12-09T22:13:07.841', N'Room Service', 1, NULL, 1, N'Entregado', N'Lomo bien cocido', 15555.00, 2550.00, 18105.00, 1);
    INSERT INTO [dbo].[PedidosRestaurante] ([Id], [CodigoPedido], [ReservacionId], [UsuarioSolicitanteId], [FechaPedido], [FechaHoraDeseada], [ModalidadPedido], [EsRoomService], [NumeroMesa], [CantidadComensales], [EstadoPedido], [InstruccionesEspeciales], [Subtotal], [RecargoRoomService], [Total], [CargadoAFolio]) VALUES (3, N'PED-20261212142034', 7, 9, '2026-12-12T14:20:34.504', '2026-12-12T14:49:44.494', N'Room Service', 1, NULL, 1, N'Entregado', N'', 25755.00, 2500.00, 28255.00, 1);
    INSERT INTO [dbo].[PedidosRestaurante] ([Id], [CodigoPedido], [ReservacionId], [UsuarioSolicitanteId], [FechaPedido], [FechaHoraDeseada], [ModalidadPedido], [EsRoomService], [NumeroMesa], [CantidadComensales], [EstadoPedido], [InstruccionesEspeciales], [Subtotal], [RecargoRoomService], [Total], [CargadoAFolio]) VALUES (4, N'PED-20261212221922-546', 3, 8, '2026-12-12T22:19:22.152', '2026-12-12T22:48:45.761', N'Room Service', 1, NULL, 1, N'Cancelado', N'', 7395.00, 2500.00, 9895.00, 0);
    INSERT INTO [dbo].[PedidosRestaurante] ([Id], [CodigoPedido], [ReservacionId], [UsuarioSolicitanteId], [FechaPedido], [FechaHoraDeseada], [ModalidadPedido], [EsRoomService], [NumeroMesa], [CantidadComensales], [EstadoPedido], [InstruccionesEspeciales], [Subtotal], [RecargoRoomService], [Total], [CargadoAFolio]) VALUES (5, N'PED-20261212231546-503', 9, 8, '2026-12-12T23:15:46.426', '2026-12-12T23:44:49.331', N'Room Service', 1, NULL, 1, N'Entregado', N'', 17340.00, 2500.00, 19840.00, 1);
    SET IDENTITY_INSERT [dbo].[PedidosRestaurante] OFF;
END
GO

-- Tabla [dbo].[DetallePedidos] (10 registros)
IF NOT EXISTS (SELECT 1 FROM [dbo].[DetallePedidos])
BEGIN
    SET IDENTITY_INSERT [dbo].[DetallePedidos] ON;
    INSERT INTO [dbo].[DetallePedidos] ([Id], [PedidoId], [PlatilloId], [Cantidad], [PrecioUnitario], [Subtotal], [ComentariosPlatillo]) VALUES (1, 1, 4, 1, 17340.00, 17340.00, N'Término tres cuartos');
    INSERT INTO [dbo].[DetallePedidos] ([Id], [PedidoId], [PlatilloId], [Cantidad], [PrecioUnitario], [Subtotal], [ComentariosPlatillo]) VALUES (2, 1, 5, 1, 2040.00, 2040.00, N'Porción de acompañamiento');
    INSERT INTO [dbo].[DetallePedidos] ([Id], [PedidoId], [PlatilloId], [Cantidad], [PrecioUnitario], [Subtotal], [ComentariosPlatillo]) VALUES (3, 1, 9, 1, 2295.00, 2295.00, N'Sin hielo');
    INSERT INTO [dbo].[DetallePedidos] ([Id], [PedidoId], [PlatilloId], [Cantidad], [PrecioUnitario], [Subtotal], [ComentariosPlatillo]) VALUES (4, 2, 1, 1, 7395.00, 7395.00, NULL);
    INSERT INTO [dbo].[DetallePedidos] ([Id], [PedidoId], [PlatilloId], [Cantidad], [PrecioUnitario], [Subtotal], [ComentariosPlatillo]) VALUES (5, 2, 2, 1, 8160.00, 8160.00, NULL);
    INSERT INTO [dbo].[DetallePedidos] ([Id], [PedidoId], [PlatilloId], [Cantidad], [PrecioUnitario], [Subtotal], [ComentariosPlatillo]) VALUES (6, 3, 2, 2, 8160.00, 16320.00, N'Bien Cocido');
    INSERT INTO [dbo].[DetallePedidos] ([Id], [PedidoId], [PlatilloId], [Cantidad], [PrecioUnitario], [Subtotal], [ComentariosPlatillo]) VALUES (7, 3, 9, 2, 2295.00, 4590.00, N'Mucha Espuma');
    INSERT INTO [dbo].[DetallePedidos] ([Id], [PedidoId], [PlatilloId], [Cantidad], [PrecioUnitario], [Subtotal], [ComentariosPlatillo]) VALUES (8, 3, 8, 1, 4845.00, 4845.00, NULL);
    INSERT INTO [dbo].[DetallePedidos] ([Id], [PedidoId], [PlatilloId], [Cantidad], [PrecioUnitario], [Subtotal], [ComentariosPlatillo]) VALUES (9, 4, 1, 1, 7395.00, 7395.00, NULL);
    INSERT INTO [dbo].[DetallePedidos] ([Id], [PedidoId], [PlatilloId], [Cantidad], [PrecioUnitario], [Subtotal], [ComentariosPlatillo]) VALUES (10, 5, 4, 1, 17340.00, 17340.00, N'Bien cocido');
    SET IDENTITY_INSERT [dbo].[DetallePedidos] OFF;
END
GO

