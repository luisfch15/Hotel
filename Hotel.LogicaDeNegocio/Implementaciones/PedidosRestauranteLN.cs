using AutoMapper;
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
    public class PedidosRestauranteLN : BaseLN<PedidosRestauranteLN>, IPedidosRestauranteLN
    {
        public PedidosRestauranteLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<PedidosRestauranteLN> logger) : base(unidadDeTrabajo, mapper, logger)
        {
        }

        public async Task<Result<ETPedidosRestaurante>> BuscarAsync(ETPedidosRestaurante obDatos)
        {
            Result<ETPedidosRestaurante> resultado = new Result<ETPedidosRestaurante>();
            try
            {
                var resp = await _unidadDeTrabajo.TPedidosRestaurante.ObtenerEntidadAsync(
                    p => p.Id == obDatos.Id,
                    new List<string> { "DetallePedidos" });
                if (!resp.Success) return Result<ETPedidosRestaurante>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETPedidosRestaurante>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al buscar pedido de restaurante: {Mensaje}", ex.Message);
                resultado.Error = "Error al buscar pedido de restaurante : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<bool>> EliminarAsync(ETPedidosRestaurante obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                var existente = await _unidadDeTrabajo.TPedidosRestaurante.ObtenerEntidadAsync(p => p.Id == obDatos.Id);
                if (existente.Data != null &&
                    !string.Equals(existente.Data.EstadoPedido, "Recibido", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(existente.Data.EstadoPedido, "Pendiente", StringComparison.OrdinalIgnoreCase))
                {
                    return Result<bool>.Fail("Solo se pueden cancelar o eliminar pedidos que estén en estado 'Recibido' o 'Pendiente'.");
                }

                var entidad = _mapper.Map<PedidosRestaurante>(obDatos);
                var resp = await _unidadDeTrabajo.TPedidosRestaurante.EliminarAsync(entidad);
                if (!resp.Success) return Result<bool>.Fail(resp.Error);
                resultado.Data = resp.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar pedido de restaurante: {Mensaje}", ex.Message);
                resultado.Error = "Error al eliminar pedido de restaurante : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<ETPedidosRestaurante>> InsertarAsync(ETPedidosRestaurante obDatos)
        {
            Result<ETPedidosRestaurante> resultado = new Result<ETPedidosRestaurante>();
            _unidadDeTrabajo.EmpezarTransaccion();
            try
            {
                var reservaResp = await _unidadDeTrabajo.TReservacione.ObtenerEntidadAsync(r => r.Id == obDatos.ReservacionId);
                if (reservaResp.Data == null)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETPedidosRestaurante>.Fail("La reservación asociada al pedido no existe.");
                }

                var reserva = reservaResp.Data;
                if (obDatos.CargadoAfolio &&
                    !string.Equals(reserva.Estado, "EnCurso", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(reserva.Estado, "En Curso", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(reserva.Estado, "Confirmada", StringComparison.OrdinalIgnoreCase))
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETPedidosRestaurante>.Fail("Para cargar consumos al folio la reservación debe estar activa ('EnCurso' o 'Confirmada').");
                }

                if (obDatos.DetallePedidos != null && obDatos.DetallePedidos.Count > 0)
                {
                    decimal subtotal = 0m;
                    foreach (var det in obDatos.DetallePedidos)
                    {
                        if (det.Cantidad <= 0)
                        {
                            _unidadDeTrabajo.RollBack();
                            return Result<ETPedidosRestaurante>.Fail("Todas las cantidades de platillos deben ser mayores que cero.");
                        }

                        var platilloResp = await _unidadDeTrabajo.TPlatillo.ObtenerEntidadAsync(pl => pl.Id == det.PlatilloId);
                        if (platilloResp.Data == null || !platilloResp.Data.Activo || !platilloResp.Data.Disponible)
                        {
                            _unidadDeTrabajo.RollBack();
                            return Result<ETPedidosRestaurante>.Fail($"El platillo con ID {det.PlatilloId} no existe o no se encuentra disponible.");
                        }

                        if (det.PrecioUnitario <= 0)
                            det.PrecioUnitario = platilloResp.Data.Precio;

                        det.Subtotal = det.Cantidad * det.PrecioUnitario;
                        subtotal += det.Subtotal;
                    }
                    obDatos.Subtotal = subtotal;
                    obDatos.Total = obDatos.Subtotal + obDatos.RecargoRoomService;
                }
                else
                {
                    obDatos.Total = obDatos.Subtotal + obDatos.RecargoRoomService;
                }

                if (string.IsNullOrWhiteSpace(obDatos.CodigoPedido))
                    obDatos.CodigoPedido = $"PED-{DateTime.Now:yyyyMMddHHmmss}";

                if (obDatos.FechaPedido == default)
                    obDatos.FechaPedido = DateTime.Now;

                if (obDatos.FechaHoraDeseada == default)
                    obDatos.FechaHoraDeseada = DateTime.Now.AddMinutes(30);

                if (string.IsNullOrWhiteSpace(obDatos.EstadoPedido))
                    obDatos.EstadoPedido = "Recibido";

                if (string.IsNullOrWhiteSpace(obDatos.ModalidadPedido))
                    obDatos.ModalidadPedido = obDatos.EsRoomService ? "Room Service" : "Salón";

                if (obDatos.CantidadComensales <= 0)
                    obDatos.CantidadComensales = 1;

                var entidad = _mapper.Map<PedidosRestaurante>(obDatos);
                var resp = await _unidadDeTrabajo.TPedidosRestaurante.InsertarAsync(entidad);
                if (!resp.Success)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETPedidosRestaurante>.Fail(resp.Error);
                }

                if (entidad.CargadoAfolio)
                {
                    reserva.TotalConsumosRestaurante += entidad.Total;
                    reserva.CostoTotal += entidad.Total;
                    reserva.SaldoPendiente = Math.Max(0m, reserva.CostoTotal - reserva.TotalPagado);
                    await _unidadDeTrabajo.TReservacione.ModificarAsync(reserva);
                }

                _unidadDeTrabajo.CompletarTran();
                resultado.Data = _mapper.Map<ETPedidosRestaurante>(resp.Data);
            }
            catch (Exception ex)
            {
                _unidadDeTrabajo.RollBack();
                _logger.LogError("Error al insertar pedido de restaurante: {Mensaje}", ex.Message);
                resultado.Error = "Error al insertar pedido de restaurante : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETPedidosRestaurante>>> ListarAsync()
        {
            Result<IEnumerable<ETPedidosRestaurante>> resultado = new Result<IEnumerable<ETPedidosRestaurante>>();
            try
            {
                var resp = await _unidadDeTrabajo.TPedidosRestaurante.ListarAsync(new List<string> { "DetallePedidos" });
                if (!resp.Success) return Result<IEnumerable<ETPedidosRestaurante>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETPedidosRestaurante>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al listar pedidos de restaurante: {Mensaje}", ex.Message);
                resultado.Error = "Error al listar pedidos de restaurante : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<ETPedidosRestaurante>> ModificarAsync(ETPedidosRestaurante obDatos)
        {
            Result<ETPedidosRestaurante> resultado = new Result<ETPedidosRestaurante>();
            try
            {
                var existente = await _unidadDeTrabajo.TPedidosRestaurante.ObtenerEntidadAsync(p => p.Id == obDatos.Id);
                if (existente.Data != null &&
                    string.Equals(existente.Data.EstadoPedido, "Entregado", StringComparison.OrdinalIgnoreCase))
                {
                    return Result<ETPedidosRestaurante>.Fail("No se puede modificar un pedido que ya fue entregado.");
                }

                _unidadDeTrabajo.DiscardChanges();
                var entidad = _mapper.Map<PedidosRestaurante>(obDatos);
                var resp = await _unidadDeTrabajo.TPedidosRestaurante.ModificarAsync(entidad);
                if (!resp.Success) return Result<ETPedidosRestaurante>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETPedidosRestaurante>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al modificar pedido de restaurante: {Mensaje}", ex.Message);
                resultado.Error = "Error al modificar pedido de restaurante : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETPedidosRestaurante>>> ObtenerAsync(ETPedidosRestaurante obDatos)
        {
            Result<IEnumerable<ETPedidosRestaurante>> resultado = new Result<IEnumerable<ETPedidosRestaurante>>();
            try
            {
                var resp = await _unidadDeTrabajo.TPedidosRestaurante.BuscarAsync(p =>
                    (obDatos.Id == 0 || p.Id == obDatos.Id) &&
                    (obDatos.ReservacionId == 0 || p.ReservacionId == obDatos.ReservacionId) &&
                    (string.IsNullOrEmpty(obDatos.CodigoPedido) || p.CodigoPedido.Contains(obDatos.CodigoPedido)) &&
                    (string.IsNullOrEmpty(obDatos.EstadoPedido) || p.EstadoPedido.Contains(obDatos.EstadoPedido)),
                    new List<string> { "DetallePedidos" }
                );
                if (!resp.Success) return Result<IEnumerable<ETPedidosRestaurante>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETPedidosRestaurante>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener pedidos de restaurante: {Mensaje}", ex.Message);
                resultado.Error = "Error al obtener pedidos de restaurante : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<ETPedidosRestaurante>> CambiarEstadoPedidoAsync(int pedidoId, string nuevoEstado)
        {
            Result<ETPedidosRestaurante> resultado = new Result<ETPedidosRestaurante>();
            try
            {
                var resp = await _unidadDeTrabajo.TPedidosRestaurante.ObtenerEntidadAsync(p => p.Id == pedidoId);
                if (resp.Data == null)
                    return Result<ETPedidosRestaurante>.Fail("El pedido no existe.");

                var pedido = resp.Data;
                if (string.Equals(nuevoEstado, "Cancelado", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(pedido.EstadoPedido, "Recibido", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(pedido.EstadoPedido, "Pendiente", StringComparison.OrdinalIgnoreCase))
                {
                    return Result<ETPedidosRestaurante>.Fail("Solo se puede cancelar un pedido mientras está en estado 'Recibido' o 'Pendiente'.");
                }

                if (string.Equals(pedido.EstadoPedido, "Entregado", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(pedido.EstadoPedido, "Cancelado", StringComparison.OrdinalIgnoreCase))
                {
                    return Result<ETPedidosRestaurante>.Fail($"El pedido ya se encuentra en estado final '{pedido.EstadoPedido}'.");
                }

                pedido.EstadoPedido = nuevoEstado;
                var modResp = await _unidadDeTrabajo.TPedidosRestaurante.ModificarAsync(pedido);
                if (!modResp.Success) return Result<ETPedidosRestaurante>.Fail(modResp.Error);
                resultado.Data = _mapper.Map<ETPedidosRestaurante>(modResp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al cambiar estado de pedido: {Mensaje}", ex.Message);
                resultado.Error = "Error al cambiar estado de pedido : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }
    }
}
