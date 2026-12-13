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
    /// <summary>
    /// Gestiona las líneas de platillos de los pedidos de restaurante aplicando precios vigentes y restricciones por estado del pedido.
    /// </summary>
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

        /// <summary>
        /// Elimina una línea de pedido únicamente si el pedido no ha sido entregado ni cancelado.
        /// </summary>
        public async Task<Result<bool>> EliminarAsync(ETDetallePedido obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<bool>.Fail("Debe indicar un identificador de detalle de pedido válido.");

                var existente = await _unidadDeTrabajo.TDetallePedido.ObtenerEntidadAsync(d => d.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<bool>.Fail("El detalle de pedido no existe.");

                var pedResp = await _unidadDeTrabajo.TPedidosRestaurante.ObtenerEntidadAsync(p => p.Id == existente.Data.PedidoId);
                if (pedResp.Data != null &&
                    (string.Equals(pedResp.Data.EstadoPedido, "Entregado", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(pedResp.Data.EstadoPedido, "Cancelado", StringComparison.OrdinalIgnoreCase)))
                {
                    return Result<bool>.Fail($"No se pueden eliminar líneas de un pedido en estado '{pedResp.Data.EstadoPedido}'.");
                }

                var resp = await _unidadDeTrabajo.TDetallePedido.EliminarAsync(existente.Data);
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

        /// <summary>
        /// Agrega un platillo disponible a un pedido editable, tomando el precio vigente del catálogo para calcular el subtotal.
        /// </summary>
        public async Task<Result<ETDetallePedido>> InsertarAsync(ETDetallePedido obDatos)
        {
            Result<ETDetallePedido> resultado = new Result<ETDetallePedido>();
            try
            {
                if (obDatos.PedidoId <= 0 || obDatos.PlatilloId <= 0)
                    return Result<ETDetallePedido>.Fail("Debe indicar un pedido y un platillo válidos.");

                if (obDatos.Cantidad <= 0)
                    return Result<ETDetallePedido>.Fail("La cantidad del detalle de pedido debe ser mayor que cero.");

                if (obDatos.PrecioUnitario < 0)
                    return Result<ETDetallePedido>.Fail("El precio unitario no puede ser negativo.");

                if (!string.IsNullOrEmpty(obDatos.ComentariosPlatillo) && obDatos.ComentariosPlatillo.Length > 200)
                    return Result<ETDetallePedido>.Fail("Los comentarios del platillo no pueden exceder 200 caracteres.");

                var pedResp = await _unidadDeTrabajo.TPedidosRestaurante.ObtenerEntidadAsync(p => p.Id == obDatos.PedidoId);
                if (pedResp.Data == null)
                    return Result<ETDetallePedido>.Fail("El pedido asociado no existe.");

                if (string.Equals(pedResp.Data.EstadoPedido, "Entregado", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(pedResp.Data.EstadoPedido, "Cancelado", StringComparison.OrdinalIgnoreCase))
                {
                    return Result<ETDetallePedido>.Fail($"No se pueden agregar platillos a un pedido en estado '{pedResp.Data.EstadoPedido}'.");
                }

                var plaResp = await _unidadDeTrabajo.TPlatillo.ObtenerEntidadAsync(p => p.Id == obDatos.PlatilloId);
                if (plaResp.Data == null || !plaResp.Data.Activo || !plaResp.Data.Disponible)
                    return Result<ETDetallePedido>.Fail("El platillo seleccionado no existe o no está disponible.");

                obDatos.PrecioUnitario = plaResp.Data.Precio;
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

        /// <summary>
        /// Modifica una línea y recalcula su subtotal siempre que el pedido no esté entregado ni cancelado.
        /// </summary>
        public async Task<Result<ETDetallePedido>> ModificarAsync(ETDetallePedido obDatos)
        {
            Result<ETDetallePedido> resultado = new Result<ETDetallePedido>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<ETDetallePedido>.Fail("Debe indicar un identificador de detalle de pedido válido.");

                if (obDatos.Cantidad <= 0)
                    return Result<ETDetallePedido>.Fail("La cantidad debe ser mayor que cero.");

                if (obDatos.PrecioUnitario < 0)
                    return Result<ETDetallePedido>.Fail("El precio unitario no puede ser negativo.");

                if (!string.IsNullOrEmpty(obDatos.ComentariosPlatillo) && obDatos.ComentariosPlatillo.Length > 200)
                    return Result<ETDetallePedido>.Fail("Los comentarios del platillo no pueden exceder 200 caracteres.");

                var existente = await _unidadDeTrabajo.TDetallePedido.ObtenerEntidadAsync(d => d.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<ETDetallePedido>.Fail("El detalle de pedido que intenta modificar no existe.");

                var pedResp = await _unidadDeTrabajo.TPedidosRestaurante.ObtenerEntidadAsync(p => p.Id == existente.Data.PedidoId);
                if (pedResp.Data != null &&
                    (string.Equals(pedResp.Data.EstadoPedido, "Entregado", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(pedResp.Data.EstadoPedido, "Cancelado", StringComparison.OrdinalIgnoreCase)))
                {
                    return Result<ETDetallePedido>.Fail($"No se pueden modificar líneas de un pedido en estado '{pedResp.Data.EstadoPedido}'.");
                }

                obDatos.Subtotal = obDatos.Cantidad * obDatos.PrecioUnitario;
                _unidadDeTrabajo.DiscardChanges();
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
