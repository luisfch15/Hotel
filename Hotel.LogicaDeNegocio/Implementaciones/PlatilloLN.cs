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

        public async Task<Result<bool>> EliminarAsync(ETPlatillo obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                var entidad = _mapper.Map<Platillo>(obDatos);
                var resp = await _unidadDeTrabajo.TPlatillo.EliminarAsync(entidad);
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

        public async Task<Result<ETPlatillo>> InsertarAsync(ETPlatillo obDatos)
        {
            Result<ETPlatillo> resultado = new Result<ETPlatillo>();
            try
            {
                if (string.IsNullOrWhiteSpace(obDatos.Nombre) || obDatos.Precio <= 0)
                    return Result<ETPlatillo>.Fail("El nombre del platillo es obligatorio y el precio debe ser mayor a cero.");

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

        public async Task<Result<ETPlatillo>> ModificarAsync(ETPlatillo obDatos)
        {
            Result<ETPlatillo> resultado = new Result<ETPlatillo>();
            try
            {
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

        public async Task<Result<IEnumerable<PlatilloMasSolicitadoDTO>>> PlatillosMasSolicitadosAsync(int top = 5)
        {
            Result<IEnumerable<PlatilloMasSolicitadoDTO>> resultado = new Result<IEnumerable<PlatilloMasSolicitadoDTO>>();
            try
            {
                if (top <= 0) top = 5;

                // Consulta LINQ ejecutada en origen mediante GroupBy, OrderByDescending y Take
                var masSolicitados = await _unidadDeTrabajo.TDetallePedido
                    .Consultar(new List<string> { "Platillo" })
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
