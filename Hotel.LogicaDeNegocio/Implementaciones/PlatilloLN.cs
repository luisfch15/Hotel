using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hotel.Dominio.DTO;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.InterfazAD;
using Hotel.Dominio.InterfazLN;
using Hotel.Utilitario;

namespace Hotel.LogicaDeNegocio.Implementaciones
{
    /// <summary>
    /// Gestiona el catálogo de platillos del restaurante y las métricas de platillos más solicitados.
    /// </summary>
    public class PlatilloLN : BaseLN<PlatilloLN>, IPlatilloLN
    {
        public PlatilloLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<PlatilloLN> logger) : base(unidadDeTrabajo, mapper, logger)
        {
        }

        public async Task<Result<ETPlatillo>> BuscarAsync(ETPlatillo obDatos)
        {
            Result<ETPlatillo> resultado = new Result<ETPlatillo>();
            try
            {
                var resp = await _unidadDeTrabajo.TPlatillo.ObtenerEntidadAsync(p => p.Id == obDatos.Id);
                if (!resp.Success) return Result<ETPlatillo>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETPlatillo>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al buscar platillo: {Mensaje}", ex.Message);
                resultado.Error = "Error al buscar platillo : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        private static string? ValidarDatosPlatillo(ETPlatillo obDatos)
        {
            if (string.IsNullOrWhiteSpace(obDatos.Nombre))
                return "El nombre del platillo es obligatorio.";

            obDatos.Nombre = obDatos.Nombre.Trim();
            obDatos.Descripcion = string.IsNullOrWhiteSpace(obDatos.Descripcion) ? null : obDatos.Descripcion.Trim();
            obDatos.ImagenUrl = string.IsNullOrWhiteSpace(obDatos.ImagenUrl) ? null : obDatos.ImagenUrl.Trim();

            if (obDatos.Nombre.Length > 120)
                return "El nombre del platillo no puede exceder 120 caracteres.";

            if (obDatos.Descripcion != null && obDatos.Descripcion.Length > 300)
                return "La descripción del platillo no puede exceder 300 caracteres.";

            if (obDatos.ImagenUrl != null && obDatos.ImagenUrl.Length > 300)
                return "La ruta de imagen del platillo no puede exceder 300 caracteres.";

            if (obDatos.CategoriaId <= 0)
                return "Debe seleccionar una categoría válida para el platillo.";

            if (obDatos.Precio <= 0m)
                return "El precio del platillo debe ser mayor a cero.";

            if (obDatos.TiempoPreparacionMinutos < 0)
                return "El tiempo de preparación no puede ser negativo.";

            return null;
        }

        /// <summary>
        /// Elimina un platillo siempre que no forme parte de pedidos ya registrados.
        /// </summary>
        public async Task<Result<bool>> EliminarAsync(ETPlatillo obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<bool>.Fail("Debe indicar un identificador de platillo válido.");

                var existente = await _unidadDeTrabajo.TPlatillo.ObtenerEntidadAsync(p => p.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<bool>.Fail("El platillo no existe.");

                bool usadoEnPedidos = await _unidadDeTrabajo.TDetallePedido.Consultar()
                    .AnyAsync(d => d.PlatilloId == obDatos.Id);
                if (usadoEnPedidos)
                    return Result<bool>.Fail("No se puede eliminar este platillo porque ya forma parte de pedidos registrados. Puedes desactivarlo o marcarlo como no disponible.");

                var resp = await _unidadDeTrabajo.TPlatillo.EliminarAsync(existente.Data);
                if (!resp.Success) return Result<bool>.Fail(resp.Error);
                resultado.Data = resp.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar platillo: {Mensaje}", ex.Message);
                resultado.Error = "Error al eliminar platillo : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Inserta un platillo validando sus datos y que pertenezca a una categoría activa.
        /// </summary>
        public async Task<Result<ETPlatillo>> InsertarAsync(ETPlatillo obDatos)
        {
            Result<ETPlatillo> resultado = new Result<ETPlatillo>();
            try
            {
                var errorVal = ValidarDatosPlatillo(obDatos);
                if (errorVal != null)
                    return Result<ETPlatillo>.Fail(errorVal);

                var catResp = await _unidadDeTrabajo.TCategoriasPlatillo.ObtenerEntidadAsync(c => c.Id == obDatos.CategoriaId);
                if (catResp.Data == null || !catResp.Data.Activo)
                    return Result<ETPlatillo>.Fail("La categoría seleccionada no existe o se encuentra inactiva.");

                var entidad = _mapper.Map<Platillo>(obDatos);
                var resp = await _unidadDeTrabajo.TPlatillo.InsertarAsync(entidad);
                if (!resp.Success) return Result<ETPlatillo>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETPlatillo>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al insertar platillo: {Mensaje}", ex.Message);
                resultado.Error = "Error al insertar platillo : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETPlatillo>>> ListarAsync()
        {
            Result<IEnumerable<ETPlatillo>> resultado = new Result<IEnumerable<ETPlatillo>>();
            try
            {
                var resp = await _unidadDeTrabajo.TPlatillo.ListarAsync();
                if (!resp.Success) return Result<IEnumerable<ETPlatillo>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETPlatillo>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al listar platillos: {Mensaje}", ex.Message);
                resultado.Error = "Error al listar platillos : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Modifica un platillo validando sus campos y la existencia de la categoría asignada.
        /// </summary>
        public async Task<Result<ETPlatillo>> ModificarAsync(ETPlatillo obDatos)
        {
            Result<ETPlatillo> resultado = new Result<ETPlatillo>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<ETPlatillo>.Fail("Debe indicar un identificador de platillo válido.");

                var errorVal = ValidarDatosPlatillo(obDatos);
                if (errorVal != null)
                    return Result<ETPlatillo>.Fail(errorVal);

                var existente = await _unidadDeTrabajo.TPlatillo.ObtenerEntidadAsync(p => p.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<ETPlatillo>.Fail("El platillo que intenta modificar no existe.");

                bool catExiste = await _unidadDeTrabajo.TCategoriasPlatillo.Consultar().AnyAsync(c => c.Id == obDatos.CategoriaId);
                if (!catExiste)
                    return Result<ETPlatillo>.Fail("La categoría seleccionada no existe.");

                _unidadDeTrabajo.DiscardChanges();
                var entidad = _mapper.Map<Platillo>(obDatos);
                var resp = await _unidadDeTrabajo.TPlatillo.ModificarAsync(entidad);
                if (!resp.Success) return Result<ETPlatillo>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETPlatillo>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al modificar platillo: {Mensaje}", ex.Message);
                resultado.Error = "Error al modificar platillo : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETPlatillo>>> ObtenerAsync(ETPlatillo obDatos)
        {
            Result<IEnumerable<ETPlatillo>> resultado = new Result<IEnumerable<ETPlatillo>>();
            try
            {
                var resp = await _unidadDeTrabajo.TPlatillo.BuscarAsync(p =>
                    (obDatos.Id == 0 || p.Id == obDatos.Id) &&
                    (obDatos.CategoriaId == 0 || p.CategoriaId == obDatos.CategoriaId) &&
                    (string.IsNullOrEmpty(obDatos.Nombre) || p.Nombre.Contains(obDatos.Nombre)) &&
                    (string.IsNullOrEmpty(obDatos.Descripcion) || (p.Descripcion != null && p.Descripcion.Contains(obDatos.Descripcion)))
                );
                if (!resp.Success) return Result<IEnumerable<ETPlatillo>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETPlatillo>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener platillos: {Mensaje}", ex.Message);
                resultado.Error = "Error al obtener platillos : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Obtiene el ranking de platillos más solicitados y el monto generado, excluyendo pedidos cancelados.
        /// </summary>
        public async Task<Result<IEnumerable<PlatilloMasSolicitadoDTO>>> PlatillosMasSolicitadosAsync(int top = 5)
        {
            Result<IEnumerable<PlatilloMasSolicitadoDTO>> resultado = new Result<IEnumerable<PlatilloMasSolicitadoDTO>>();
            try
            {
                if (top <= 0) top = 5;
                if (top > 100) top = 100;

                // Consulta LINQ ejecutada en origen excluyendo pedidos cancelados
                var masSolicitados = await _unidadDeTrabajo.TDetallePedido
                    .Consultar(new List<string> { "Platillo", "Pedido" })
                    .Where(d => d.Pedido.EstadoPedido != "Cancelado")
                    .GroupBy(d => new { d.PlatilloId, d.Platillo.Nombre })
                    .Select(g => new PlatilloMasSolicitadoDTO
                    {
                        PlatilloId = g.Key.PlatilloId,
                        NombrePlatillo = g.Key.Nombre,
                        CantidadTotalSolicitada = g.Sum(x => x.Cantidad),
                        MontoTotalGenerado = g.Sum(x => x.Subtotal)
                    })
                    .OrderByDescending(x => x.CantidadTotalSolicitada)
                    .Take(top)
                    .ToListAsync();

                resultado.Data = masSolicitados;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener platillos más solicitados: {Mensaje}", ex.Message);
                resultado.Error = "Error al obtener platillos más solicitados : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }
    }
}
