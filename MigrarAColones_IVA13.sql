-- ============================================================================
-- Script: Migración de montos existentes de Dólares (USD) a Colones (CRC)
--         y actualización de IVA por defecto del 16% al 13%
-- Base de datos: SistemaHoteleroDB
-- NOTA: Ejecutar UNA SOLA VEZ en SSMS. Ajusta @TipoCambio si deseas otra tasa.
-- ============================================================================
USE SistemaHoteleroDB;
GO

SET XACT_ABORT ON;
BEGIN TRAN;

DECLARE @TipoCambio DECIMAL(18, 2) = 510.00; -- Tipo de cambio USD -> CRC (ajusta si deseas)
DECLARE @NuevoIVA   DECIMAL(5, 2)  = 13.00;

-- 1. Actualizar restricciones DEFAULT de PorcentajeIVA (de 16.00 a 13.00)
IF EXISTS (SELECT 1 FROM sys.default_constraints WHERE name = 'DF_Reservaciones_PorcIVA')
    ALTER TABLE dbo.Reservaciones DROP CONSTRAINT DF_Reservaciones_PorcIVA;
ALTER TABLE dbo.Reservaciones
    ADD CONSTRAINT DF_Reservaciones_PorcIVA DEFAULT (13.00) FOR PorcentajeIVA;

IF EXISTS (SELECT 1 FROM sys.default_constraints WHERE name = 'DF_Facturas_PorcIVA')
    ALTER TABLE dbo.Facturas DROP CONSTRAINT DF_Facturas_PorcIVA;
ALTER TABLE dbo.Facturas
    ADD CONSTRAINT DF_Facturas_PorcIVA DEFAULT (13.00) FOR PorcentajeIVA;

-- 2. Catálogo: Tipos de Habitación
UPDATE dbo.TiposHabitacion
SET PrecioBasePorNoche  = ROUND(PrecioBasePorNoche  * @TipoCambio, 2),
    RecargoPersonaExtra = ROUND(RecargoPersonaExtra * @TipoCambio, 2);

-- 3. Catálogo: Platillos
UPDATE dbo.Platillos
SET Precio = ROUND(Precio * @TipoCambio, 2);

-- 4. Pedidos de Restaurante y su Detalle
UPDATE dbo.DetallePedidos
SET PrecioUnitario = ROUND(PrecioUnitario * @TipoCambio, 2),
    Subtotal       = ROUND(Subtotal       * @TipoCambio, 2);

UPDATE dbo.PedidosRestaurante
SET Subtotal           = ROUND(Subtotal           * @TipoCambio, 2),
    RecargoRoomService = ROUND(RecargoRoomService * @TipoCambio, 2),
    Total              = ROUND(Total              * @TipoCambio, 2);

-- 5. Consumos Adicionales
UPDATE dbo.ConsumosAdicionales
SET PrecioUnitario = ROUND(PrecioUnitario * @TipoCambio, 2),
    Subtotal       = ROUND(Subtotal       * @TipoCambio, 2);

-- 6. Pagos
UPDATE dbo.Pagos
SET Monto = ROUND(Monto * @TipoCambio, 2);

-- 7. Reservaciones (convierte a colones y recalcula IVA al 13%, total, anticipo y saldo)
UPDATE dbo.Reservaciones
SET TarifaBasePorNoche        = ROUND(TarifaBasePorNoche        * @TipoCambio, 2),
    RecargoFinDeSemana        = ROUND(RecargoFinDeSemana        * @TipoCambio, 2),
    RecargoPersonasExtra      = ROUND(RecargoPersonasExtra      * @TipoCambio, 2),
    DescuentoCliente          = ROUND(DescuentoCliente          * @TipoCambio, 2),
    SubtotalHospedaje         = ROUND(SubtotalHospedaje         * @TipoCambio, 2),
    TotalConsumosRestaurante  = ROUND(TotalConsumosRestaurante  * @TipoCambio, 2),
    TotalConsumosMinibarOtros = ROUND(TotalConsumosMinibarOtros * @TipoCambio, 2),
    AjustesAutorizados        = ROUND(AjustesAutorizados        * @TipoCambio, 2),
    TotalPagado               = ROUND(TotalPagado               * @TipoCambio, 2),
    PorcentajeIVA             = @NuevoIVA;

UPDATE dbo.Reservaciones
SET MontoIVA = ROUND(SubtotalHospedaje * (PorcentajeIVA / 100.0), 2);

UPDATE dbo.Reservaciones
SET CostoTotal = SubtotalHospedaje + MontoIVA + TotalConsumosRestaurante + TotalConsumosMinibarOtros + AjustesAutorizados;

UPDATE dbo.Reservaciones
SET MontoAnticipoRequerido = ROUND(CostoTotal * (PorcentajeAnticipo / 100.0), 2),
    SaldoPendiente         = CASE WHEN CostoTotal > TotalPagado THEN CostoTotal - TotalPagado ELSE 0 END;

-- 8. Facturas y Detalle de Facturas
UPDATE dbo.DetalleFacturas
SET PrecioUnitario = ROUND(PrecioUnitario * @TipoCambio, 2),
    Subtotal       = ROUND(Subtotal       * @TipoCambio, 2);

UPDATE dbo.Facturas
SET SubtotalHospedaje           = ROUND(SubtotalHospedaje           * @TipoCambio, 2),
    SubtotalRestaurante         = ROUND(SubtotalRestaurante         * @TipoCambio, 2),
    SubtotalConsumosAdicionales = ROUND(SubtotalConsumosAdicionales * @TipoCambio, 2),
    DescuentoTotal              = ROUND(DescuentoTotal              * @TipoCambio, 2),
    PorcentajeIVA               = @NuevoIVA;

UPDATE dbo.Facturas
SET MontoIVA     = ROUND(SubtotalHospedaje * (PorcentajeIVA / 100.0), 2),
    TotalFactura = SubtotalHospedaje + ROUND(SubtotalHospedaje * (PorcentajeIVA / 100.0), 2)
                   + SubtotalRestaurante + SubtotalConsumosAdicionales - DescuentoTotal;

-- 9. Acumulado en Clientes
UPDATE dbo.Clientes
SET TotalFacturadoAcumulado = ROUND(TotalFacturadoAcumulado * @TipoCambio, 2);

COMMIT TRAN;
GO

-- Verificación rápida
SELECT Id, Nombre, PrecioBasePorNoche, RecargoPersonaExtra FROM dbo.TiposHabitacion;
SELECT Id, Nombre, Precio FROM dbo.Platillos;
SELECT TOP 10 Id, Codigo, SubtotalHospedaje, PorcentajeIVA, MontoIVA, CostoTotal, TotalPagado, SaldoPendiente FROM dbo.Reservaciones ORDER BY Id DESC;
GO
