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
    public class RoleLN : BaseLN<RoleLN>, IRoleLN
    {
        public RoleLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<RoleLN> logger) : base(unidadDeTrabajo, mapper, logger)
        {
        }

        public async Task<Result<ETRole>> BuscarAsync(ETRole obDatos)
        {
            Result<ETRole> resultado = new Result<ETRole>();
            try
            {
                var resp = await _unidadDeTrabajo.TRole.ObtenerEntidadAsync(r => r.Id == obDatos.Id);
                if (!resp.Success) return Result<ETRole>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETRole>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al buscar rol: {Mensaje}", ex.Message);
                resultado.Error = "Error al buscar rol : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<bool>> EliminarAsync(ETRole obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                var entidad = _mapper.Map<Role>(obDatos);
                var resp = await _unidadDeTrabajo.TRole.EliminarAsync(entidad);
                if (!resp.Success) return Result<bool>.Fail(resp.Error);
                resultado.Data = resp.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar rol: {Mensaje}", ex.Message);
                resultado.Error = "Error al eliminar rol : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<ETRole>> InsertarAsync(ETRole obDatos)
        {
            Result<ETRole> resultado = new Result<ETRole>();
            try
            {
                var entidad = _mapper.Map<Role>(obDatos);
                var resp = await _unidadDeTrabajo.TRole.InsertarAsync(entidad);
                if (!resp.Success) return Result<ETRole>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETRole>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al insertar rol: {Mensaje}", ex.Message);
                resultado.Error = "Error al insertar rol : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETRole>>> ListarAsync()
        {
            Result<IEnumerable<ETRole>> resultado = new Result<IEnumerable<ETRole>>();
            try
            {
                var resp = await _unidadDeTrabajo.TRole.ListarAsync();
                if (!resp.Success) return Result<IEnumerable<ETRole>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETRole>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al listar roles: {Mensaje}", ex.Message);
                resultado.Error = "Error al listar roles : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<ETRole>> ModificarAsync(ETRole obDatos)
        {
            Result<ETRole> resultado = new Result<ETRole>();
            try
            {
                var entidad = _mapper.Map<Role>(obDatos);
                var resp = await _unidadDeTrabajo.TRole.ModificarAsync(entidad);
                if (!resp.Success) return Result<ETRole>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETRole>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al modificar rol: {Mensaje}", ex.Message);
                resultado.Error = "Error al modificar rol : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETRole>>> ObtenerAsync(ETRole obDatos)
        {
            Result<IEnumerable<ETRole>> resultado = new Result<IEnumerable<ETRole>>();
            try
            {
                var resp = await _unidadDeTrabajo.TRole.BuscarAsync(r =>
                    (obDatos.Id == 0 || r.Id == obDatos.Id) &&
                    (string.IsNullOrEmpty(obDatos.Nombre) || r.Nombre.Contains(obDatos.Nombre)) &&
                    (string.IsNullOrEmpty(obDatos.TipoInterfaz) || r.TipoInterfaz.Contains(obDatos.TipoInterfaz))
                );
                if (!resp.Success) return Result<IEnumerable<ETRole>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETRole>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener roles: {Mensaje}", ex.Message);
                resultado.Error = "Error al obtener roles : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }
    }
}
