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

        public async Task<Result<bool>> EliminarAsync(ETTemporada obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                var entidad = _mapper.Map<Temporada>(obDatos);
                var resp = await _unidadDeTrabajo.TTemporada.EliminarAsync(entidad);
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

        public async Task<Result<ETTemporada>> InsertarAsync(ETTemporada obDatos)
        {
            Result<ETTemporada> resultado = new Result<ETTemporada>();
            try
            {
                if (obDatos.FechaInicio > obDatos.FechaFin)
                    return Result<ETTemporada>.Fail("La fecha de inicio de la temporada no puede ser posterior a la fecha de fin.");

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

        public async Task<Result<ETTemporada>> ModificarAsync(ETTemporada obDatos)
        {
            Result<ETTemporada> resultado = new Result<ETTemporada>();
            try
            {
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
