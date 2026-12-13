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
    /// Gestiona la emisión, consulta y control contable de las facturas definitivas asociadas a reservaciones.
    /// </summary>
    public class FacturaLN : BaseLN<FacturaLN>, IFacturaLN
    {
        public FacturaLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<FacturaLN> logger) : base(unidadDeTrabajo, mapper, logger)
        {
        }

        public async Task<Result<ETFactura>> BuscarAsync(ETFactura obDatos)
        {
            Result<ETFactura> resultado = new Result<ETFactura>();
            try
            {
                var resp = await _unidadDeTrabajo.TFactura.ObtenerEntidadAsync(
                    f => f.Id == obDatos.Id,
                    new List<string> { "DetalleFacturas" });
                if (!resp.Success) return Result<ETFactura>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETFactura>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al buscar factura: {Mensaje}", ex.Message);
                resultado.Error = "Error al buscar factura : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Impide la eliminación física de facturas pagadas o que ya contienen líneas de detalle emitidas.
        /// </summary>
        public async Task<Result<bool>> EliminarAsync(ETFactura obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<bool>.Fail("Debe indicar un identificador de factura válido.");

                var existente = await _unidadDeTrabajo.TFactura.ObtenerEntidadAsync(
                    f => f.Id == obDatos.Id,
                    new List<string> { "DetalleFacturas" });
                if (existente.Data == null)
                    return Result<bool>.Fail("La factura no existe.");

                if (string.Equals(existente.Data.EstadoFactura, "Pagada", StringComparison.OrdinalIgnoreCase) ||
                    existente.Data.DetalleFacturas.Count > 0)
                {
                    return Result<bool>.Fail("Por control contable no se permite eliminar físicamente una factura ya emitida.");
                }

                var resp = await _unidadDeTrabajo.TFactura.EliminarAsync(existente.Data);
                if (!resp.Success) return Result<bool>.Fail(resp.Error);
                resultado.Data = resp.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar factura: {Mensaje}", ex.Message);
                resultado.Error = "Error al eliminar factura : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Emite en transacción la factura definitiva de una reservación completada, asigna consecutivo único y actualiza el total facturado del cliente.
        /// </summary>
        public async Task<Result<ETFactura>> InsertarAsync(ETFactura obDatos)
        {
            Result<ETFactura> resultado = new Result<ETFactura>();

            if (obDatos.ReservacionId <= 0)
                return Result<ETFactura>.Fail("Debe indicar una reservación válida para facturar.");

            if (obDatos.ClienteId <= 0)
                return Result<ETFactura>.Fail("Debe indicar un cliente válido.");

            if (obDatos.SubtotalHospedaje < 0 || obDatos.SubtotalRestaurante < 0 || obDatos.DescuentoTotal < 0 || obDatos.MontoIva < 0 || obDatos.TotalFactura < 0)
                return Result<ETFactura>.Fail("Los montos de la factura no pueden ser negativos.");

            if (obDatos.PorcentajeIva < 0 || obDatos.PorcentajeIva > 100)
                return Result<ETFactura>.Fail("El porcentaje de IVA debe estar entre 0 y 100.");

            if (!string.IsNullOrEmpty(obDatos.NumeroFactura) && obDatos.NumeroFactura.Length > 40)
                return Result<ETFactura>.Fail("El número de factura no puede exceder 40 caracteres.");

            if (!string.IsNullOrEmpty(obDatos.EstadoFactura) && obDatos.EstadoFactura.Length > 20)
                return Result<ETFactura>.Fail("El estado de factura no puede exceder 20 caracteres.");

            _unidadDeTrabajo.EmpezarTransaccion();
            try
            {
                var reservaResp = await _unidadDeTrabajo.TReservacione.ObtenerEntidadAsync(r => r.Id == obDatos.ReservacionId);
                if (reservaResp.Data == null)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETFactura>.Fail("La reservación asociada no existe.");
                }

                if (!string.Equals(reservaResp.Data.Estado, "Completada", StringComparison.OrdinalIgnoreCase))
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETFactura>.Fail($"Solo se permite emitir la factura definitiva cuando la reservación ha completado el Check-Out (estado actual: '{reservaResp.Data.Estado}').");
                }

                if (reservaResp.Data.ClienteId != obDatos.ClienteId)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETFactura>.Fail("El cliente indicado en la factura no coincide con el titular de la reservación.");
                }

                bool yaFacturada = await _unidadDeTrabajo.TFactura.Consultar().AnyAsync(f => f.ReservacionId == obDatos.ReservacionId);
                if (yaFacturada)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETFactura>.Fail("Esta reservación ya cuenta con una factura emitida.");
                }

                if (string.IsNullOrWhiteSpace(obDatos.NumeroFactura))
                {
                    string numGen;
                    do
                    {
                        numGen = $"FAC-{DateTime.Now:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}";
                    } while (await _unidadDeTrabajo.TFactura.Consultar().AnyAsync(f => f.NumeroFactura == numGen));
                    obDatos.NumeroFactura = numGen;
                }
                else
                {
                    obDatos.NumeroFactura = obDatos.NumeroFactura.Trim();
                    bool numDup = await _unidadDeTrabajo.TFactura.Consultar().AnyAsync(f => f.NumeroFactura == obDatos.NumeroFactura);
                    if (numDup)
                    {
                        _unidadDeTrabajo.RollBack();
                        return Result<ETFactura>.Fail($"Ya existe una factura con el número '{obDatos.NumeroFactura}'.");
                    }
                }

                if (obDatos.FechaEmision == default)
                    obDatos.FechaEmision = DateTime.Now;

                if (string.IsNullOrWhiteSpace(obDatos.EstadoFactura))
                    obDatos.EstadoFactura = reservaResp.Data.SaldoPendiente > 0 ? "Emitida" : "Pagada";
                else
                    obDatos.EstadoFactura = obDatos.EstadoFactura.Trim();

                var estadosFacturaValidos = new[] { "Emitida", "Pagada", "Anulada" };
                if (!estadosFacturaValidos.Contains(obDatos.EstadoFactura))
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETFactura>.Fail($"El estado de factura '{obDatos.EstadoFactura}' no es válido. Valores permitidos: Emitida, Pagada o Anulada.");
                }

                if (obDatos.DetalleFacturas != null)
                {
                    foreach (var d in obDatos.DetalleFacturas)
                    {
                        if (d.Cantidad <= 0)
                        {
                            _unidadDeTrabajo.RollBack();
                            return Result<ETFactura>.Fail("Todas las líneas del detalle de factura deben tener cantidad mayor a cero.");
                        }
                        if (!string.IsNullOrEmpty(d.CategoriaServicio) && d.CategoriaServicio.Length > 40)
                            d.CategoriaServicio = d.CategoriaServicio[..40];
                        if (!string.IsNullOrEmpty(d.Descripcion) && d.Descripcion.Length > 250)
                            d.Descripcion = d.Descripcion[..250];
                    }
                }

                var entidad = _mapper.Map<Factura>(obDatos);
                var resp = await _unidadDeTrabajo.TFactura.InsertarAsync(entidad);
                if (!resp.Success)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETFactura>.Fail(resp.Error);
                }

                // Actualizar acumulado del cliente dentro de la misma transacción
                var clienteResp = await _unidadDeTrabajo.TCliente.ObtenerEntidadAsync(c => c.Id == obDatos.ClienteId);
                if (clienteResp.Data == null)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETFactura>.Fail("El cliente asociado a la factura no existe.");
                }

                clienteResp.Data.TotalFacturadoAcumulado += entidad.TotalFactura;
                var modCli = await _unidadDeTrabajo.TCliente.ModificarAsync(clienteResp.Data);
                if (!modCli.Success)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETFactura>.Fail(modCli.Error);
                }

                _unidadDeTrabajo.CompletarTran();
                resultado.Data = _mapper.Map<ETFactura>(resp.Data);
            }
            catch (Exception ex)
            {
                _unidadDeTrabajo.RollBack();
                _logger.LogError("Error al insertar factura: {Mensaje}", ex.Message);
                resultado.Error = "Error al insertar factura : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETFactura>>> ListarAsync()
        {
            Result<IEnumerable<ETFactura>> resultado = new Result<IEnumerable<ETFactura>>();
            try
            {
                var resp = await _unidadDeTrabajo.TFactura.ListarAsync(new List<string> { "DetalleFacturas" });
                if (!resp.Success) return Result<IEnumerable<ETFactura>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETFactura>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al listar facturas: {Mensaje}", ex.Message);
                resultado.Error = "Error al listar facturas : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Modifica una factura no pagada validando montos, estado permitido y unicidad del número de factura.
        /// </summary>
        public async Task<Result<ETFactura>> ModificarAsync(ETFactura obDatos)
        {
            Result<ETFactura> resultado = new Result<ETFactura>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<ETFactura>.Fail("Debe indicar un identificador de factura válido.");

                var existente = await _unidadDeTrabajo.TFactura.ObtenerEntidadAsync(f => f.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<ETFactura>.Fail("La factura que intenta modificar no existe.");

                if (string.Equals(existente.Data.EstadoFactura, "Pagada", StringComparison.OrdinalIgnoreCase))
                    return Result<ETFactura>.Fail("No se permite modificar una factura que ya está en estado 'Pagada'.");

                if (obDatos.TotalFactura < 0 || obDatos.SubtotalHospedaje < 0 || obDatos.SubtotalRestaurante < 0 || obDatos.MontoIva < 0)
                    return Result<ETFactura>.Fail("Los montos de la factura no pueden ser negativos.");

                if (!string.IsNullOrWhiteSpace(obDatos.EstadoFactura))
                {
                    obDatos.EstadoFactura = obDatos.EstadoFactura.Trim();
                    var estadosValidosMod = new[] { "Emitida", "Pagada", "Anulada" };
                    if (!estadosValidosMod.Contains(obDatos.EstadoFactura))
                        return Result<ETFactura>.Fail($"El estado de factura '{obDatos.EstadoFactura}' no es válido. Valores permitidos: Emitida, Pagada o Anulada.");
                }

                if (!string.IsNullOrWhiteSpace(obDatos.NumeroFactura))
                {
                    obDatos.NumeroFactura = obDatos.NumeroFactura.Trim();
                    bool numDup = await _unidadDeTrabajo.TFactura.Consultar()
                        .AnyAsync(f => f.Id != obDatos.Id && f.NumeroFactura == obDatos.NumeroFactura);
                    if (numDup)
                        return Result<ETFactura>.Fail($"Ya existe otra factura con el número '{obDatos.NumeroFactura}'.");
                }

                _unidadDeTrabajo.DiscardChanges();
                var entidad = _mapper.Map<Factura>(obDatos);
                var resp = await _unidadDeTrabajo.TFactura.ModificarAsync(entidad);
                if (!resp.Success) return Result<ETFactura>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETFactura>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al modificar factura: {Mensaje}", ex.Message);
                resultado.Error = "Error al modificar factura : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETFactura>>> ObtenerAsync(ETFactura obDatos)
        {
            Result<IEnumerable<ETFactura>> resultado = new Result<IEnumerable<ETFactura>>();
            try
            {
                var resp = await _unidadDeTrabajo.TFactura.BuscarAsync(f =>
                    (obDatos.Id == 0 || f.Id == obDatos.Id) &&
                    (obDatos.ClienteId == 0 || f.ClienteId == obDatos.ClienteId) &&
                    (obDatos.ReservacionId == 0 || f.ReservacionId == obDatos.ReservacionId) &&
                    (string.IsNullOrEmpty(obDatos.NumeroFactura) || f.NumeroFactura.Contains(obDatos.NumeroFactura)),
                    new List<string> { "DetalleFacturas" }
                );
                if (!resp.Success) return Result<IEnumerable<ETFactura>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETFactura>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener facturas: {Mensaje}", ex.Message);
                resultado.Error = "Error al obtener facturas : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }
    }
}
