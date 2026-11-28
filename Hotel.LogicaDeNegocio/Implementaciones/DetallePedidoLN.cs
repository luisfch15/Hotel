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
    public class DetallePedidoLN : BaseLN<DetallePedidoLN>, IDetallePedidoLN
    {
        public DetallePedidoLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<DetallePedidoLN> logger) : base(unidadDeTrabajo, mapper, logger)
        {
        }

        public async Task<Result<ETDetallePedido>> BuscarAsync(ETDetallePedido obDatos)
        {
            Result<ETDetallePedido> resultado = new Result<ETDetallePedido>();
            try
            {
                var resp = await _unidadDeTrabajo.TDetallePedido.ObtenerEntidadAsync(d => d.Id == obDatos.Id);
                if (!resp.Success) return Result<ETDetallePedido>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETDetallePedido>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al buscar detalle de pedido: {Mensaje}", ex.Message);
                resultado.Error = "Error al buscar detalle de pedido : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<bool>> EliminarAsync(ETDetallePedido obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                var entidad = _mapper.Map<DetallePedido>(obDatos);
                var resp = await _unidadDeTrabajo.TDetallePedido.EliminarAsync(entidad);
                if (!resp.Success) return Result<bool>.Fail(resp.Error);
                resultado.Data = resp.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar detalle de pedido: {Mensaje}", ex.Message);
                resultado.Error = "Error al eliminar detalle de pedido : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<ETDetallePedido>> InsertarAsync(ETDetallePedido obDatos)
        {
            Result<ETDetallePedido> resultado = new Result<ETDetallePedido>();
            try
            {
                if (obDatos.Cantidad <= 0)
                    return Result<ETDetallePedido>.Fail("La cantidad del detalle de pedido debe ser mayor que cero.");

                obDatos.Subtotal = obDatos.Cantidad * obDatos.PrecioUnitario;
                var entidad = _mapper.Map<DetallePedido>(obDatos);
                var resp = await _unidadDeTrabajo.TDetallePedido.InsertarAsync(entidad);
                if (!resp.Success) return Result<ETDetallePedido>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETDetallePedido>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al insertar detalle de pedido: {Mensaje}", ex.Message);
                resultado.Error = "Error al insertar detalle de pedido : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETDetallePedido>>> ListarAsync()
        {
            Result<IEnumerable<ETDetallePedido>> resultado = new Result<IEnumerable<ETDetallePedido>>();
            try
            {
                var resp = await _unidadDeTrabajo.TDetallePedido.ListarAsync();
                if (!resp.Success) return Result<IEnumerable<ETDetallePedido>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETDetallePedido>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al listar detalles de pedido: {Mensaje}", ex.Message);
                resultado.Error = "Error al listar detalles de pedido : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<ETDetallePedido>> ModificarAsync(ETDetallePedido obDatos)
        {
            Result<ETDetallePedido> resultado = new Result<ETDetallePedido>();
            try
            {
                if (obDatos.Cantidad <= 0)
                    return Result<ETDetallePedido>.Fail("La cantidad debe ser mayor que cero.");

                obDatos.Subtotal = obDatos.Cantidad * obDatos.PrecioUnitario;
                var entidad = _mapper.Map<DetallePedido>(obDatos);
                var resp = await _unidadDeTrabajo.TDetallePedido.ModificarAsync(entidad);
                if (!resp.Success) return Result<ETDetallePedido>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETDetallePedido>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al modificar detalle de pedido: {Mensaje}", ex.Message);
                resultado.Error = "Error al modificar detalle de pedido : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETDetallePedido>>> ObtenerAsync(ETDetallePedido obDatos)
        {
            Result<IEnumerable<ETDetallePedido>> resultado = new Result<IEnumerable<ETDetallePedido>>();
            try
            {
                var resp = await _unidadDeTrabajo.TDetallePedido.BuscarAsync(d =>
                    (obDatos.Id == 0 || d.Id == obDatos.Id) &&
                    (obDatos.PedidoId == 0 || d.PedidoId == obDatos.PedidoId) &&
                    (obDatos.PlatilloId == 0 || d.PlatilloId == obDatos.PlatilloId)
                );
                if (!resp.Success) return Result<IEnumerable<ETDetallePedido>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETDetallePedido>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener detalles de pedido: {Mensaje}", ex.Message);
                resultado.Error = "Error al obtener detalles de pedido : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }
    }
}
