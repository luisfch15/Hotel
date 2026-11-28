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
    public class DetalleFacturaLN : BaseLN<DetalleFacturaLN>, IDetalleFacturaLN
    {
        public DetalleFacturaLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<DetalleFacturaLN> logger) : base(unidadDeTrabajo, mapper, logger)
        {
        }

        public async Task<Result<ETDetalleFactura>> BuscarAsync(ETDetalleFactura obDatos)
        {
            Result<ETDetalleFactura> resultado = new Result<ETDetalleFactura>();
            try
            {
                var resp = await _unidadDeTrabajo.TDetalleFactura.ObtenerEntidadAsync(d => d.Id == obDatos.Id);
                if (!resp.Success) return Result<ETDetalleFactura>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETDetalleFactura>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al buscar detalle de factura: {Mensaje}", ex.Message);
                resultado.Error = "Error al buscar detalle de factura : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<bool>> EliminarAsync(ETDetalleFactura obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                var entidad = _mapper.Map<DetalleFactura>(obDatos);
                var resp = await _unidadDeTrabajo.TDetalleFactura.EliminarAsync(entidad);
                if (!resp.Success) return Result<bool>.Fail(resp.Error);
                resultado.Data = resp.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar detalle de factura: {Mensaje}", ex.Message);
                resultado.Error = "Error al eliminar detalle de factura : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<ETDetalleFactura>> InsertarAsync(ETDetalleFactura obDatos)
        {
            Result<ETDetalleFactura> resultado = new Result<ETDetalleFactura>();
            try
            {
                var entidad = _mapper.Map<DetalleFactura>(obDatos);
                var resp = await _unidadDeTrabajo.TDetalleFactura.InsertarAsync(entidad);
                if (!resp.Success) return Result<ETDetalleFactura>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETDetalleFactura>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al insertar detalle de factura: {Mensaje}", ex.Message);
                resultado.Error = "Error al insertar detalle de factura : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETDetalleFactura>>> ListarAsync()
        {
            Result<IEnumerable<ETDetalleFactura>> resultado = new Result<IEnumerable<ETDetalleFactura>>();
            try
            {
                var resp = await _unidadDeTrabajo.TDetalleFactura.ListarAsync();
                if (!resp.Success) return Result<IEnumerable<ETDetalleFactura>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETDetalleFactura>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al listar detalles de factura: {Mensaje}", ex.Message);
                resultado.Error = "Error al listar detalles de factura : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<ETDetalleFactura>> ModificarAsync(ETDetalleFactura obDatos)
        {
            Result<ETDetalleFactura> resultado = new Result<ETDetalleFactura>();
            try
            {
                var entidad = _mapper.Map<DetalleFactura>(obDatos);
                var resp = await _unidadDeTrabajo.TDetalleFactura.ModificarAsync(entidad);
                if (!resp.Success) return Result<ETDetalleFactura>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETDetalleFactura>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al modificar detalle de factura: {Mensaje}", ex.Message);
                resultado.Error = "Error al modificar detalle de factura : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETDetalleFactura>>> ObtenerAsync(ETDetalleFactura obDatos)
        {
            Result<IEnumerable<ETDetalleFactura>> resultado = new Result<IEnumerable<ETDetalleFactura>>();
            try
            {
                var resp = await _unidadDeTrabajo.TDetalleFactura.BuscarAsync(d =>
                    (obDatos.Id == 0 || d.Id == obDatos.Id) &&
                    (obDatos.FacturaId == 0 || d.FacturaId == obDatos.FacturaId) &&
                    (string.IsNullOrEmpty(obDatos.CategoriaServicio) || d.CategoriaServicio.Contains(obDatos.CategoriaServicio))
                );
                if (!resp.Success) return Result<IEnumerable<ETDetalleFactura>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETDetalleFactura>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener detalles de factura: {Mensaje}", ex.Message);
                resultado.Error = "Error al obtener detalles de factura : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }
    }
}
