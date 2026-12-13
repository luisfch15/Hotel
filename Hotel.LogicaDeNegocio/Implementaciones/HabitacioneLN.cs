using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.InterfazAD;
using Hotel.Dominio.InterfazLN;
using Hotel.Utilitario;

namespace Hotel.LogicaDeNegocio.Implementaciones
{
    /// <summary>
    /// Gestiona el catálogo de habitaciones, sus estados operativos y las consultas de disponibilidad y ordenamiento.
    /// </summary>
    public class HabitacioneLN : BaseLN<HabitacioneLN>, IHabitacioneLN
    {
        public HabitacioneLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<HabitacioneLN> logger) : base(unidadDeTrabajo, mapper, logger)
        {
        }

        public async Task<Result<ETHabitacione>> BuscarAsync(ETHabitacione obDatos)
        {
            Result<ETHabitacione> resultado = new Result<ETHabitacione>();
            try
            {
                var resp = await _unidadDeTrabajo.THabitacione.ObtenerEntidadAsync(h => h.Id == obDatos.Id);
                if (!resp.Success) return Result<ETHabitacione>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETHabitacione>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al buscar habitación: {Mensaje}", ex.Message);
                resultado.Error = "Error al buscar habitación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        private static readonly string[] EstadosOperativosValidos =
            { "Disponible", "Reservada", "Ocupada", "En Limpieza", "En Mantenimiento", "Bloqueada" };

        private static string? ValidarDatosHabitacion(ETHabitacione obDatos)
        {
            if (string.IsNullOrWhiteSpace(obDatos.Numero))
                return "El número de habitación es obligatorio.";

            obDatos.Numero = obDatos.Numero.Trim();
            if (obDatos.Numero.Length > 15)
                return "El número de habitación no puede exceder 15 caracteres.";

            if (obDatos.TipoHabitacionId <= 0)
                return "Debe seleccionar un tipo de habitación válido.";

            if (obDatos.Piso < 1)
                return "El piso de la habitación debe ser igual o mayor a 1.";

            if (string.IsNullOrWhiteSpace(obDatos.EstadoOperativo))
                obDatos.EstadoOperativo = "Disponible";
            else
                obDatos.EstadoOperativo = obDatos.EstadoOperativo.Trim();

            if (!EstadosOperativosValidos.Contains(obDatos.EstadoOperativo))
                return $"El estado operativo '{obDatos.EstadoOperativo}' no es válido.";

            if (!string.IsNullOrEmpty(obDatos.ListaAmenidades) && obDatos.ListaAmenidades.Length > 300)
                return "La lista de amenidades no puede exceder 300 caracteres.";

            if (!string.IsNullOrEmpty(obDatos.Observaciones) && obDatos.Observaciones.Length > 250)
                return "Las observaciones no pueden exceder 250 caracteres.";

            return null;
        }

        /// <summary>
        /// Elimina una habitación solo si no está ocupada o reservada y carece de historial de reservaciones.
        /// </summary>
        public async Task<Result<bool>> EliminarAsync(ETHabitacione obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<bool>.Fail("Debe indicar un identificador de habitación válido.");

                var existente = await _unidadDeTrabajo.THabitacione.ObtenerEntidadAsync(h => h.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<bool>.Fail("La habitación no existe.");

                if (string.Equals(existente.Data.EstadoOperativo, "Ocupada", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(existente.Data.EstadoOperativo, "Reservada", StringComparison.OrdinalIgnoreCase))
                {
                    return Result<bool>.Fail($"No se puede eliminar la habitación {existente.Data.Numero} mientras está '{existente.Data.EstadoOperativo}'.");
                }

                bool tieneReservas = await _unidadDeTrabajo.TReservacione.Consultar().AnyAsync(r => r.HabitacionId == obDatos.Id);
                if (tieneReservas)
                    return Result<bool>.Fail("No se puede eliminar esta habitación porque tiene historial de reservaciones. Puedes desactivarla o bloquearla.");

                var resp = await _unidadDeTrabajo.THabitacione.EliminarAsync(existente.Data);
                if (!resp.Success) return Result<bool>.Fail(resp.Error);
                resultado.Data = resp.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar habitación: {Mensaje}", ex.Message);
                resultado.Error = "Error al eliminar habitación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Registra una habitación validando sus datos, la vigencia del tipo de habitación y la unicidad de su número.
        /// </summary>
        public async Task<Result<ETHabitacione>> InsertarAsync(ETHabitacione obDatos)
        {
            Result<ETHabitacione> resultado = new Result<ETHabitacione>();
            try
            {
                var errorVal = ValidarDatosHabitacion(obDatos);
                if (errorVal != null)
                    return Result<ETHabitacione>.Fail(errorVal);

                var tipoResp = await _unidadDeTrabajo.TTiposHabitacion.ObtenerEntidadAsync(t => t.Id == obDatos.TipoHabitacionId);
                if (tipoResp.Data == null || !tipoResp.Data.Activo)
                    return Result<ETHabitacione>.Fail("El tipo de habitación seleccionado no existe o está inactivo.");

                bool existe = await _unidadDeTrabajo.THabitacione.Consultar().AnyAsync(h => h.Numero == obDatos.Numero);
                if (existe)
                    return Result<ETHabitacione>.Fail($"Ya existe una habitación con el número {obDatos.Numero}.");

                var entidad = _mapper.Map<Habitacione>(obDatos);
                var resp = await _unidadDeTrabajo.THabitacione.InsertarAsync(entidad);
                if (!resp.Success) return Result<ETHabitacione>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETHabitacione>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al insertar habitación: {Mensaje}", ex.Message);
                resultado.Error = "Error al insertar habitación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETHabitacione>>> ListarAsync()
        {
            Result<IEnumerable<ETHabitacione>> resultado = new Result<IEnumerable<ETHabitacione>>();
            try
            {
                var resp = await _unidadDeTrabajo.THabitacione.ListarAsync();
                if (!resp.Success) return Result<IEnumerable<ETHabitacione>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETHabitacione>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al listar habitaciones: {Mensaje}", ex.Message);
                resultado.Error = "Error al listar habitaciones : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Modifica una habitación impidiendo desactivarla o cambiar su estado operativo mientras tenga una estadía en curso.
        /// </summary>
        public async Task<Result<ETHabitacione>> ModificarAsync(ETHabitacione obDatos)
        {
            Result<ETHabitacione> resultado = new Result<ETHabitacione>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<ETHabitacione>.Fail("Debe indicar un identificador de habitación válido.");

                var errorVal = ValidarDatosHabitacion(obDatos);
                if (errorVal != null)
                    return Result<ETHabitacione>.Fail(errorVal);

                var existente = await _unidadDeTrabajo.THabitacione.ObtenerEntidadAsync(h => h.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<ETHabitacione>.Fail("La habitación que intenta modificar no existe.");

                bool tipoExiste = await _unidadDeTrabajo.TTiposHabitacion.Consultar().AnyAsync(t => t.Id == obDatos.TipoHabitacionId);
                if (!tipoExiste)
                    return Result<ETHabitacione>.Fail("El tipo de habitación seleccionado no existe.");

                bool numDup = await _unidadDeTrabajo.THabitacione.Consultar()
                    .AnyAsync(h => h.Id != obDatos.Id && h.Numero == obDatos.Numero);
                if (numDup)
                    return Result<ETHabitacione>.Fail($"Ya existe otra habitación con el número {obDatos.Numero}.");

                bool tieneEstadiaEnCurso = await _unidadDeTrabajo.TReservacione.Consultar()
                    .AnyAsync(r => r.HabitacionId == obDatos.Id && (r.Estado == "EnCurso" || r.Estado == "En Curso"));
                if (tieneEstadiaEnCurso &&
                    (!obDatos.Activo || !string.Equals(obDatos.EstadoOperativo, "Ocupada", StringComparison.OrdinalIgnoreCase)))
                {
                    return Result<ETHabitacione>.Fail("La habitación tiene una estadía en curso; realice primero el Check-Out antes de cambiar su estado o desactivarla.");
                }

                _unidadDeTrabajo.DiscardChanges();
                var entidad = _mapper.Map<Habitacione>(obDatos);
                var resp = await _unidadDeTrabajo.THabitacione.ModificarAsync(entidad);
                if (!resp.Success) return Result<ETHabitacione>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETHabitacione>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al modificar habitación: {Mensaje}", ex.Message);
                resultado.Error = "Error al modificar habitación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETHabitacione>>> ObtenerAsync(ETHabitacione obDatos)
        {
            Result<IEnumerable<ETHabitacione>> resultado = new Result<IEnumerable<ETHabitacione>>();
            try
            {
                var resp = await _unidadDeTrabajo.THabitacione.BuscarAsync(h =>
                    (obDatos.Id == 0 || h.Id == obDatos.Id) &&
                    (obDatos.TipoHabitacionId == 0 || h.TipoHabitacionId == obDatos.TipoHabitacionId) &&
                    (obDatos.Piso == 0 || h.Piso == obDatos.Piso) &&
                    (string.IsNullOrEmpty(obDatos.Numero) || h.Numero.Contains(obDatos.Numero)) &&
                    (string.IsNullOrEmpty(obDatos.EstadoOperativo) || h.EstadoOperativo.Contains(obDatos.EstadoOperativo))
                );
                if (!resp.Success) return Result<IEnumerable<ETHabitacione>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETHabitacione>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener habitaciones: {Mensaje}", ex.Message);
                resultado.Error = "Error al obtener habitaciones : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Consulta habitaciones activas con capacidad suficiente y sin traslape de reservaciones vigentes en el rango solicitado.
        /// </summary>
        public async Task<Result<IEnumerable<ETHabitacione>>> ConsultarDisponiblesAsync(
            DateTime fechaEntrada,
            DateTime fechaSalida,
            int cantidadHuespedes,
            int? tipoHabitacionId = null)
        {
            Result<IEnumerable<ETHabitacione>> resultado = new Result<IEnumerable<ETHabitacione>>();
            try
            {
                if (fechaEntrada.Date < DateTime.Today)
                    return Result<IEnumerable<ETHabitacione>>.Fail("No se permiten consultas ni reservaciones con fecha de entrada anterior al día de hoy.");

                if (fechaEntrada >= fechaSalida)
                    return Result<IEnumerable<ETHabitacione>>.Fail("La fecha de entrada debe ser anterior a la fecha de salida.");

                if (cantidadHuespedes <= 0)
                    cantidadHuespedes = 1;

                // Ejecutado directamente en SQL Server mediante IQueryable con regla [fechaEntrada, fechaSalida)
                // Permite habitaciones activas en estado 'Disponible' o 'Reservada' (el traslape de fechas se filtra abajo)
                var query = _unidadDeTrabajo.THabitacione
                    .Consultar(new List<string> { "TipoHabitacion", "Reservaciones" })
                    .Where(h =>
                        h.Activo &&
                        (h.EstadoOperativo == "Disponible" || h.EstadoOperativo == "Reservada") &&
                        (!tipoHabitacionId.HasValue || tipoHabitacionId == 0 || h.TipoHabitacionId == tipoHabitacionId.Value) &&
                        (h.TipoHabitacion.CapacidadAdultos + h.TipoHabitacion.CapacidadNinos) >= cantidadHuespedes &&
                        !h.Reservaciones.Any(r =>
                            r.Estado != "Cancelada" &&
                            r.Estado != "Completada" &&
                            fechaEntrada < r.FechaFin &&
                            fechaSalida > r.FechaInicio));

                var disponibles = await query.ToListAsync();
                resultado.Data = _mapper.Map<IEnumerable<ETHabitacione>>(disponibles);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al consultar disponibilidad de habitaciones: {Mensaje}", ex.Message);
                resultado.Error = "Error al consultar disponibilidad : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Lista las habitaciones activas ordenadas por tarifa base ascendente y capacidad total descendente.
        /// </summary>
        public async Task<Result<IEnumerable<ETHabitacione>>> OrdenarPorTarifaYCapacidadAsync()
        {
            Result<IEnumerable<ETHabitacione>> resultado = new Result<IEnumerable<ETHabitacione>>();
            try
            {
                var query = _unidadDeTrabajo.THabitacione
                    .Consultar(new List<string> { "TipoHabitacion" })
                    .Where(h => h.Activo)
                    .OrderBy(h => h.TipoHabitacion.PrecioBasePorNoche)
                    .ThenByDescending(h => h.TipoHabitacion.CapacidadAdultos + h.TipoHabitacion.CapacidadNinos);

                var lista = await query.ToListAsync();
                resultado.Data = _mapper.Map<IEnumerable<ETHabitacione>>(lista);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al ordenar habitaciones por tarifa y capacidad: {Mensaje}", ex.Message);
                resultado.Error = "Error al ordenar habitaciones : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }
    }
}
