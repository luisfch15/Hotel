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

        public async Task<Result<bool>> EliminarAsync(ETReservacione obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                var existente = await _unidadDeTrabajo.TReservacione.ObtenerEntidadAsync(r => r.Id == obDatos.Id);
                if (existente.Data != null &&
                    (string.Equals(existente.Data.Estado, "EnCurso", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(existente.Data.Estado, "Completada", StringComparison.OrdinalIgnoreCase)))
                {
                    return Result<bool>.Fail("No se puede eliminar una reservación en curso o completada.");
                }

                var entidad = _mapper.Map<Reservacione>(obDatos);
                var resp = await _unidadDeTrabajo.TReservacione.EliminarAsync(entidad);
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

        public async Task<Result<ETReservacione>> InsertarAsync(ETReservacione obDatos)
        {
            Result<ETReservacione> resultado = new Result<ETReservacione>();

            if (obDatos.FechaInicio >= obDatos.FechaFin)
                return Result<ETReservacione>.Fail("La fecha de entrada debe ser anterior a la fecha de salida.");

            _unidadDeTrabajo.EmpezarTransaccion();
            try
            {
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
                if (habitacion.EstadoOperativo == "En Mantenimiento" ||
                    habitacion.EstadoOperativo == "Bloqueada" ||
                    habitacion.EstadoOperativo == "Fuera de Servicio")
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail($"La habitación {habitacion.Numero} no se puede reservar porque está '{habitacion.EstadoOperativo}'.");
                }

                // 2. Validar capacidad de huéspedes
                if (obDatos.CantidadAdultos <= 0) obDatos.CantidadAdultos = 1;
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
                    obDatos.SubtotalHospedaje = (noches * obDatos.TarifaBasePorNoche * obDatos.FactorTemporada)
                        + obDatos.RecargoFinDeSemana + obDatos.RecargoPersonasExtra - obDatos.DescuentoCliente;
                }

                if (obDatos.PorcentajeIva <= 0)
                    obDatos.PorcentajeIva = 13.00m;

                obDatos.MontoIva = Math.Round(obDatos.SubtotalHospedaje * (obDatos.PorcentajeIva / 100m), 2);
                obDatos.CostoTotal = obDatos.SubtotalHospedaje + obDatos.MontoIva + obDatos.TotalConsumosRestaurante + obDatos.TotalConsumosMinibarOtros + obDatos.AjustesAutorizados;

                if (obDatos.PorcentajeAnticipo <= 0)
                    obDatos.PorcentajeAnticipo = 30.00m;

                obDatos.MontoAnticipoRequerido = Math.Round(obDatos.CostoTotal * (obDatos.PorcentajeAnticipo / 100m), 2);
                obDatos.SaldoPendiente = Math.Max(0m, obDatos.CostoTotal - obDatos.TotalPagado);

                if (string.IsNullOrWhiteSpace(obDatos.Codigo))
                    obDatos.Codigo = $"RES-{DateTime.Now:yyyy}-{Random.Shared.Next(1000, 9999)}";

                if (obDatos.FechaRegistro == default)
                    obDatos.FechaRegistro = DateTime.Now;

                if (string.IsNullOrWhiteSpace(obDatos.Estado))
                    obDatos.Estado = "Pendiente Pago";

                var entidad = _mapper.Map<Reservacione>(obDatos);
                var resp = await _unidadDeTrabajo.TReservacione.InsertarAsync(entidad);
                if (!resp.Success)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail(resp.Error);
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

        public async Task<Result<ETReservacione>> ModificarAsync(ETReservacione obDatos)
        {
            Result<ETReservacione> resultado = new Result<ETReservacione>();
            try
            {
                if (obDatos.FechaInicio >= obDatos.FechaFin)
                    return Result<ETReservacione>.Fail("La fecha de entrada debe ser anterior a la fecha de salida.");

                var entidad = _mapper.Map<Reservacione>(obDatos);
                var resp = await _unidadDeTrabajo.TReservacione.ModificarAsync(entidad);
                if (!resp.Success) return Result<ETReservacione>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETReservacione>(resp.Data);
            }
            catch (Exception ex)
            {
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

        public async Task<Result<ETReservacione>> RegistrarCheckInAsync(int reservacionId, string? codigoLlaveMagnetica = null)
        {
            Result<ETReservacione> resultado = new Result<ETReservacione>();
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
                if (habResp.Data == null)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETReservacione>.Fail("La habitación asociada a la reservación no existe.");
                }

                reserva.Estado = "EnCurso";
                reserva.FechaHoraCheckInReal = DateTime.Now;
                reserva.CodigoLlaveMagnetica = string.IsNullOrWhiteSpace(codigoLlaveMagnetica)
                    ? $"KEY-{reserva.HabitacionId}-{DateTime.Now:HHmmss}"
                    : codigoLlaveMagnetica;

                habResp.Data.EstadoOperativo = "Ocupada";

                await _unidadDeTrabajo.TReservacione.ModificarAsync(reserva);
                await _unidadDeTrabajo.THabitacione.ModificarAsync(habResp.Data);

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

        public async Task<Result<ETReservacione>> RegistrarCheckOutAsync(
            int reservacionId,
            bool inspeccionOk = true,
            decimal ajustesAutorizados = 0m,
            string? observacionesCheckOut = null)
        {
            Result<ETReservacione> resultado = new Result<ETReservacione>();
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

                reserva.FechaHoraCheckOutReal = DateTime.Now;
                reserva.InspeccionHabitacionOk = inspeccionOk;
                reserva.AjustesAutorizados = ajustesAutorizados;
                reserva.ObservacionesCheckOut = observacionesCheckOut;
                reserva.CostoTotal = reserva.SubtotalHospedaje + reserva.MontoIva + reserva.TotalConsumosRestaurante + reserva.TotalConsumosMinibarOtros + reserva.AjustesAutorizados;
                reserva.SaldoPendiente = Math.Max(0m, reserva.CostoTotal - reserva.TotalPagado);
                reserva.Estado = "Completada";

                habResp.Data.EstadoOperativo = "En Limpieza";

                await _unidadDeTrabajo.TReservacione.ModificarAsync(reserva);
                await _unidadDeTrabajo.THabitacione.ModificarAsync(habResp.Data);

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
