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

        public async Task<Result<bool>> EliminarAsync(ETFactura obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                var entidad = _mapper.Map<Factura>(obDatos);
                var resp = await _unidadDeTrabajo.TFactura.EliminarAsync(entidad);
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

        public async Task<Result<ETFactura>> InsertarAsync(ETFactura obDatos)
        {
            Result<ETFactura> resultado = new Result<ETFactura>();
            _unidadDeTrabajo.EmpezarTransaccion();
            try
            {
                if (string.IsNullOrWhiteSpace(obDatos.NumeroFactura))
                    obDatos.NumeroFactura = $"FAC-{DateTime.Now:yyyyMMddHHmmss}";

                if (obDatos.FechaEmision == default)
                    obDatos.FechaEmision = DateTime.Now;

                if (string.IsNullOrWhiteSpace(obDatos.EstadoFactura))
                    obDatos.EstadoFactura = "Pagada";

                var entidad = _mapper.Map<Factura>(obDatos);
                var resp = await _unidadDeTrabajo.TFactura.InsertarAsync(entidad);
                if (!resp.Success)
                {
                    _unidadDeTrabajo.RollBack();
                    return Result<ETFactura>.Fail(resp.Error);
                }

                // Actualizar acumulado del cliente
                var clienteResp = await _unidadDeTrabajo.TCliente.ObtenerEntidadAsync(c => c.Id == obDatos.ClienteId);
                if (clienteResp.Data != null)
                {
                    clienteResp.Data.TotalFacturadoAcumulado += entidad.TotalFactura;
                    await _unidadDeTrabajo.TCliente.ModificarAsync(clienteResp.Data);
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

        public async Task<Result<ETFactura>> ModificarAsync(ETFactura obDatos)
        {
            Result<ETFactura> resultado = new Result<ETFactura>();
            try
            {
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
