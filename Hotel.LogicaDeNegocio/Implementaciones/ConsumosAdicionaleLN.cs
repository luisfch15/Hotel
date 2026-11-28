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

        public async Task<Result<bool>> EliminarAsync(ETConsumosAdicionale obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                var entidad = _mapper.Map<ConsumosAdicionale>(obDatos);
                var resp = await _unidadDeTrabajo.TConsumosAdicionale.EliminarAsync(entidad);
                if (!resp.Success) return Result<bool>.Fail(resp.Error);
                resultado.Data = resp.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar consumo adicional: {Mensaje}", ex.Message);
                resultado.Error = "Error al eliminar consumo adicional : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<ETConsumosAdicionale>> InsertarAsync(ETConsumosAdicionale obDatos)
        {
            Result<ETConsumosAdicionale> resultado = new Result<ETConsumosAdicionale>();
            try
            {
                if (obDatos.Cantidad <= 0 || obDatos.PrecioUnitario < 0)
                    return Result<ETConsumosAdicionale>.Fail("La cantidad debe ser mayor a cero y el precio no puede ser negativo.");

                obDatos.Subtotal = obDatos.Cantidad * obDatos.PrecioUnitario;
                if (obDatos.FechaRegistro == default)
                    obDatos.FechaRegistro = DateTime.Now;

                var entidad = _mapper.Map<ConsumosAdicionale>(obDatos);
                var resp = await _unidadDeTrabajo.TConsumosAdicionale.InsertarAsync(entidad);
                if (!resp.Success) return Result<ETConsumosAdicionale>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETConsumosAdicionale>(resp.Data);
            }
            catch (Exception ex)
            {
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

        public async Task<Result<ETConsumosAdicionale>> ModificarAsync(ETConsumosAdicionale obDatos)
        {
            Result<ETConsumosAdicionale> resultado = new Result<ETConsumosAdicionale>();
            try
            {
                obDatos.Subtotal = obDatos.Cantidad * obDatos.PrecioUnitario;
                var entidad = _mapper.Map<ConsumosAdicionale>(obDatos);
                var resp = await _unidadDeTrabajo.TConsumosAdicionale.ModificarAsync(entidad);
                if (!resp.Success) return Result<ETConsumosAdicionale>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETConsumosAdicionale>(resp.Data);
            }
            catch (Exception ex)
            {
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
