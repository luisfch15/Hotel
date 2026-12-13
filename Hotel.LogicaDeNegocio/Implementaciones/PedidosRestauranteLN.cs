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
    /// Gestiona los pedidos de restaurante y Room Service, su cargo al folio de la reservación y el flujo de estados de cocina.
    /// </summary>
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

        /// <summary>
        /// Permite eliminar físicamente solo pedidos en estado inicial sin platillos ni cargo aplicado al folio.
        /// </summary>
        public async Task<Result<bool>> EliminarAsync(ETPedidosRestaurante obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<bool>.Fail("Debe indicar un identificador de pedido válido.");

                var existente = await _unidadDeTrabajo.TPedidosRestaurante.ObtenerEntidadAsync(
                    p => p.Id == obDatos.Id,
                    new List<string> { "DetallePedidos" });
                if (existente.Data == null)
                    return Result<bool>.Fail("El pedido no existe.");

                if (!string.Equals(existente.Data.EstadoPedido, "Recibido", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(existente.Data.EstadoPedido, "Pendiente", StringComparison.OrdinalIgnoreCase))
                {
                    return Result<bool>.Fail("Solo se pueden eliminar pedidos que estén en estado 'Recibido' o 'Pendiente'.");
                }

                if (existente.Data.DetallePedidos.Count > 0 || existente.Data.CargadoAfolio)
                    return Result<bool>.Fail("El pedido ya tiene platillos o cargo al folio registrado; utiliza la opción 'Cancelar' para revertirlo de forma segura.");

                var resp = await _unidadDeTrabajo.TPedidosRestaurante.EliminarAsync(existente.Data);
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

        /// <summary>
        /// Crea un pedido en transacción usando los precios vigentes del catálogo, genera su código único y suma el total al folio de la reservación si corresponde.
        /// </summary>
        public async Task<Result<ETPedidosRestaurante>> InsertarAsync(ETPedidosRestaurante obDatos)
        {
            Result<ETPedidosRestaurante> resultado = new Result<ETPedidosRestaurante>();

            if (obDatos.DetallePedidos == null || obDatos.DetallePedidos.Count == 0)
                return Result<ETPedidosRestaurante>.Fail("Debe incluir al menos un platillo en el pedido.");

            if (obDatos.RecargoRoomService < 0)
                return Result<ETPedidosRestaurante>.Fail("El recargo de Room Service no puede ser negativo.");

            if (obDatos.CantidadComensales <= 0)
                return Result<ETPedidosRestaurante>.Fail("La cantidad de comensales debe ser mayor que cero.");

            if (!obDatos.EsRoomService && obDatos.NumeroMesa.HasValue && obDatos.NumeroMesa.Value <= 0)
                return Result<ETPedidosRestaurante>.Fail("El número de mesa debe ser mayor que cero.");

            if (!string.IsNullOrEmpty(obDatos.InstruccionesEspeciales) && obDatos.InstruccionesEspeciales.Length > 300)
                return Result<ETPedidosRestaurante>.Fail("Las instrucciones especiales no pueden exceder 300 caracteres.");

            if (!string.IsNullOrEmpty(obDatos.CodigoPedido) && obDatos.CodigoPedido.Length > 30)
                return Result<ETPedidosRestaurante>.Fail("El código de pedido no puede exceder 30 caracteres.");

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
                if (string.Equals(reserva.Estado, "Cancelada", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(reserva.Estado, "Completada", StringComparison.OrdinalIgnoreCase))
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETPedidosRestaurante>.Fail($"No se pueden registrar pedidos sobre una reservación en estado '{reserva.Estado}'.");
                }

                if (obDatos.CargadoAfolio &&
                    !string.Equals(reserva.Estado, "EnCurso", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(reserva.Estado, "En Curso", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(reserva.Estado, "Confirmada", StringComparison.OrdinalIgnoreCase))
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETPedidosRestaurante>.Fail("Para cargar consumos al folio la reservación debe estar activa ('EnCurso' o 'Confirmada').");
                }

                decimal subtotal = 0m;
                foreach (var det in obDatos.DetallePedidos)
                {
                    if (det.Cantidad <= 0)
                    {
                        _unidadDeTrabajo.RollBack();
                        return Result<ETPedidosRestaurante>.Fail("Todas las cantidades de platillos deben ser mayores que cero.");
                    }

                    if (!string.IsNullOrEmpty(det.ComentariosPlatillo) && det.ComentariosPlatillo.Length > 200)
                    {
                        _unidadDeTrabajo.RollBack();
                        return Result<ETPedidosRestaurante>.Fail("Las notas por platillo no pueden exceder 200 caracteres.");
                    }

                    var platilloResp = await _unidadDeTrabajo.TPlatillo.ObtenerEntidadAsync(pl => pl.Id == det.PlatilloId);
                    if (platilloResp.Data == null || !platilloResp.Data.Activo || !platilloResp.Data.Disponible)
                    {
                        _unidadDeTrabajo.RollBack();
                        return Result<ETPedidosRestaurante>.Fail($"El platillo con ID {det.PlatilloId} no existe o no se encuentra disponible.");
                    }

                    // Siempre usar el precio vigente del catálogo del servidor
                    det.PrecioUnitario = platilloResp.Data.Precio;
                    det.Subtotal = det.Cantidad * det.PrecioUnitario;
                    subtotal += det.Subtotal;
                }

                obDatos.Subtotal = subtotal;
                obDatos.Total = obDatos.Subtotal + obDatos.RecargoRoomService;

                if (string.IsNullOrWhiteSpace(obDatos.CodigoPedido))
                {
                    string codGen;
                    do
                    {
                        codGen = $"PED-{DateTime.Now:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}";
                    } while (await _unidadDeTrabajo.TPedidosRestaurante.Consultar().AnyAsync(p => p.CodigoPedido == codGen));
                    obDatos.CodigoPedido = codGen;
                }
                else
                {
                    obDatos.CodigoPedido = obDatos.CodigoPedido.Trim();
                    bool dupCod = await _unidadDeTrabajo.TPedidosRestaurante.Consultar().AnyAsync(p => p.CodigoPedido == obDatos.CodigoPedido);
                    if (dupCod)
                    {
                        _unidadDeTrabajo.RollBack();
                        return Result<ETPedidosRestaurante>.Fail($"Ya existe un pedido con el código '{obDatos.CodigoPedido}'.");
                    }
                }

                if (obDatos.FechaPedido == default)
                    obDatos.FechaPedido = DateTime.Now;

                if (obDatos.FechaHoraDeseada == default)
                    obDatos.FechaHoraDeseada = DateTime.Now.AddMinutes(30);

                // Todo pedido nuevo nace en estado 'Recibido'
                obDatos.EstadoPedido = "Recibido";

                if (string.IsNullOrWhiteSpace(obDatos.ModalidadPedido))
                    obDatos.ModalidadPedido = obDatos.EsRoomService ? "Room Service" : "Salón";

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
                    var modRes = await _unidadDeTrabajo.TReservacione.ModificarAsync(reserva);
                    if (!modRes.Success)
                    {
                        _unidadDeTrabajo.RollBack();
                        return Result<ETPedidosRestaurante>.Fail(modRes.Error);
                    }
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

        /// <summary>
        /// Actualiza un pedido editable (no entregado ni cancelado) validando montos y unicidad del código.
        /// </summary>
        public async Task<Result<ETPedidosRestaurante>> ModificarAsync(ETPedidosRestaurante obDatos)
        {
            Result<ETPedidosRestaurante> resultado = new Result<ETPedidosRestaurante>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<ETPedidosRestaurante>.Fail("Debe indicar un identificador de pedido válido.");

                var existente = await _unidadDeTrabajo.TPedidosRestaurante.ObtenerEntidadAsync(p => p.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<ETPedidosRestaurante>.Fail("El pedido que intenta modificar no existe.");

                if (string.Equals(existente.Data.EstadoPedido, "Entregado", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(existente.Data.EstadoPedido, "Cancelado", StringComparison.OrdinalIgnoreCase))
                {
                    return Result<ETPedidosRestaurante>.Fail($"No se puede modificar un pedido en estado '{existente.Data.EstadoPedido}'.");
                }

                if (obDatos.Subtotal < 0 || obDatos.RecargoRoomService < 0 || obDatos.Total < 0)
                    return Result<ETPedidosRestaurante>.Fail("Los montos del pedido no pueden ser negativos.");

                if (!string.IsNullOrEmpty(obDatos.InstruccionesEspeciales) && obDatos.InstruccionesEspeciales.Length > 300)
                    return Result<ETPedidosRestaurante>.Fail("Las instrucciones especiales no pueden exceder 300 caracteres.");

                if (!string.IsNullOrWhiteSpace(obDatos.CodigoPedido))
                {
                    obDatos.CodigoPedido = obDatos.CodigoPedido.Trim();
                    bool dupCod = await _unidadDeTrabajo.TPedidosRestaurante.Consultar()
                        .AnyAsync(p => p.Id != obDatos.Id && p.CodigoPedido == obDatos.CodigoPedido);
                    if (dupCod)
                        return Result<ETPedidosRestaurante>.Fail($"Ya existe otro pedido con el código '{obDatos.CodigoPedido}'.");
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

        /// <summary>
        /// Transiciona el estado del pedido en transacción impidiendo retrocesos o cancelaciones tardías, y revierte el cargo al folio al cancelar.
        /// </summary>
        public async Task<Result<ETPedidosRestaurante>> CambiarEstadoPedidoAsync(int pedidoId, string nuevoEstado)
        {
            Result<ETPedidosRestaurante> resultado = new Result<ETPedidosRestaurante>();
            if (string.IsNullOrWhiteSpace(nuevoEstado))
                return Result<ETPedidosRestaurante>.Fail("Debe indicar el nuevo estado del pedido.");

            nuevoEstado = nuevoEstado.Trim();
            var estadosPermitidos = new[] { "Recibido", "Pendiente", "En Cocina", "En Preparación", "En Camino", "Entregado", "Cancelado" };
            if (!estadosPermitidos.Any(e => string.Equals(e, nuevoEstado, StringComparison.OrdinalIgnoreCase)))
                return Result<ETPedidosRestaurante>.Fail($"El estado '{nuevoEstado}' no es válido para un pedido de restaurante.");

            _unidadDeTrabajo.EmpezarTransaccion();
            try
            {
                var resp = await _unidadDeTrabajo.TPedidosRestaurante.ObtenerEntidadAsync(p => p.Id == pedidoId);
                if (resp.Data == null)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETPedidosRestaurante>.Fail("El pedido no existe.");
                }

                var pedido = resp.Data;
                bool esCancelacion = string.Equals(nuevoEstado, "Cancelado", StringComparison.OrdinalIgnoreCase);

                if (string.Equals(pedido.EstadoPedido, "Entregado", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(pedido.EstadoPedido, "Cancelado", StringComparison.OrdinalIgnoreCase))
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETPedidosRestaurante>.Fail($"El pedido ya se encuentra en estado final '{pedido.EstadoPedido}'.");
                }

                if (esCancelacion &&
                    !string.Equals(pedido.EstadoPedido, "Recibido", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(pedido.EstadoPedido, "Pendiente", StringComparison.OrdinalIgnoreCase))
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETPedidosRestaurante>.Fail("Solo se puede cancelar un pedido mientras está en estado 'Recibido' o 'Pendiente'.");
                }

                // Evitar retroceder un pedido ya en cocina/camino a Recibido o Pendiente
                if ((string.Equals(nuevoEstado, "Recibido", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(nuevoEstado, "Pendiente", StringComparison.OrdinalIgnoreCase)) &&
                    !string.Equals(pedido.EstadoPedido, "Recibido", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(pedido.EstadoPedido, "Pendiente", StringComparison.OrdinalIgnoreCase))
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETPedidosRestaurante>.Fail($"No se puede retroceder el pedido desde '{pedido.EstadoPedido}' hacia '{nuevoEstado}'.");
                }

                bool revertirFolio = esCancelacion && pedido.CargadoAfolio;
                pedido.EstadoPedido = nuevoEstado;
                if (revertirFolio)
                    pedido.CargadoAfolio = false;

                var modResp = await _unidadDeTrabajo.TPedidosRestaurante.ModificarAsync(pedido);
                if (!modResp.Success)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETPedidosRestaurante>.Fail(modResp.Error);
                }

                // Si se cancela un pedido que estaba cargado al folio, revertir el cargo en la reservación
                if (revertirFolio)
                {
                    var resResp = await _unidadDeTrabajo.TReservacione.ObtenerEntidadAsync(r => r.Id == pedido.ReservacionId);
                    if (resResp.Data != null)
                    {
                        var reserva = resResp.Data;
                        reserva.TotalConsumosRestaurante = Math.Max(0m, reserva.TotalConsumosRestaurante - pedido.Total);
                        reserva.CostoTotal = reserva.SubtotalHospedaje + reserva.MontoIva + reserva.TotalConsumosRestaurante + reserva.TotalConsumosMinibarOtros + reserva.AjustesAutorizados;
                        reserva.SaldoPendiente = string.Equals(reserva.Estado, "Cancelada", StringComparison.OrdinalIgnoreCase)
                            ? 0m
                            : Math.Max(0m, reserva.CostoTotal - reserva.TotalPagado);

                        var modRes = await _unidadDeTrabajo.TReservacione.ModificarAsync(reserva);
                        if (!modRes.Success)
                        {
                            _unidadDeTrabajo.RollBack();
                            return Result<ETPedidosRestaurante>.Fail(modRes.Error);
                        }
                    }
                }

                _unidadDeTrabajo.CompletarTran();
                resultado.Data = _mapper.Map<ETPedidosRestaurante>(modResp.Data);
            }
            catch (Exception ex)
            {
                _unidadDeTrabajo.RollBack();
                _logger.LogError("Error al cambiar estado de pedido: {Mensaje}", ex.Message);
                resultado.Error = "Error al cambiar estado de pedido : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }
    }
}
