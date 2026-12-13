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
    /// Gestiona las líneas de detalle de las facturas respetando la inmutabilidad de las facturas pagadas.
    /// </summary>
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

        /// <summary>
        /// Elimina una línea de detalle siempre que la factura asociada no esté en estado Pagada.
        /// </summary>
        public async Task<Result<bool>> EliminarAsync(ETDetalleFactura obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<bool>.Fail("Debe indicar un identificador de detalle de factura válido.");

                var existente = await _unidadDeTrabajo.TDetalleFactura.ObtenerEntidadAsync(d => d.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<bool>.Fail("El detalle de factura no existe.");

                var facResp = await _unidadDeTrabajo.TFactura.ObtenerEntidadAsync(f => f.Id == existente.Data.FacturaId);
                if (facResp.Data != null && string.Equals(facResp.Data.EstadoFactura, "Pagada", StringComparison.OrdinalIgnoreCase))
                    return Result<bool>.Fail("No se pueden eliminar líneas de una factura ya pagada.");

                var resp = await _unidadDeTrabajo.TDetalleFactura.EliminarAsync(existente.Data);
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

        /// <summary>
        /// Inserta una línea de detalle calculando su subtotal, previa validación de que la factura exista y no esté pagada.
        /// </summary>
        public async Task<Result<ETDetalleFactura>> InsertarAsync(ETDetalleFactura obDatos)
        {
            Result<ETDetalleFactura> resultado = new Result<ETDetalleFactura>();
            try
            {
                if (obDatos.FacturaId <= 0)
                    return Result<ETDetalleFactura>.Fail("Debe indicar una factura válida.");

                if (string.IsNullOrWhiteSpace(obDatos.CategoriaServicio) || string.IsNullOrWhiteSpace(obDatos.Descripcion))
                    return Result<ETDetalleFactura>.Fail("Debe indicar categoría y descripción del servicio.");

                obDatos.CategoriaServicio = obDatos.CategoriaServicio.Trim();
                obDatos.Descripcion = obDatos.Descripcion.Trim();

                if (obDatos.CategoriaServicio.Length > 40 || obDatos.Descripcion.Length > 250)
                    return Result<ETDetalleFactura>.Fail("La categoría (máx. 40) o descripción (máx. 250) exceden el tamaño permitido.");

                if (obDatos.Cantidad <= 0 || obDatos.PrecioUnitario < 0)
                    return Result<ETDetalleFactura>.Fail("La cantidad debe ser mayor a cero y el precio no puede ser negativo.");

                var facResp = await _unidadDeTrabajo.TFactura.ObtenerEntidadAsync(f => f.Id == obDatos.FacturaId);
                if (facResp.Data == null)
                    return Result<ETDetalleFactura>.Fail("La factura asociada no existe.");

                if (string.Equals(facResp.Data.EstadoFactura, "Pagada", StringComparison.OrdinalIgnoreCase))
                    return Result<ETDetalleFactura>.Fail("No se pueden agregar líneas a una factura ya pagada.");

                obDatos.Subtotal = obDatos.Cantidad * obDatos.PrecioUnitario;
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

        /// <summary>
        /// Actualiza una línea de detalle y recalcula su subtotal siempre que la factura asociada no esté pagada.
        /// </summary>
        public async Task<Result<ETDetalleFactura>> ModificarAsync(ETDetalleFactura obDatos)
        {
            Result<ETDetalleFactura> resultado = new Result<ETDetalleFactura>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<ETDetalleFactura>.Fail("Debe indicar un identificador de detalle de factura válido.");

                var existente = await _unidadDeTrabajo.TDetalleFactura.ObtenerEntidadAsync(d => d.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<ETDetalleFactura>.Fail("El detalle de factura que intenta modificar no existe.");

                var facResp = await _unidadDeTrabajo.TFactura.ObtenerEntidadAsync(f => f.Id == existente.Data.FacturaId);
                if (facResp.Data != null && string.Equals(facResp.Data.EstadoFactura, "Pagada", StringComparison.OrdinalIgnoreCase))
                    return Result<ETDetalleFactura>.Fail("No se pueden modificar líneas de una factura ya pagada.");

                if (string.IsNullOrWhiteSpace(obDatos.CategoriaServicio) || string.IsNullOrWhiteSpace(obDatos.Descripcion))
                    return Result<ETDetalleFactura>.Fail("Debe indicar categoría y descripción del servicio.");

                if (obDatos.Cantidad <= 0 || obDatos.PrecioUnitario < 0)
                    return Result<ETDetalleFactura>.Fail("La cantidad debe ser mayor a cero y el precio no puede ser negativo.");

                obDatos.CategoriaServicio = obDatos.CategoriaServicio.Trim();
                obDatos.Descripcion = obDatos.Descripcion.Trim();
                obDatos.Subtotal = obDatos.Cantidad * obDatos.PrecioUnitario;

                _unidadDeTrabajo.DiscardChanges();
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
