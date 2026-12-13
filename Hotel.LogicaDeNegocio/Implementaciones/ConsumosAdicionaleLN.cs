using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.InterfazAD;
using Hotel.Dominio.InterfazLN;
using Hotel.Utilitario;

namespace Hotel.LogicaDeNegocio.Implementaciones
{
    /// <summary>
    /// Gestiona los consumos adicionales (minibar y otros cargos) sincronizando de forma transaccional los totales de la reservación.
    /// </summary>
    public class ConsumosAdicionaleLN : BaseLN<ConsumosAdicionaleLN>, IConsumosAdicionaleLN
    {
        public ConsumosAdicionaleLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<ConsumosAdicionaleLN> logger) : base(unidadDeTrabajo, mapper, logger)
        {
        }

        public async Task<Result<ETConsumosAdicionale>> BuscarAsync(ETConsumosAdicionale obDatos)
        {
            Result<ETConsumosAdicionale> resultado = new Result<ETConsumosAdicionale>();
            try
            {
                var resp = await _unidadDeTrabajo.TConsumosAdicionale.ObtenerEntidadAsync(c => c.Id == obDatos.Id);
                if (!resp.Success) return Result<ETConsumosAdicionale>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETConsumosAdicionale>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al buscar consumo adicional: {Mensaje}", ex.Message);
                resultado.Error = "Error al buscar consumo adicional : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Elimina un consumo adicional en transacción y revierte su monto en los totales y saldo pendiente de la reservación.
        /// </summary>
        public async Task<Result<bool>> EliminarAsync(ETConsumosAdicionale obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            if (obDatos.Id <= 0)
                return Result<bool>.Fail("Debe indicar un identificador de consumo válido.");

            _unidadDeTrabajo.EmpezarTransaccion();
            try
            {
                var existente = await _unidadDeTrabajo.TConsumosAdicionale.ObtenerEntidadAsync(c => c.Id == obDatos.Id);
                if (existente.Data == null)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<bool>.Fail("El consumo adicional no existe.");
                }

                var resResp = await _unidadDeTrabajo.TReservacione.ObtenerEntidadAsync(r => r.Id == existente.Data.ReservacionId);
                if (resResp.Data != null && string.Equals(resResp.Data.Estado, "Completada", StringComparison.OrdinalIgnoreCase))
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<bool>.Fail("No se pueden eliminar consumos de una reservación ya completada.");
                }

                decimal montoRevertir = existente.Data.Subtotal;
                var resp = await _unidadDeTrabajo.TConsumosAdicionale.EliminarAsync(existente.Data);
                if (!resp.Success)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<bool>.Fail(resp.Error);
                }

                if (resResp.Data != null)
                {
                    var reserva = resResp.Data;
                    reserva.TotalConsumosMinibarOtros = Math.Max(0m, reserva.TotalConsumosMinibarOtros - montoRevertir);
                    reserva.CostoTotal = reserva.SubtotalHospedaje + reserva.MontoIva + reserva.TotalConsumosRestaurante + reserva.TotalConsumosMinibarOtros + reserva.AjustesAutorizados;
                    reserva.SaldoPendiente = string.Equals(reserva.Estado, "Cancelada", StringComparison.OrdinalIgnoreCase)
                        ? 0m
                        : Math.Max(0m, reserva.CostoTotal - reserva.TotalPagado);

                    var modRes = await _unidadDeTrabajo.TReservacione.ModificarAsync(reserva);
                    if (!modRes.Success)
                    {
                        _unidadDeTrabajo.RollBack();
                        return Result<bool>.Fail(modRes.Error);
                    }
                }

                _unidadDeTrabajo.CompletarTran();
                resultado.Data = resp.Data;
            }
            catch (Exception ex)
            {
                _unidadDeTrabajo.RollBack();
                _logger.LogError("Error al eliminar consumo adicional: {Mensaje}", ex.Message);
                resultado.Error = "Error al eliminar consumo adicional : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Registra un consumo adicional en transacción sobre una reservación activa, calcula el subtotal y actualiza el costo y saldo pendiente.
        /// </summary>
        public async Task<Result<ETConsumosAdicionale>> InsertarAsync(ETConsumosAdicionale obDatos)
        {
            Result<ETConsumosAdicionale> resultado = new Result<ETConsumosAdicionale>();

            if (obDatos.ReservacionId <= 0)
                return Result<ETConsumosAdicionale>.Fail("Debe indicar una reservación válida.");

            if (string.IsNullOrWhiteSpace(obDatos.Concepto))
                return Result<ETConsumosAdicionale>.Fail("Debe indicar el concepto del consumo.");

            if (string.IsNullOrWhiteSpace(obDatos.Descripcion))
                return Result<ETConsumosAdicionale>.Fail("Debe indicar la descripción del consumo.");

            obDatos.Concepto = obDatos.Concepto.Trim();
            obDatos.Descripcion = obDatos.Descripcion.Trim();

            if (obDatos.Concepto.Length > 60)
                return Result<ETConsumosAdicionale>.Fail("El concepto no puede exceder 60 caracteres.");

            if (obDatos.Descripcion.Length > 250)
                return Result<ETConsumosAdicionale>.Fail("La descripción no puede exceder 250 caracteres.");

            if (obDatos.Cantidad <= 0 || obDatos.PrecioUnitario < 0)
                return Result<ETConsumosAdicionale>.Fail("La cantidad debe ser mayor a cero y el precio no puede ser negativo.");

            _unidadDeTrabajo.EmpezarTransaccion();
            try
            {
                var resResp = await _unidadDeTrabajo.TReservacione.ObtenerEntidadAsync(r => r.Id == obDatos.ReservacionId);
                if (resResp.Data == null)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETConsumosAdicionale>.Fail("La reservación asociada no existe.");
                }

                var reserva = resResp.Data;
                if (string.Equals(reserva.Estado, "Cancelada", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(reserva.Estado, "Completada", StringComparison.OrdinalIgnoreCase))
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETConsumosAdicionale>.Fail($"No se pueden registrar consumos en una reservación en estado '{reserva.Estado}'.");
                }

                obDatos.Subtotal = obDatos.Cantidad * obDatos.PrecioUnitario;
                if (obDatos.FechaRegistro == default)
                    obDatos.FechaRegistro = DateTime.Now;

                var entidad = _mapper.Map<ConsumosAdicionale>(obDatos);
                var resp = await _unidadDeTrabajo.TConsumosAdicionale.InsertarAsync(entidad);
                if (!resp.Success)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETConsumosAdicionale>.Fail(resp.Error);
                }

                reserva.TotalConsumosMinibarOtros += entidad.Subtotal;
                reserva.CostoTotal += entidad.Subtotal;
                reserva.SaldoPendiente = Math.Max(0m, reserva.CostoTotal - reserva.TotalPagado);

                var modRes = await _unidadDeTrabajo.TReservacione.ModificarAsync(reserva);
                if (!modRes.Success)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETConsumosAdicionale>.Fail(modRes.Error);
                }

