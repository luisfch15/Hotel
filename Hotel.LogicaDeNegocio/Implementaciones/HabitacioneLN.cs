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

        public async Task<Result<bool>> EliminarAsync(ETHabitacione obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                var entidad = _mapper.Map<Habitacione>(obDatos);
                var resp = await _unidadDeTrabajo.THabitacione.EliminarAsync(entidad);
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

        public async Task<Result<ETHabitacione>> InsertarAsync(ETHabitacione obDatos)
        {
            Result<ETHabitacione> resultado = new Result<ETHabitacione>();
            try
            {
                if (string.IsNullOrWhiteSpace(obDatos.Numero))
                    return Result<ETHabitacione>.Fail("El número de habitación es obligatorio.");

                var existe = await _unidadDeTrabajo.THabitacione.ObtenerEntidadAsync(h => h.Numero == obDatos.Numero);
                if (existe.Data != null)
                    return Result<ETHabitacione>.Fail($"Ya existe una habitación con el número {obDatos.Numero}.");

                if (string.IsNullOrWhiteSpace(obDatos.EstadoOperativo))
                    obDatos.EstadoOperativo = "Disponible";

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

        public async Task<Result<ETHabitacione>> ModificarAsync(ETHabitacione obDatos)
        {
            Result<ETHabitacione> resultado = new Result<ETHabitacione>();
            try
            {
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

        public async Task<Result<IEnumerable<ETHabitacione>>> ConsultarDisponiblesAsync(
            DateTime fechaEntrada,
            DateTime fechaSalida,
            int cantidadHuespedes,
            int? tipoHabitacionId = null)
        {
            Result<IEnumerable<ETHabitacione>> resultado = new Result<IEnumerable<ETHabitacione>>();
            try
            {
                if (fechaEntrada >= fechaSalida)
                    return Result<IEnumerable<ETHabitacione>>.Fail("La fecha de entrada debe ser anterior a la fecha de salida.");

                if (cantidadHuespedes <= 0)
                    cantidadHuespedes = 1;

                // Ejecutado directamente en SQL Server mediante IQueryable con regla [fechaEntrada, fechaSalida)
                var query = _unidadDeTrabajo.THabitacione
                    .Consultar(new List<string> { "TipoHabitacion", "Reservaciones" })
                    .Where(h =>
                        h.Activo &&
                        h.EstadoOperativo != "En Mantenimiento" &&
                        h.EstadoOperativo != "Bloqueada" &&
                        h.EstadoOperativo != "Fuera de Servicio" &&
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
