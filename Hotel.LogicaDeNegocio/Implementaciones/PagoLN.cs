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

        public async Task<Result<bool>> EliminarAsync(ETPago obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                var pagoExistente = await _unidadDeTrabajo.TPago.ObtenerEntidadAsync(p => p.Id == obDatos.Id);
                if (pagoExistente.Data != null && string.Equals(pagoExistente.Data.EstadoPago, "Confirmado", StringComparison.OrdinalIgnoreCase))
                {
                    return Result<bool>.Fail("Por regla de negocio no se permite eliminar físicamente transacciones de pago confirmadas.");
                }

                var entidad = _mapper.Map<Pago>(obDatos);
                var resp = await _unidadDeTrabajo.TPago.EliminarAsync(entidad);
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

        public async Task<Result<ETPago>> InsertarAsync(ETPago obDatos)
        {
            Result<ETPago> resultado = new Result<ETPago>();
            if (obDatos.Monto <= 0)
                return Result<ETPago>.Fail("El monto del pago debe ser mayor que cero.");

            if (string.IsNullOrWhiteSpace(obDatos.MetodoPago))
                return Result<ETPago>.Fail("Debe indicar el método de pago.");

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
                if (reserva.SaldoPendiente > 0 && obDatos.Monto > reserva.SaldoPendiente)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETPago>.Fail($"El monto ({obDatos.Monto:C}) excede el saldo pendiente de la reservación ({reserva.SaldoPendiente:C}).");
                }

                if (obDatos.FechaPago == default)
                    obDatos.FechaPago = DateTime.Now;

                if (string.IsNullOrWhiteSpace(obDatos.EstadoPago))
                    obDatos.EstadoPago = "Confirmado";

                if (string.IsNullOrWhiteSpace(obDatos.TipoComprobante))
                    obDatos.TipoComprobante = "Recibo";

                if (string.IsNullOrWhiteSpace(obDatos.NumeroComprobante))
                    obDatos.NumeroComprobante = $"PAG-{DateTime.Now:yyyyMMddHHmmss}";

                var entidad = _mapper.Map<Pago>(obDatos);
                var resp = await _unidadDeTrabajo.TPago.InsertarAsync(entidad);
                if (!resp.Success)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETPago>.Fail(resp.Error);
                }

                // Actualizar balance y estado de la reservación en la misma transacción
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

        public async Task<Result<ETPago>> ModificarAsync(ETPago obDatos)
        {
            Result<ETPago> resultado = new Result<ETPago>();
            try
            {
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

        public async Task<Result<IEnumerable<IngresoPeriodoDTO>>> IngresosPorPeriodoAsync(DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            Result<IEnumerable<IngresoPeriodoDTO>> resultado = new Result<IEnumerable<IngresoPeriodoDTO>>();
            try
            {
                var query = _unidadDeTrabajo.TPago.Consultar()
                    .Where(p => p.EstadoPago == "Confirmado");

                if (fechaInicio.HasValue)
                    query = query.Where(p => p.FechaPago >= fechaInicio.Value);

                if (fechaFin.HasValue)
                    query = query.Where(p => p.FechaPago <= fechaFin.Value);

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
