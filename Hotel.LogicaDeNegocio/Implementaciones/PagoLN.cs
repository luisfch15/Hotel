using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hotel.Dominio.DTO;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.InterfazAD;
using Hotel.Dominio.InterfazLN;
using Hotel.Utilitario;

namespace Hotel.LogicaDeNegocio.Implementaciones
{
    /// <summary>
    /// Gestiona el registro de pagos sobre reservaciones, la actualización de saldos y el reporte de ingresos por período.
    /// </summary>
    public class PagoLN : BaseLN<PagoLN>, IPagoLN
    {
        public PagoLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<PagoLN> logger) : base(unidadDeTrabajo, mapper, logger)
        {
        }

        public async Task<Result<ETPago>> BuscarAsync(ETPago obDatos)
        {
            Result<ETPago> resultado = new Result<ETPago>();
            try
            {
                var resp = await _unidadDeTrabajo.TPago.ObtenerEntidadAsync(p => p.Id == obDatos.Id);
                if (!resp.Success) return Result<ETPago>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETPago>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al buscar pago: {Mensaje}", ex.Message);
                resultado.Error = "Error al buscar pago : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Impide la eliminación física de pagos que ya se encuentran en estado Confirmado.
        /// </summary>
        public async Task<Result<bool>> EliminarAsync(ETPago obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<bool>.Fail("Debe indicar un identificador de pago válido.");

                var pagoExistente = await _unidadDeTrabajo.TPago.ObtenerEntidadAsync(p => p.Id == obDatos.Id);
                if (pagoExistente.Data == null)
                    return Result<bool>.Fail("El pago no existe.");

                if (string.Equals(pagoExistente.Data.EstadoPago, "Confirmado", StringComparison.OrdinalIgnoreCase))
                    return Result<bool>.Fail("Por regla de negocio no se permite eliminar físicamente transacciones de pago confirmadas.");

                var resp = await _unidadDeTrabajo.TPago.EliminarAsync(pagoExistente.Data);
                if (!resp.Success) return Result<bool>.Fail(resp.Error);
                resultado.Data = resp.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar pago: {Mensaje}", ex.Message);
                resultado.Error = "Error al eliminar pago : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Registra un pago en transacción validando el saldo pendiente, actualiza el balance, confirma la reservación si cubre el anticipo y marca la factura como pagada al liquidarse.
        /// </summary>
        public async Task<Result<ETPago>> InsertarAsync(ETPago obDatos)
        {
            Result<ETPago> resultado = new Result<ETPago>();
            if (obDatos.Monto <= 0)
                return Result<ETPago>.Fail("El monto del pago debe ser mayor que cero.");

            if (string.IsNullOrWhiteSpace(obDatos.MetodoPago))
                return Result<ETPago>.Fail("Debe indicar el método de pago.");

            obDatos.MetodoPago = obDatos.MetodoPago.Trim();
            if (obDatos.MetodoPago.Length > 40)
                return Result<ETPago>.Fail("El método de pago no puede exceder 40 caracteres.");

            if (!string.IsNullOrEmpty(obDatos.ReferenciaTransaccion) && obDatos.ReferenciaTransaccion.Length > 100)
                return Result<ETPago>.Fail("La referencia de transacción no puede exceder 100 caracteres.");

            if (!string.IsNullOrEmpty(obDatos.Observaciones) && obDatos.Observaciones.Length > 250)
                return Result<ETPago>.Fail("Las observaciones no pueden exceder 250 caracteres.");

            if (!string.IsNullOrEmpty(obDatos.TipoComprobante) && obDatos.TipoComprobante.Length > 30)
                return Result<ETPago>.Fail("El tipo de comprobante no puede exceder 30 caracteres.");

            if (!string.IsNullOrEmpty(obDatos.NumeroComprobante) && obDatos.NumeroComprobante.Length > 40)
                return Result<ETPago>.Fail("El número de comprobante no puede exceder 40 caracteres.");

            _unidadDeTrabajo.EmpezarTransaccion();
            try
            {
                var reservaResp = await _unidadDeTrabajo.TReservacione.ObtenerEntidadAsync(r => r.Id == obDatos.ReservacionId);
                if (reservaResp.Data == null)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETPago>.Fail("La reservación asociada al pago no existe.");
                }

                var reserva = reservaResp.Data;
                if (string.Equals(reserva.Estado, "Cancelada", StringComparison.OrdinalIgnoreCase))
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETPago>.Fail("No se pueden registrar pagos sobre una reservación cancelada.");
                }

                if (reserva.SaldoPendiente <= 0m)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETPago>.Fail("Esta reservación ya se encuentra completamente pagada (saldo pendiente ₡0.00).");
                }

                if (obDatos.Monto > reserva.SaldoPendiente)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETPago>.Fail($"El monto ({obDatos.Monto:C2}) excede el saldo pendiente de la reservación ({reserva.SaldoPendiente:C2}).");
                }

                if (obDatos.FechaPago == default)
                    obDatos.FechaPago = DateTime.Now;

                if (string.IsNullOrWhiteSpace(obDatos.EstadoPago))
                    obDatos.EstadoPago = "Confirmado";

                var estadosValidos = new[] { "Confirmado", "Anulado" };
                if (!estadosValidos.Contains(obDatos.EstadoPago))
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETPago>.Fail($"El estado de pago '{obDatos.EstadoPago}' no es válido.");
                }

