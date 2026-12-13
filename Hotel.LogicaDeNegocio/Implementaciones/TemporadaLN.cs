using AutoMapper;
using Microsoft.EntityFrameworkCore;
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
    /// Gestiona las temporadas tarifarias, sus factores multiplicadores y la prevención de traslapes entre temporadas activas.
    /// </summary>
    public class TemporadaLN : BaseLN<TemporadaLN>, ITemporadaLN
    {
        public TemporadaLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<TemporadaLN> logger) : base(unidadDeTrabajo, mapper, logger)
        {
        }

        public async Task<Result<ETTemporada>> BuscarAsync(ETTemporada obDatos)
        {
            Result<ETTemporada> resultado = new Result<ETTemporada>();
            try
            {
                var resp = await _unidadDeTrabajo.TTemporada.ObtenerEntidadAsync(t => t.Id == obDatos.Id);
                if (!resp.Success) return Result<ETTemporada>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETTemporada>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al buscar temporada: {Mensaje}", ex.Message);
                resultado.Error = "Error al buscar temporada : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        private static string? ValidarDatosTemporada(ETTemporada obDatos)
        {
            if (string.IsNullOrWhiteSpace(obDatos.Nombre))
                return "El nombre de la temporada es obligatorio.";

            obDatos.Nombre = obDatos.Nombre.Trim();
            obDatos.Descripcion = string.IsNullOrWhiteSpace(obDatos.Descripcion) ? null : obDatos.Descripcion.Trim();

            if (obDatos.Nombre.Length > 80)
                return "El nombre de la temporada no puede exceder 80 caracteres.";

            if (obDatos.Descripcion != null && obDatos.Descripcion.Length > 200)
                return "La descripción de la temporada no puede exceder 200 caracteres.";

            if (obDatos.FechaInicio == default || obDatos.FechaFin == default)
                return "Debe indicar fechas de inicio y fin válidas para la temporada.";

            if (obDatos.FechaInicio >= obDatos.FechaFin)
                return "La fecha de inicio de la temporada debe ser anterior a la fecha de fin.";

            if (obDatos.FactorMultiplicador <= 0m || obDatos.FactorMultiplicador >= 100m)
                return "El factor multiplicador debe ser mayor que 0 y menor que 100.";

            if (obDatos.SobretasaFinDeSemana < 0m || obDatos.SobretasaFinDeSemana > 100m)
                return "La sobretasa de fin de semana debe estar entre 0% y 100%.";

            return null;
        }

        /// <summary>
        /// Elimina una temporada únicamente si no tiene reservaciones asociadas.
        /// </summary>
        public async Task<Result<bool>> EliminarAsync(ETTemporada obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<bool>.Fail("Debe indicar un identificador de temporada válido.");

                var existente = await _unidadDeTrabajo.TTemporada.ObtenerEntidadAsync(t => t.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<bool>.Fail("La temporada no existe.");

                bool tieneReservas = await _unidadDeTrabajo.TReservacione.Consultar()
                    .AnyAsync(r => r.TemporadaId == obDatos.Id);
                if (tieneReservas)
                    return Result<bool>.Fail("No se puede eliminar esta temporada porque tiene reservaciones asociadas. Puedes desactivarla.");

                var resp = await _unidadDeTrabajo.TTemporada.EliminarAsync(existente.Data);
                if (!resp.Success) return Result<bool>.Fail(resp.Error);
                resultado.Data = resp.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar temporada: {Mensaje}", ex.Message);
                resultado.Error = "Error al eliminar temporada : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Registra una temporada validando rango de fechas, factor multiplicador y ausencia de traslape con otras temporadas activas.
        /// </summary>
        public async Task<Result<ETTemporada>> InsertarAsync(ETTemporada obDatos)
        {
            Result<ETTemporada> resultado = new Result<ETTemporada>();
            try
            {
                var errorVal = ValidarDatosTemporada(obDatos);
                if (errorVal != null)
                    return Result<ETTemporada>.Fail(errorVal);

                if (obDatos.Activo)
                {
                    bool traslape = await _unidadDeTrabajo.TTemporada.Consultar()
                        .AnyAsync(t => t.Activo && obDatos.FechaInicio <= t.FechaFin && obDatos.FechaFin >= t.FechaInicio);
                    if (traslape)
                        return Result<ETTemporada>.Fail("El rango de fechas se traslapa con otra temporada activa.");
                }

                var entidad = _mapper.Map<Temporada>(obDatos);
                var resp = await _unidadDeTrabajo.TTemporada.InsertarAsync(entidad);
                if (!resp.Success) return Result<ETTemporada>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETTemporada>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al insertar temporada: {Mensaje}", ex.Message);
                resultado.Error = "Error al insertar temporada : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETTemporada>>> ListarAsync()
        {
            Result<IEnumerable<ETTemporada>> resultado = new Result<IEnumerable<ETTemporada>>();
            try
            {
                var resp = await _unidadDeTrabajo.TTemporada.ListarAsync();
                if (!resp.Success) return Result<IEnumerable<ETTemporada>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETTemporada>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al listar temporadas: {Mensaje}", ex.Message);
                resultado.Error = "Error al listar temporadas : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Actualiza una temporada validando sus parámetros y evitando traslapes de fechas con otras temporadas activas.
        /// </summary>
        public async Task<Result<ETTemporada>> ModificarAsync(ETTemporada obDatos)
        {
            Result<ETTemporada> resultado = new Result<ETTemporada>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<ETTemporada>.Fail("Debe indicar un identificador de temporada válido.");

                var errorVal = ValidarDatosTemporada(obDatos);
                if (errorVal != null)
                    return Result<ETTemporada>.Fail(errorVal);

                var existente = await _unidadDeTrabajo.TTemporada.ObtenerEntidadAsync(t => t.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<ETTemporada>.Fail("La temporada que intenta modificar no existe.");

                if (obDatos.Activo)
                {
                    bool traslape = await _unidadDeTrabajo.TTemporada.Consultar()
                        .AnyAsync(t => t.Id != obDatos.Id && t.Activo && obDatos.FechaInicio <= t.FechaFin && obDatos.FechaFin >= t.FechaInicio);
                    if (traslape)
                        return Result<ETTemporada>.Fail("El rango de fechas se traslapa con otra temporada activa.");
                }

                _unidadDeTrabajo.DiscardChanges();
                var entidad = _mapper.Map<Temporada>(obDatos);
                var resp = await _unidadDeTrabajo.TTemporada.ModificarAsync(entidad);
                if (!resp.Success) return Result<ETTemporada>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETTemporada>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al modificar temporada: {Mensaje}", ex.Message);
                resultado.Error = "Error al modificar temporada : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETTemporada>>> ObtenerAsync(ETTemporada obDatos)
        {
            Result<IEnumerable<ETTemporada>> resultado = new Result<IEnumerable<ETTemporada>>();
            try
            {
                var resp = await _unidadDeTrabajo.TTemporada.BuscarAsync(t =>
                    (obDatos.Id == 0 || t.Id == obDatos.Id) &&
                    (string.IsNullOrEmpty(obDatos.Nombre) || t.Nombre.Contains(obDatos.Nombre))
                );
                if (!resp.Success) return Result<IEnumerable<ETTemporada>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETTemporada>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener temporadas: {Mensaje}", ex.Message);
                resultado.Error = "Error al obtener temporadas : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }
    }
}
