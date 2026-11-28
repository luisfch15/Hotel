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
    public class TiposHabitacionLN : BaseLN<TiposHabitacionLN>, ITiposHabitacionLN
    {
        public TiposHabitacionLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<TiposHabitacionLN> logger) : base(unidadDeTrabajo, mapper, logger)
        {
        }

        public async Task<Result<ETTiposHabitacion>> BuscarAsync(ETTiposHabitacion obDatos)
        {
            Result<ETTiposHabitacion> resultado = new Result<ETTiposHabitacion>();
            try
            {
                var resp = await _unidadDeTrabajo.TTiposHabitacion.ObtenerEntidadAsync(t => t.Id == obDatos.Id);
                if (!resp.Success) return Result<ETTiposHabitacion>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETTiposHabitacion>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al buscar tipo de habitación: {Mensaje}", ex.Message);
                resultado.Error = "Error al buscar tipo de habitación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<bool>> EliminarAsync(ETTiposHabitacion obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                var entidad = _mapper.Map<TiposHabitacion>(obDatos);
                var resp = await _unidadDeTrabajo.TTiposHabitacion.EliminarAsync(entidad);
                if (!resp.Success) return Result<bool>.Fail(resp.Error);
                resultado.Data = resp.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar tipo de habitación: {Mensaje}", ex.Message);
                resultado.Error = "Error al eliminar tipo de habitación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<ETTiposHabitacion>> InsertarAsync(ETTiposHabitacion obDatos)
        {
            Result<ETTiposHabitacion> resultado = new Result<ETTiposHabitacion>();
            try
            {
                if (string.IsNullOrWhiteSpace(obDatos.Nombre) || obDatos.PrecioBasePorNoche <= 0)
                    return Result<ETTiposHabitacion>.Fail("El nombre del tipo de habitación es obligatorio y el precio base debe ser mayor a cero.");

                var entidad = _mapper.Map<TiposHabitacion>(obDatos);
                var resp = await _unidadDeTrabajo.TTiposHabitacion.InsertarAsync(entidad);
                if (!resp.Success) return Result<ETTiposHabitacion>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETTiposHabitacion>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al insertar tipo de habitación: {Mensaje}", ex.Message);
                resultado.Error = "Error al insertar tipo de habitación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETTiposHabitacion>>> ListarAsync()
        {
            Result<IEnumerable<ETTiposHabitacion>> resultado = new Result<IEnumerable<ETTiposHabitacion>>();
            try
            {
                var resp = await _unidadDeTrabajo.TTiposHabitacion.ListarAsync();
                if (!resp.Success) return Result<IEnumerable<ETTiposHabitacion>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETTiposHabitacion>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al listar tipos de habitación: {Mensaje}", ex.Message);
                resultado.Error = "Error al listar tipos de habitación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<ETTiposHabitacion>> ModificarAsync(ETTiposHabitacion obDatos)
        {
            Result<ETTiposHabitacion> resultado = new Result<ETTiposHabitacion>();
            try
            {
                var entidad = _mapper.Map<TiposHabitacion>(obDatos);
                var resp = await _unidadDeTrabajo.TTiposHabitacion.ModificarAsync(entidad);
                if (!resp.Success) return Result<ETTiposHabitacion>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETTiposHabitacion>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al modificar tipo de habitación: {Mensaje}", ex.Message);
                resultado.Error = "Error al modificar tipo de habitación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETTiposHabitacion>>> ObtenerAsync(ETTiposHabitacion obDatos)
        {
            Result<IEnumerable<ETTiposHabitacion>> resultado = new Result<IEnumerable<ETTiposHabitacion>>();
            try
            {
                var resp = await _unidadDeTrabajo.TTiposHabitacion.BuscarAsync(t =>
                    (obDatos.Id == 0 || t.Id == obDatos.Id) &&
                    (string.IsNullOrEmpty(obDatos.Nombre) || t.Nombre.Contains(obDatos.Nombre))
                );
                if (!resp.Success) return Result<IEnumerable<ETTiposHabitacion>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETTiposHabitacion>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener tipos de habitación: {Mensaje}", ex.Message);
                resultado.Error = "Error al obtener tipos de habitación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }
    }
}