                _unidadDeTrabajo.CompletarTran();
                resultado.Data = _mapper.Map<ETConsumosAdicionale>(resp.Data);
            }
            catch (Exception ex)
            {
                _unidadDeTrabajo.RollBack();
                _logger.LogError("Error al insertar consumo adicional: {Mensaje}", ex.Message);
                resultado.Error = "Error al insertar consumo adicional : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETConsumosAdicionale>>> ListarAsync()
        {
            Result<IEnumerable<ETConsumosAdicionale>> resultado = new Result<IEnumerable<ETConsumosAdicionale>>();
            try
            {
                var resp = await _unidadDeTrabajo.TConsumosAdicionale.ListarAsync();
                if (!resp.Success) return Result<IEnumerable<ETConsumosAdicionale>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETConsumosAdicionale>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al listar consumos adicionales: {Mensaje}", ex.Message);
                resultado.Error = "Error al listar consumos adicionales : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Modifica un consumo adicional en transacción y ajusta el costo total y saldo pendiente de la reservación según la diferencia de subtotal.
        /// </summary>
        public async Task<Result<ETConsumosAdicionale>> ModificarAsync(ETConsumosAdicionale obDatos)
        {
            Result<ETConsumosAdicionale> resultado = new Result<ETConsumosAdicionale>();
            if (obDatos.Id <= 0)
                return Result<ETConsumosAdicionale>.Fail("Debe indicar un identificador de consumo válido.");

            if (string.IsNullOrWhiteSpace(obDatos.Concepto) || string.IsNullOrWhiteSpace(obDatos.Descripcion))
                return Result<ETConsumosAdicionale>.Fail("Debe indicar el concepto y la descripción del consumo.");

            obDatos.Concepto = obDatos.Concepto.Trim();
            obDatos.Descripcion = obDatos.Descripcion.Trim();

            if (obDatos.Concepto.Length > 60 || obDatos.Descripcion.Length > 250)
                return Result<ETConsumosAdicionale>.Fail("El concepto (máx. 60) o la descripción (máx. 250) exceden el límite permitido.");

            if (obDatos.Cantidad <= 0 || obDatos.PrecioUnitario < 0)
                return Result<ETConsumosAdicionale>.Fail("La cantidad debe ser mayor a cero y el precio no puede ser negativo.");

            _unidadDeTrabajo.EmpezarTransaccion();
            try
            {
                var existente = await _unidadDeTrabajo.TConsumosAdicionale.ObtenerEntidadAsync(c => c.Id == obDatos.Id);
                if (existente.Data == null)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETConsumosAdicionale>.Fail("El consumo adicional que intenta modificar no existe.");
                }

                var resResp = await _unidadDeTrabajo.TReservacione.ObtenerEntidadAsync(r => r.Id == existente.Data.ReservacionId);
                if (resResp.Data != null &&
                    (string.Equals(resResp.Data.Estado, "Cancelada", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(resResp.Data.Estado, "Completada", StringComparison.OrdinalIgnoreCase)))
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETConsumosAdicionale>.Fail($"No se pueden modificar consumos de una reservación en estado '{resResp.Data.Estado}'.");
                }

                decimal subtotalAnterior = existente.Data.Subtotal;
                obDatos.Subtotal = obDatos.Cantidad * obDatos.PrecioUnitario;
                decimal diferencia = obDatos.Subtotal - subtotalAnterior;

                _unidadDeTrabajo.DiscardChanges();
                var entidad = _mapper.Map<ConsumosAdicionale>(obDatos);
                var resp = await _unidadDeTrabajo.TConsumosAdicionale.ModificarAsync(entidad);
                if (!resp.Success)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETConsumosAdicionale>.Fail(resp.Error);
                }

                if (diferencia != 0m)
                {
                    var resAct = await _unidadDeTrabajo.TReservacione.ObtenerEntidadAsync(r => r.Id == entidad.ReservacionId);
                    if (resAct.Data != null)
                    {
                        resAct.Data.TotalConsumosMinibarOtros = Math.Max(0m, resAct.Data.TotalConsumosMinibarOtros + diferencia);
                        resAct.Data.CostoTotal = Math.Max(0m, resAct.Data.SubtotalHospedaje + resAct.Data.MontoIva + resAct.Data.TotalConsumosRestaurante + resAct.Data.TotalConsumosMinibarOtros + resAct.Data.AjustesAutorizados);
                        resAct.Data.SaldoPendiente = Math.Max(0m, resAct.Data.CostoTotal - resAct.Data.TotalPagado);

                        var modRes = await _unidadDeTrabajo.TReservacione.ModificarAsync(resAct.Data);
                        if (!modRes.Success)
                        {
                            _unidadDeTrabajo.RollBack();
                            return Result<ETConsumosAdicionale>.Fail(modRes.Error);
                        }
                    }
                }

                _unidadDeTrabajo.CompletarTran();
                resultado.Data = _mapper.Map<ETConsumosAdicionale>(resp.Data);
            }
            catch (Exception ex)
            {
                _unidadDeTrabajo.RollBack();
                _logger.LogError("Error al modificar consumo adicional: {Mensaje}", ex.Message);
                resultado.Error = "Error al modificar consumo adicional : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETConsumosAdicionale>>> ObtenerAsync(ETConsumosAdicionale obDatos)
        {
            Result<IEnumerable<ETConsumosAdicionale>> resultado = new Result<IEnumerable<ETConsumosAdicionale>>();
            try
            {
                var resp = await _unidadDeTrabajo.TConsumosAdicionale.BuscarAsync(c =>
                    (obDatos.Id == 0 || c.Id == obDatos.Id) &&
                    (obDatos.ReservacionId == 0 || c.ReservacionId == obDatos.ReservacionId) &&
                    (string.IsNullOrEmpty(obDatos.Concepto) || c.Concepto.Contains(obDatos.Concepto))
                );
                if (!resp.Success) return Result<IEnumerable<ETConsumosAdicionale>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETConsumosAdicionale>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener consumos adicionales: {Mensaje}", ex.Message);
                resultado.Error = "Error al obtener consumos adicionales : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }
    }
}