                if (string.IsNullOrWhiteSpace(obDatos.TipoComprobante))
                    obDatos.TipoComprobante = "Recibo";

                if (string.IsNullOrWhiteSpace(obDatos.NumeroComprobante))
                {
                    string numGen;
                    do
                    {
                        numGen = $"PAG-{DateTime.Now:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}";
                    } while (await _unidadDeTrabajo.TPago.Consultar().AnyAsync(p => p.NumeroComprobante == numGen));
                    obDatos.NumeroComprobante = numGen;
                }
                else
                {
                    obDatos.NumeroComprobante = obDatos.NumeroComprobante.Trim();
                    bool dupComp = await _unidadDeTrabajo.TPago.Consultar().AnyAsync(p => p.NumeroComprobante == obDatos.NumeroComprobante);
                    if (dupComp)
                    {
                        _unidadDeTrabajo.RollBack();
                        return Result<ETPago>.Fail($"Ya existe un pago con el comprobante '{obDatos.NumeroComprobante}'.");
                    }
                }

                var entidad = _mapper.Map<Pago>(obDatos);
                var resp = await _unidadDeTrabajo.TPago.InsertarAsync(entidad);
                if (!resp.Success)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETPago>.Fail(resp.Error);
                }

                // Actualizar balance y estado solo cuando el pago está confirmado
                if (string.Equals(entidad.EstadoPago, "Confirmado", StringComparison.OrdinalIgnoreCase))
                {
                    reserva.TotalPagado += entidad.Monto;
                    reserva.SaldoPendiente = Math.Max(0m, reserva.CostoTotal - reserva.TotalPagado);

                    if ((reserva.Estado == "Pendiente Pago" || reserva.Estado == "PendientePago") &&
                        reserva.TotalPagado >= reserva.MontoAnticipoRequerido)
                    {
                        reserva.Estado = "Confirmada";
                    }

                    var modReserva = await _unidadDeTrabajo.TReservacione.ModificarAsync(reserva);
                    if (!modReserva.Success)
                    {
                        _unidadDeTrabajo.RollBack();
                        return Result<ETPago>.Fail(modReserva.Error);
                    }

                    // Si el saldo quedó liquidado y ya existía una factura en estado 'Emitida', pasarla a 'Pagada'
                    if (reserva.SaldoPendiente == 0m)
                    {
                        var facResp = await _unidadDeTrabajo.TFactura.ObtenerEntidadAsync(f => f.ReservacionId == reserva.Id);
                        if (facResp.Data != null && string.Equals(facResp.Data.EstadoFactura, "Emitida", StringComparison.OrdinalIgnoreCase))
                        {
                            facResp.Data.EstadoFactura = "Pagada";
                            var modFac = await _unidadDeTrabajo.TFactura.ModificarAsync(facResp.Data);
                            if (!modFac.Success)
                            {
                                _unidadDeTrabajo.RollBack();
                                return Result<ETPago>.Fail(modFac.Error);
                            }
                        }
                    }
                }

                _unidadDeTrabajo.CompletarTran();
                resultado.Data = _mapper.Map<ETPago>(resp.Data);
            }
            catch (Exception ex)
            {
                _unidadDeTrabajo.RollBack();
                _logger.LogError("Error al insertar pago: {Mensaje}", ex.Message);
                resultado.Error = "Error al insertar pago : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETPago>>> ListarAsync()
        {
            Result<IEnumerable<ETPago>> resultado = new Result<IEnumerable<ETPago>>();
            try
            {
                var resp = await _unidadDeTrabajo.TPago.ListarAsync();
                if (!resp.Success) return Result<IEnumerable<ETPago>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETPago>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al listar pagos: {Mensaje}", ex.Message);
                resultado.Error = "Error al listar pagos : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Modifica un pago no confirmado validando el monto, el método de pago y la unicidad del comprobante.
        /// </summary>
        public async Task<Result<ETPago>> ModificarAsync(ETPago obDatos)
        {
            Result<ETPago> resultado = new Result<ETPago>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<ETPago>.Fail("Debe indicar un identificador de pago válido.");

                var existente = await _unidadDeTrabajo.TPago.ObtenerEntidadAsync(p => p.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<ETPago>.Fail("El pago que intenta modificar no existe.");

                if (string.Equals(existente.Data.EstadoPago, "Confirmado", StringComparison.OrdinalIgnoreCase))
                    return Result<ETPago>.Fail("Por regla de negocio no se permite modificar un pago confirmado.");

                if (obDatos.Monto <= 0)
                    return Result<ETPago>.Fail("El monto del pago debe ser mayor que cero.");

                if (string.IsNullOrWhiteSpace(obDatos.MetodoPago))
                    return Result<ETPago>.Fail("Debe indicar el método de pago.");

                if (!string.IsNullOrWhiteSpace(obDatos.NumeroComprobante))
                {
                    obDatos.NumeroComprobante = obDatos.NumeroComprobante.Trim();
                    bool dupComp = await _unidadDeTrabajo.TPago.Consultar()
                        .AnyAsync(p => p.Id != obDatos.Id && p.NumeroComprobante == obDatos.NumeroComprobante);
                    if (dupComp)
                        return Result<ETPago>.Fail($"Ya existe otro pago con el comprobante '{obDatos.NumeroComprobante}'.");
                }

                _unidadDeTrabajo.DiscardChanges();
                var entidad = _mapper.Map<Pago>(obDatos);
                var resp = await _unidadDeTrabajo.TPago.ModificarAsync(entidad);
                if (!resp.Success) return Result<ETPago>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETPago>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al modificar pago: {Mensaje}", ex.Message);
                resultado.Error = "Error al modificar pago : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETPago>>> ObtenerAsync(ETPago obDatos)
        {
            Result<IEnumerable<ETPago>> resultado = new Result<IEnumerable<ETPago>>();
            try
            {
                var resp = await _unidadDeTrabajo.TPago.BuscarAsync(p =>
                    (obDatos.Id == 0 || p.Id == obDatos.Id) &&
                    (obDatos.ReservacionId == 0 || p.ReservacionId == obDatos.ReservacionId) &&
                    (string.IsNullOrEmpty(obDatos.MetodoPago) || p.MetodoPago.Contains(obDatos.MetodoPago)) &&
                    (string.IsNullOrEmpty(obDatos.EstadoPago) || p.EstadoPago.Contains(obDatos.EstadoPago))
                );
                if (!resp.Success) return Result<IEnumerable<ETPago>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETPago>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener pagos: {Mensaje}", ex.Message);
                resultado.Error = "Error al obtener pagos : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Calcula el resumen de ingresos de pagos confirmados agrupados por año, mes y método de pago en un rango opcional de fechas.
        /// </summary>
        public async Task<Result<IEnumerable<IngresoPeriodoDTO>>> IngresosPorPeriodoAsync(DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            Result<IEnumerable<IngresoPeriodoDTO>> resultado = new Result<IEnumerable<IngresoPeriodoDTO>>();
            try
            {
                if (fechaInicio.HasValue && fechaFin.HasValue && fechaInicio.Value > fechaFin.Value)
                    return Result<IEnumerable<IngresoPeriodoDTO>>.Fail("La fecha inicial no puede ser mayor que la fecha final.");

                var query = _unidadDeTrabajo.TPago.Consultar()
                    .Where(p => p.EstadoPago == "Confirmado");

                if (fechaInicio.HasValue)
                    query = query.Where(p => p.FechaPago >= fechaInicio.Value);

                if (fechaFin.HasValue)
                {
                    var finEfectivo = fechaFin.Value.TimeOfDay == TimeSpan.Zero
                        ? fechaFin.Value.Date.AddDays(1).AddTicks(-1)
                        : fechaFin.Value;
                    query = query.Where(p => p.FechaPago <= finEfectivo);
                }

                var resumen = await query
                    .GroupBy(p => new { p.FechaPago.Year, p.FechaPago.Month, p.MetodoPago })
                    .Select(g => new IngresoPeriodoDTO
                    {
                        Anio = g.Key.Year,
                        Mes = g.Key.Month,
                        MetodoPago = g.Key.MetodoPago,
                        CantidadPagos = g.Count(),
                        TotalIngresos = g.Sum(x => x.Monto)
                    })
                    .OrderByDescending(x => x.Anio)
                    .ThenByDescending(x => x.Mes)
                    .ToListAsync();

                resultado.Data = resumen;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al calcular ingresos por período: {Mensaje}", ex.Message);
                resultado.Error = "Error al calcular ingresos por período : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }
    }
}
