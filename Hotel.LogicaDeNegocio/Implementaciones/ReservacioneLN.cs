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
    /// Orquesta el ciclo de vida de las reservaciones: disponibilidad, cálculo de tarifas e IVA, Check-In, Check-Out y métricas de ocupación.
    /// </summary>
    public class ReservacioneLN : BaseLN<ReservacioneLN>, IReservacioneLN
    {
        public ReservacioneLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<ReservacioneLN> logger) : base(unidadDeTrabajo, mapper, logger)
        {
        }

        public async Task<Result<ETReservacione>> BuscarAsync(ETReservacione obDatos)
        {
            Result<ETReservacione> resultado = new Result<ETReservacione>();
            try
            {
                var resp = await _unidadDeTrabajo.TReservacione.ObtenerEntidadAsync(
                    r => r.Id == obDatos.Id,
                    new List<string> { "AcompanantesReservas" });
                if (!resp.Success) return Result<ETReservacione>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETReservacione>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al buscar reservación: {Mensaje}", ex.Message);
                resultado.Error = "Error al buscar reservación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Elimina una reservación únicamente si no está en curso ni completada y carece de registros asociados (pagos, pedidos, factura, consumos o acompañantes).
        /// </summary>
        public async Task<Result<bool>> EliminarAsync(ETReservacione obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<bool>.Fail("Debe indicar un identificador de reservación válido.");

                var existente = await _unidadDeTrabajo.TReservacione.ObtenerEntidadAsync(r => r.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<bool>.Fail("La reservación no existe.");

                if (string.Equals(existente.Data.Estado, "EnCurso", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(existente.Data.Estado, "En Curso", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(existente.Data.Estado, "Completada", StringComparison.OrdinalIgnoreCase))
                {
                    return Result<bool>.Fail("No se puede eliminar una reservación en curso o completada.");
                }

                bool tienePagos = await _unidadDeTrabajo.TPago.Consultar().AnyAsync(p => p.ReservacionId == obDatos.Id);
                bool tienePedidos = await _unidadDeTrabajo.TPedidosRestaurante.Consultar().AnyAsync(p => p.ReservacionId == obDatos.Id);
                bool tieneFactura = await _unidadDeTrabajo.TFactura.Consultar().AnyAsync(f => f.ReservacionId == obDatos.Id);
                bool tieneConsumos = await _unidadDeTrabajo.TConsumosAdicionale.Consultar().AnyAsync(c => c.ReservacionId == obDatos.Id);
                bool tieneAcompanantes = await _unidadDeTrabajo.TAcompanantesReserva.Consultar().AnyAsync(a => a.ReservacionId == obDatos.Id);

                if (tienePagos || tienePedidos || tieneFactura || tieneConsumos || tieneAcompanantes)
                    return Result<bool>.Fail("No se puede eliminar la reservación porque tiene pagos, pedidos, consumos, factura o acompañantes asociados. Utiliza la opción 'Cancelar'.");

                var resp = await _unidadDeTrabajo.TReservacione.EliminarAsync(existente.Data);
                if (!resp.Success) return Result<bool>.Fail(resp.Error);
                resultado.Data = resp.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar reservación: {Mensaje}", ex.Message);
                resultado.Error = "Error al eliminar reservación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Crea una reservación en transacción validando cliente, capacidad y ausencia de traslapes, calcula hospedaje, IVA y anticipo, y marca la habitación como Reservada.
        /// </summary>
        public async Task<Result<ETReservacione>> InsertarAsync(ETReservacione obDatos)
        {
            Result<ETReservacione> resultado = new Result<ETReservacione>();

            if (obDatos.FechaInicio.Date < DateTime.Today)
                return Result<ETReservacione>.Fail("No se permiten reservaciones con fecha de entrada anterior al día de hoy.");

            if (obDatos.FechaInicio.Date >= obDatos.FechaFin.Date)
                return Result<ETReservacione>.Fail("La fecha de entrada debe ser anterior a la fecha de salida (mínimo 1 noche).");

            if (obDatos.CantidadAdultos <= 0)
                return Result<ETReservacione>.Fail("Debe indicar al menos un huésped adulto.");

            if (obDatos.CantidadNinos < 0)
                return Result<ETReservacione>.Fail("La cantidad de niños no puede ser negativa.");

            if (obDatos.RecargoFinDeSemana < 0 || obDatos.RecargoPersonasExtra < 0 || obDatos.DescuentoCliente < 0 || obDatos.TotalPagado < 0)
                return Result<ETReservacione>.Fail("Los montos de recargos, descuentos o pagos no pueden ser negativos.");

            if (obDatos.PorcentajeIva < 0 || obDatos.PorcentajeIva > 100 || obDatos.PorcentajeAnticipo < 0 || obDatos.PorcentajeAnticipo > 100)
                return Result<ETReservacione>.Fail("Los porcentajes de IVA y anticipo deben estar entre 0 y 100.");

            if (obDatos.FactorTemporada < 0 || obDatos.FactorTemporada >= 100)
                return Result<ETReservacione>.Fail("El factor de temporada está fuera del rango permitido.");

            if (!string.IsNullOrEmpty(obDatos.Observaciones) && obDatos.Observaciones.Length > 500)
                return Result<ETReservacione>.Fail("Las observaciones no pueden exceder 500 caracteres.");

            if (!string.IsNullOrEmpty(obDatos.Codigo) && obDatos.Codigo.Length > 30)
                return Result<ETReservacione>.Fail("El código de reservación no puede exceder 30 caracteres.");

            _unidadDeTrabajo.EmpezarTransaccion();
            try
            {
                // 0. Validar cliente activo
                var clienteResp = await _unidadDeTrabajo.TCliente.ObtenerEntidadAsync(c => c.Id == obDatos.ClienteId);
                if (clienteResp.Data == null || !clienteResp.Data.Activo)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail("El cliente seleccionado no existe o se encuentra inactivo.");
                }

                // 1. Validar habitación activa y operativa
                var habResp = await _unidadDeTrabajo.THabitacione.ObtenerEntidadAsync(
                    h => h.Id == obDatos.HabitacionId,
                    new List<string> { "TipoHabitacion" });

                if (habResp.Data == null || !habResp.Data.Activo)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail("La habitación seleccionada no existe o está inactiva.");
                }

                var habitacion = habResp.Data;
                if (!string.Equals(habitacion.EstadoOperativo, "Disponible", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(habitacion.EstadoOperativo, "Reservada", StringComparison.OrdinalIgnoreCase))
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail($"La habitación {habitacion.Numero} no se puede reservar porque su estado actual es '{habitacion.EstadoOperativo}'.");
                }

                // 2. Validar capacidad de huéspedes
                obDatos.CantidadHuespedes = obDatos.CantidadAdultos + obDatos.CantidadNinos;
                int capacidadMaxima = habitacion.TipoHabitacion.CapacidadAdultos + habitacion.TipoHabitacion.CapacidadNinos;
                if (obDatos.CantidadHuespedes > capacidadMaxima)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail($"La cantidad de huéspedes ({obDatos.CantidadHuespedes}) supera la capacidad máxima de la habitación ({capacidadMaxima}).");
                }

                // 3. Revalidar traslape [nuevaEntrada, nuevaSalida) dentro de la transacción
                bool existeTraslape = await _unidadDeTrabajo.TReservacione.Consultar()
                    .AnyAsync(r =>
                        r.HabitacionId == obDatos.HabitacionId &&
                        r.Estado != "Cancelada" &&
                        r.Estado != "Completada" &&
                        obDatos.FechaInicio < r.FechaFin &&
                        obDatos.FechaFin > r.FechaInicio);

                if (existeTraslape)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail("La habitación ya tiene otra reservación activa o estadía vigente en el rango de fechas solicitado.");
                }

                // 4. Calcular noches y costos automáticos si no vienen calculados
                int noches = Math.Max(1, (int)Math.Ceiling((obDatos.FechaFin.Date - obDatos.FechaInicio.Date).TotalDays));
                obDatos.NochesHospedaje = noches;

                if (obDatos.TarifaBasePorNoche <= 0)
                    obDatos.TarifaBasePorNoche = habitacion.TipoHabitacion.PrecioBasePorNoche;

                if (obDatos.FactorTemporada <= 0)
                    obDatos.FactorTemporada = 1.00m;

                if (obDatos.SubtotalHospedaje <= 0)
                {
                    obDatos.SubtotalHospedaje = Math.Max(0m,
                        (noches * obDatos.TarifaBasePorNoche * obDatos.FactorTemporada)
                        + obDatos.RecargoFinDeSemana + obDatos.RecargoPersonasExtra - obDatos.DescuentoCliente);
                }

                if (obDatos.PorcentajeIva <= 0)
                    obDatos.PorcentajeIva = 13.00m;

                obDatos.MontoIva = Math.Round(obDatos.SubtotalHospedaje * (obDatos.PorcentajeIva / 100m), 2);
                obDatos.CostoTotal = Math.Max(0m, obDatos.SubtotalHospedaje + obDatos.MontoIva + obDatos.TotalConsumosRestaurante + obDatos.TotalConsumosMinibarOtros + obDatos.AjustesAutorizados);

                if (obDatos.PorcentajeAnticipo <= 0)
                    obDatos.PorcentajeAnticipo = 30.00m;

                obDatos.MontoAnticipoRequerido = Math.Round(obDatos.CostoTotal * (obDatos.PorcentajeAnticipo / 100m), 2);
                obDatos.SaldoPendiente = Math.Max(0m, obDatos.CostoTotal - obDatos.TotalPagado);

                if (string.IsNullOrWhiteSpace(obDatos.Codigo))
                {
                    string codigoGen;
                    do
                    {
                        codigoGen = $"RES-{DateTime.Now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
                    } while (await _unidadDeTrabajo.TReservacione.Consultar().AnyAsync(r => r.Codigo == codigoGen));
                    obDatos.Codigo = codigoGen;
                }
                else
                {
                    obDatos.Codigo = obDatos.Codigo.Trim();
                    bool codigoDup = await _unidadDeTrabajo.TReservacione.Consultar().AnyAsync(r => r.Codigo == obDatos.Codigo);
                    if (codigoDup)
                    {
                        _unidadDeTrabajo.RollBack();
                        return Result<ETReservacione>.Fail($"Ya existe una reservación con el código '{obDatos.Codigo}'.");
                    }
                }

                if (obDatos.FechaRegistro == default)
                    obDatos.FechaRegistro = DateTime.Now;

                if (string.IsNullOrWhiteSpace(obDatos.Estado))
                    obDatos.Estado = "Pendiente Pago";

                var estadosValidos = new[] { "Pendiente Pago", "Confirmada", "EnCurso", "Completada", "Cancelada" };
                if (!estadosValidos.Contains(obDatos.Estado))
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail($"El estado '{obDatos.Estado}' no es válido para una reservación.");
                }

                var entidad = _mapper.Map<Reservacione>(obDatos);
                var resp = await _unidadDeTrabajo.TReservacione.InsertarAsync(entidad);
                if (!resp.Success)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail(resp.Error);
                }

                if (string.Equals(habitacion.EstadoOperativo, "Disponible", StringComparison.OrdinalIgnoreCase))
                {
                    habitacion.EstadoOperativo = "Reservada";
                    var modHab = await _unidadDeTrabajo.THabitacione.ModificarAsync(habitacion);
                    if (!modHab.Success)
                    {
                        _unidadDeTrabajo.RollBack();
                        return Result<ETReservacione>.Fail(modHab.Error);
                    }
                }

                _unidadDeTrabajo.CompletarTran();
                resultado.Data = _mapper.Map<ETReservacione>(resp.Data);
            }
            catch (Exception ex)
            {
                _unidadDeTrabajo.RollBack();
                _logger.LogError("Error al insertar reservación: {Mensaje}", ex.Message);
                resultado.Error = "Error al insertar reservación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETReservacione>>> ListarAsync()
        {
            Result<IEnumerable<ETReservacione>> resultado = new Result<IEnumerable<ETReservacione>>();
            try
            {
                var resp = await _unidadDeTrabajo.TReservacione.ListarAsync(new List<string> { "AcompanantesReservas" });
                if (!resp.Success) return Result<IEnumerable<ETReservacione>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETReservacione>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al listar reservaciones: {Mensaje}", ex.Message);
                resultado.Error = "Error al listar reservaciones : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Modifica o cancela una reservación en transacción, revalidando capacidad y traslapes ante cambios de habitación o fechas y sincronizando estados operativos.
        /// </summary>
        public async Task<Result<ETReservacione>> ModificarAsync(ETReservacione obDatos)
        {
            Result<ETReservacione> resultado = new Result<ETReservacione>();
            if (obDatos.Id <= 0)
                return Result<ETReservacione>.Fail("Debe indicar un identificador de reservación válido.");

            if (obDatos.FechaInicio.Date >= obDatos.FechaFin.Date)
                return Result<ETReservacione>.Fail("La fecha de entrada debe ser anterior a la fecha de salida.");

            if (obDatos.CantidadAdultos <= 0 || obDatos.CantidadNinos < 0)
                return Result<ETReservacione>.Fail("La cantidad de huéspedes no es válida.");

            var estadosValidos = new[] { "Pendiente Pago", "Confirmada", "EnCurso", "Completada", "Cancelada" };
            if (string.IsNullOrWhiteSpace(obDatos.Estado) || !estadosValidos.Contains(obDatos.Estado))
                return Result<ETReservacione>.Fail($"El estado '{obDatos.Estado}' no es válido para una reservación.");

            if (!string.IsNullOrEmpty(obDatos.Observaciones) && obDatos.Observaciones.Length > 500)
                return Result<ETReservacione>.Fail("Las observaciones no pueden exceder 500 caracteres.");

            _unidadDeTrabajo.EmpezarTransaccion();
            try
            {
                var actualResp = await _unidadDeTrabajo.TReservacione.ObtenerEntidadAsync(r => r.Id == obDatos.Id);
                if (actualResp.Data == null)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail("La reservación que intenta modificar no existe.");
                }

                var actual = actualResp.Data;
                int habitacionAnteriorId = actual.HabitacionId;
                bool esCancelacion = string.Equals(obDatos.Estado, "Cancelada", StringComparison.OrdinalIgnoreCase);

                if (esCancelacion)
                {
                    if (string.Equals(actual.Estado, "EnCurso", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(actual.Estado, "En Curso", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(actual.Estado, "Completada", StringComparison.OrdinalIgnoreCase))
                    {
                        _unidadDeTrabajo.RollBack();
                        return Result<ETReservacione>.Fail($"No se puede cancelar una reservación en estado '{actual.Estado}'.");
                    }

                    obDatos.SaldoPendiente = 0m;
                }
                else
                {
                    if (string.Equals(actual.Estado, "Cancelada", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(actual.Estado, "Completada", StringComparison.OrdinalIgnoreCase))
                    {
                        _unidadDeTrabajo.RollBack();
                        return Result<ETReservacione>.Fail($"No se puede modificar una reservación en estado final '{actual.Estado}'.");
                    }

                    bool cambiaronFechasOHab = actual.HabitacionId != obDatos.HabitacionId ||
                                               actual.FechaInicio.Date != obDatos.FechaInicio.Date ||
                                               actual.FechaFin.Date != obDatos.FechaFin.Date;

                    if (cambiaronFechasOHab)
                    {
                        if (obDatos.FechaInicio.Date < DateTime.Today && obDatos.FechaInicio.Date < actual.FechaInicio.Date)
                        {
                            _unidadDeTrabajo.RollBack();
                            return Result<ETReservacione>.Fail("No se puede mover la fecha de entrada a una fecha pasada.");
                        }

                        var habCheck = await _unidadDeTrabajo.THabitacione.ObtenerEntidadAsync(
                            h => h.Id == obDatos.HabitacionId,
                            new List<string> { "TipoHabitacion" });
                        if (habCheck.Data == null || !habCheck.Data.Activo)
                        {
                            _unidadDeTrabajo.RollBack();
                            return Result<ETReservacione>.Fail("La habitación seleccionada no existe o está inactiva.");
                        }

                        if (habitacionAnteriorId != obDatos.HabitacionId &&
                            !string.Equals(habCheck.Data.EstadoOperativo, "Disponible", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(habCheck.Data.EstadoOperativo, "Reservada", StringComparison.OrdinalIgnoreCase))
                        {
                            _unidadDeTrabajo.RollBack();
                            return Result<ETReservacione>.Fail($"No se puede reasignar a la habitación {habCheck.Data.Numero} porque su estado actual es '{habCheck.Data.EstadoOperativo}'.");
                        }

                        obDatos.CantidadHuespedes = obDatos.CantidadAdultos + obDatos.CantidadNinos;
                        int capMax = habCheck.Data.TipoHabitacion.CapacidadAdultos + habCheck.Data.TipoHabitacion.CapacidadNinos;
                        if (obDatos.CantidadHuespedes > capMax)
                        {
                            _unidadDeTrabajo.RollBack();
                            return Result<ETReservacione>.Fail($"La cantidad de huéspedes ({obDatos.CantidadHuespedes}) supera la capacidad máxima ({capMax}).");
                        }

                        bool traslape = await _unidadDeTrabajo.TReservacione.Consultar()
                            .AnyAsync(r =>
                                r.Id != obDatos.Id &&
                                r.HabitacionId == obDatos.HabitacionId &&
                                r.Estado != "Cancelada" &&
                                r.Estado != "Completada" &&
                                obDatos.FechaInicio < r.FechaFin &&
                                obDatos.FechaFin > r.FechaInicio);

                        if (traslape)
                        {
                            _unidadDeTrabajo.RollBack();
                            return Result<ETReservacione>.Fail("La habitación ya tiene otra reservación activa en ese rango de fechas.");
                        }
                    }
                }

                if (!string.IsNullOrWhiteSpace(obDatos.Codigo))
                {
                    obDatos.Codigo = obDatos.Codigo.Trim();
                    bool codigoDup = await _unidadDeTrabajo.TReservacione.Consultar()
                        .AnyAsync(r => r.Id != obDatos.Id && r.Codigo == obDatos.Codigo);
                    if (codigoDup)
                    {
                        _unidadDeTrabajo.RollBack();
                        return Result<ETReservacione>.Fail($"Ya existe otra reservación con el código '{obDatos.Codigo}'.");
                    }
                }

                _unidadDeTrabajo.DiscardChanges();
                var entidad = _mapper.Map<Reservacione>(obDatos);
                var resp = await _unidadDeTrabajo.TReservacione.ModificarAsync(entidad);
                if (!resp.Success)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail(resp.Error);
                }

                if (esCancelacion)
                {
                    var habResp = await _unidadDeTrabajo.THabitacione.ObtenerEntidadAsync(h => h.Id == obDatos.HabitacionId);
                    if (habResp.Data != null && string.Equals(habResp.Data.EstadoOperativo, "Reservada", StringComparison.OrdinalIgnoreCase))
                    {
                        bool tieneOtrasActivas = await _unidadDeTrabajo.TReservacione.Consultar()
                            .AnyAsync(r =>
                                r.Id != obDatos.Id &&
                                r.HabitacionId == obDatos.HabitacionId &&
                                r.Estado != "Cancelada" &&
                                r.Estado != "Completada");

                        if (!tieneOtrasActivas)
                        {
                            habResp.Data.EstadoOperativo = "Disponible";
                            var modHab = await _unidadDeTrabajo.THabitacione.ModificarAsync(habResp.Data);
                            if (!modHab.Success)
                            {
                                _unidadDeTrabajo.RollBack();
                                return Result<ETReservacione>.Fail(modHab.Error);
                            }
                        }
                    }
                }
                else if (habitacionAnteriorId != obDatos.HabitacionId)
                {
                    bool esEnCurso = string.Equals(obDatos.Estado, "EnCurso", StringComparison.OrdinalIgnoreCase);

                    // Actualizar estado de la nueva habitación
                    var habNuevaResp = await _unidadDeTrabajo.THabitacione.ObtenerEntidadAsync(h => h.Id == obDatos.HabitacionId);
                    if (habNuevaResp.Data != null)
                    {
                        string? nuevoEstadoHab = null;
                        if (esEnCurso && !string.Equals(habNuevaResp.Data.EstadoOperativo, "Ocupada", StringComparison.OrdinalIgnoreCase))
                            nuevoEstadoHab = "Ocupada";
                        else if (!esEnCurso && string.Equals(habNuevaResp.Data.EstadoOperativo, "Disponible", StringComparison.OrdinalIgnoreCase))
                            nuevoEstadoHab = "Reservada";

                        if (nuevoEstadoHab != null)
                        {
                            habNuevaResp.Data.EstadoOperativo = nuevoEstadoHab;
                            var modNueva = await _unidadDeTrabajo.THabitacione.ModificarAsync(habNuevaResp.Data);
                            if (!modNueva.Success)
                            {
                                _unidadDeTrabajo.RollBack();
                                return Result<ETReservacione>.Fail(modNueva.Error);
                            }
                        }
                    }

                    // Liberar la habitación anterior si ya no tiene otras reservaciones activas
                    var habAntResp = await _unidadDeTrabajo.THabitacione.ObtenerEntidadAsync(h => h.Id == habitacionAnteriorId);
                    if (habAntResp.Data != null &&
                        (string.Equals(habAntResp.Data.EstadoOperativo, "Reservada", StringComparison.OrdinalIgnoreCase) ||
                         (esEnCurso && string.Equals(habAntResp.Data.EstadoOperativo, "Ocupada", StringComparison.OrdinalIgnoreCase))))
                    {
                        bool tieneOtrasEnAnt = await _unidadDeTrabajo.TReservacione.Consultar()
                            .AnyAsync(r =>
                                r.Id != obDatos.Id &&
                                r.HabitacionId == habitacionAnteriorId &&
                                r.Estado != "Cancelada" &&
                                r.Estado != "Completada");

                        string estadoAntDestino = tieneOtrasEnAnt ? "Reservada" : "Disponible";
                        if (!string.Equals(habAntResp.Data.EstadoOperativo, estadoAntDestino, StringComparison.OrdinalIgnoreCase))
                        {
                            habAntResp.Data.EstadoOperativo = estadoAntDestino;
                            var modAnt = await _unidadDeTrabajo.THabitacione.ModificarAsync(habAntResp.Data);
                            if (!modAnt.Success)
                            {
                                _unidadDeTrabajo.RollBack();
                                return Result<ETReservacione>.Fail(modAnt.Error);
                            }
                        }
                    }
                }

                _unidadDeTrabajo.CompletarTran();
                resultado.Data = _mapper.Map<ETReservacione>(resp.Data);
            }
            catch (Exception ex)
            {
                _unidadDeTrabajo.RollBack();
                _logger.LogError("Error al modificar reservación: {Mensaje}", ex.Message);
                resultado.Error = "Error al modificar reservación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETReservacione>>> ObtenerAsync(ETReservacione obDatos)
        {
            Result<IEnumerable<ETReservacione>> resultado = new Result<IEnumerable<ETReservacione>>();
            try
            {
                var resp = await _unidadDeTrabajo.TReservacione.BuscarAsync(r =>
                    (obDatos.Id == 0 || r.Id == obDatos.Id) &&
                    (obDatos.ClienteId == 0 || r.ClienteId == obDatos.ClienteId) &&
                    (obDatos.HabitacionId == 0 || r.HabitacionId == obDatos.HabitacionId) &&
                    (string.IsNullOrEmpty(obDatos.Codigo) || r.Codigo.Contains(obDatos.Codigo)) &&
                    (string.IsNullOrEmpty(obDatos.Estado) || r.Estado.Contains(obDatos.Estado)) &&
                    (obDatos.FechaInicio == default || r.FechaInicio >= obDatos.FechaInicio) &&
                    (obDatos.FechaFin == default || r.FechaFin <= obDatos.FechaFin),
                    new List<string> { "AcompanantesReservas" }
                );
                if (!resp.Success) return Result<IEnumerable<ETReservacione>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETReservacione>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener reservaciones: {Mensaje}", ex.Message);
                resultado.Error = "Error al obtener reservaciones : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Registra el Check-In en transacción sobre una reservación confirmada, asigna la llave magnética y cambia la habitación a estado Ocupada.
        /// </summary>
        public async Task<Result<ETReservacione>> RegistrarCheckInAsync(int reservacionId, string? codigoLlaveMagnetica = null)
        {
            Result<ETReservacione> resultado = new Result<ETReservacione>();
            if (!string.IsNullOrEmpty(codigoLlaveMagnetica) && codigoLlaveMagnetica.Trim().Length > 50)
                return Result<ETReservacione>.Fail("El código de llave magnética no puede exceder 50 caracteres.");

            _unidadDeTrabajo.EmpezarTransaccion();
            try
            {
                var resp = await _unidadDeTrabajo.TReservacione.ObtenerEntidadAsync(r => r.Id == reservacionId);
                if (resp.Data == null)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail("La reservación no existe.");
                }

                var reserva = resp.Data;
                if (!string.Equals(reserva.Estado, "Confirmada", StringComparison.OrdinalIgnoreCase))
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail($"Solo se permite realizar Check-In para reservaciones confirmadas. Estado actual: '{reserva.Estado}'.");
                }

                var habResp = await _unidadDeTrabajo.THabitacione.ObtenerEntidadAsync(h => h.Id == reserva.HabitacionId);
                if (habResp.Data == null || !habResp.Data.Activo)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail("La habitación asociada a la reservación no existe o está inactiva.");
                }

                if (!string.Equals(habResp.Data.EstadoOperativo, "Disponible", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(habResp.Data.EstadoOperativo, "Reservada", StringComparison.OrdinalIgnoreCase))
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail($"No se puede realizar Check-In porque la habitación {habResp.Data.Numero} está en estado '{habResp.Data.EstadoOperativo}'.");
                }

                reserva.Estado = "EnCurso";
                reserva.FechaHoraCheckInReal = DateTime.Now;
                reserva.CodigoLlaveMagnetica = string.IsNullOrWhiteSpace(codigoLlaveMagnetica)
                    ? $"KEY-{reserva.HabitacionId}-{DateTime.Now:HHmmss}"
                    : codigoLlaveMagnetica.Trim();

                habResp.Data.EstadoOperativo = "Ocupada";

                var modRes = await _unidadDeTrabajo.TReservacione.ModificarAsync(reserva);
                if (!modRes.Success)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail(modRes.Error);
                }

                var modHab = await _unidadDeTrabajo.THabitacione.ModificarAsync(habResp.Data);
                if (!modHab.Success)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail(modHab.Error);
                }

                _unidadDeTrabajo.CompletarTran();
                resultado.Data = _mapper.Map<ETReservacione>(reserva);
            }
            catch (Exception ex)
            {
                _unidadDeTrabajo.RollBack();
                _logger.LogError("Error al registrar Check-In: {Mensaje}", ex.Message);
                resultado.Error = "Error al registrar Check-In : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Registra el Check-Out en transacción sobre una estadía en curso, aplica ajustes autorizados, recalcula el saldo final y envía la habitación a limpieza.
        /// </summary>
        public async Task<Result<ETReservacione>> RegistrarCheckOutAsync(
            int reservacionId,
            bool inspeccionOk = true,
            decimal ajustesAutorizados = 0m,
            string? observacionesCheckOut = null)
        {
            Result<ETReservacione> resultado = new Result<ETReservacione>();
            if (!string.IsNullOrEmpty(observacionesCheckOut) && observacionesCheckOut.Trim().Length > 300)
                return Result<ETReservacione>.Fail("Las observaciones de Check-Out no pueden exceder 300 caracteres.");

            _unidadDeTrabajo.EmpezarTransaccion();
            try
            {
                var resp = await _unidadDeTrabajo.TReservacione.ObtenerEntidadAsync(r => r.Id == reservacionId);
                if (resp.Data == null)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail("La reservación no existe.");
                }

                var reserva = resp.Data;
                if (!string.Equals(reserva.Estado, "EnCurso", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(reserva.Estado, "En Curso", StringComparison.OrdinalIgnoreCase))
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail("No se permite registrar la salida (Check-Out) sin un Check-In previo en curso.");
                }

                var habResp = await _unidadDeTrabajo.THabitacione.ObtenerEntidadAsync(h => h.Id == reserva.HabitacionId);
                if (habResp.Data == null)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail("La habitación asociada no existe.");
                }

                decimal nuevoCostoTotal = reserva.SubtotalHospedaje + reserva.MontoIva + reserva.TotalConsumosRestaurante + reserva.TotalConsumosMinibarOtros + ajustesAutorizados;
                if (nuevoCostoTotal < 0m)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail("Los ajustes autorizados no pueden generar un costo total negativo.");
                }

                reserva.FechaHoraCheckOutReal = DateTime.Now;
                reserva.InspeccionHabitacionOk = inspeccionOk;
                reserva.AjustesAutorizados = ajustesAutorizados;
                reserva.ObservacionesCheckOut = string.IsNullOrWhiteSpace(observacionesCheckOut) ? null : observacionesCheckOut.Trim();
                reserva.CostoTotal = nuevoCostoTotal;
                reserva.SaldoPendiente = Math.Max(0m, reserva.CostoTotal - reserva.TotalPagado);
                reserva.Estado = "Completada";

                habResp.Data.EstadoOperativo = "En Limpieza";

                var modRes = await _unidadDeTrabajo.TReservacione.ModificarAsync(reserva);
                if (!modRes.Success)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail(modRes.Error);
                }

                var modHab = await _unidadDeTrabajo.THabitacione.ModificarAsync(habResp.Data);
                if (!modHab.Success)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail(modHab.Error);
                }

                _unidadDeTrabajo.CompletarTran();
                resultado.Data = _mapper.Map<ETReservacione>(reserva);
            }
            catch (Exception ex)
            {
                _unidadDeTrabajo.RollBack();
                _logger.LogError("Error al registrar Check-Out: {Mensaje}", ex.Message);
                resultado.Error = "Error al registrar Check-Out : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Genera el resumen mensual de reservaciones, noches hospedadas e ingreso estimado excluyendo reservaciones canceladas.
        /// </summary>
        public async Task<Result<IEnumerable<ResumenOcupacionMesDTO>>> ResumenOcupacionPorMesAsync(int? anio = null)
        {
            Result<IEnumerable<ResumenOcupacionMesDTO>> resultado = new Result<IEnumerable<ResumenOcupacionMesDTO>>();
            try
            {
                var query = _unidadDeTrabajo.TReservacione.Consultar()
                    .Where(r => r.Estado != "Cancelada");

                if (anio.HasValue && anio.Value > 0)
                    query = query.Where(r => r.FechaInicio.Year == anio.Value);

                var resumen = await query
                    .GroupBy(r => new { r.FechaInicio.Year, r.FechaInicio.Month })
                    .Select(g => new ResumenOcupacionMesDTO
                    {
                        Anio = g.Key.Year,
                        Mes = g.Key.Month,
                        TotalReservaciones = g.Count(),
                        TotalNoches = g.Sum(x => x.NochesHospedaje),
                        IngresoEstimado = g.Sum(x => x.CostoTotal)
                    })
                    .OrderBy(x => x.Anio)
                    .ThenBy(x => x.Mes)
                    .ToListAsync();

                resultado.Data = resumen;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al generar resumen de ocupación por mes: {Mensaje}", ex.Message);
                resultado.Error = "Error al generar resumen de ocupación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Consulta el saldo pendiente actual de una reservación específica.
        /// </summary>
        public async Task<Result<decimal>> ConsultarSaldoPendienteAsync(int reservacionId)
        {
            Result<decimal> resultado = new Result<decimal>();
            try
            {
                var reserva = await _unidadDeTrabajo.TReservacione.Consultar()
                    .Where(r => r.Id == reservacionId)
                    .Select(r => new { r.CostoTotal, r.TotalPagado, r.SaldoPendiente })
                    .FirstOrDefaultAsync();

                if (reserva == null)
                    return Result<decimal>.Fail("La reservación no existe.");

                resultado.Data = reserva.SaldoPendiente;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al consultar saldo pendiente: {Mensaje}", ex.Message);
                resultado.Error = "Error al consultar saldo pendiente : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }
    }
}
