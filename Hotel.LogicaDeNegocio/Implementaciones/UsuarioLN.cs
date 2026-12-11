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
    public class UsuarioLN : BaseLN<UsuarioLN>, IUsuarioLN
    {
        public UsuarioLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<UsuarioLN> logger) : base(unidadDeTrabajo, mapper, logger)
        {
        }

        public async Task<Result<ETUsuario>> BuscarAsync(ETUsuario obDatos)
        {
            Result<ETUsuario> resultado = new Result<ETUsuario>();
            try
            {
                var resp = await _unidadDeTrabajo.TUsuario.ObtenerEntidadAsync(u => u.Id == obDatos.Id);
                if (!resp.Success) return Result<ETUsuario>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETUsuario>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al buscar usuario: {Mensaje}", ex.Message);
                resultado.Error = "Error al buscar usuario : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<bool>> EliminarAsync(ETUsuario obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                var entidad = _mapper.Map<Usuario>(obDatos);
                var resp = await _unidadDeTrabajo.TUsuario.EliminarAsync(entidad);
                if (!resp.Success) return Result<bool>.Fail(resp.Error);
                resultado.Data = resp.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar usuario: {Mensaje}", ex.Message);
                resultado.Error = "Error al eliminar usuario : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<ETUsuario>> InsertarAsync(ETUsuario obDatos)
        {
            Result<ETUsuario> resultado = new Result<ETUsuario>();
            try
            {
                if (obDatos.FechaRegistro == default)
                    obDatos.FechaRegistro = DateTime.Now;

                var entidad = _mapper.Map<Usuario>(obDatos);
                var resp = await _unidadDeTrabajo.TUsuario.InsertarAsync(entidad);
                if (!resp.Success) return Result<ETUsuario>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETUsuario>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al insertar usuario: {Mensaje}", ex.Message);
                resultado.Error = "Error al insertar usuario : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETUsuario>>> ListarAsync()
        {
            Result<IEnumerable<ETUsuario>> resultado = new Result<IEnumerable<ETUsuario>>();
            try
            {
                var resp = await _unidadDeTrabajo.TUsuario.ListarAsync();
                if (!resp.Success) return Result<IEnumerable<ETUsuario>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETUsuario>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al listar usuarios: {Mensaje}", ex.Message);
                resultado.Error = "Error al listar usuarios : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<ETUsuario>> ModificarAsync(ETUsuario obDatos)
        {
            Result<ETUsuario> resultado = new Result<ETUsuario>();
            try
            {
                if (string.IsNullOrWhiteSpace(obDatos.NombreUsuario))
                    return Result<ETUsuario>.Fail("El nombre de usuario es obligatorio.");

                var dupUser = await _unidadDeTrabajo.TUsuario.ObtenerEntidadAsync(u =>
                    u.Id != obDatos.Id && u.NombreUsuario == obDatos.NombreUsuario);
                if (dupUser.Data != null)
                    return Result<ETUsuario>.Fail("Ese nombre de usuario ya está en uso.");

                if (!string.IsNullOrWhiteSpace(obDatos.Email))
                {
                    var dupEmail = await _unidadDeTrabajo.TUsuario.ObtenerEntidadAsync(u =>
                        u.Id != obDatos.Id && u.Email == obDatos.Email);
                    if (dupEmail.Data != null)
                        return Result<ETUsuario>.Fail("Otro usuario ya está registrado con ese correo electrónico.");
                }

                var entidad = _mapper.Map<Usuario>(obDatos);
                var resp = await _unidadDeTrabajo.TUsuario.ModificarAsync(entidad);
                if (!resp.Success) return Result<ETUsuario>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETUsuario>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al modificar usuario: {Mensaje}", ex.Message);
                resultado.Error = "Error al modificar usuario : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETUsuario>>> ObtenerAsync(ETUsuario obDatos)
        {
            Result<IEnumerable<ETUsuario>> resultado = new Result<IEnumerable<ETUsuario>>();
            try
            {
                var resp = await _unidadDeTrabajo.TUsuario.BuscarAsync(u =>
                    (obDatos.Id == 0 || u.Id == obDatos.Id) &&
                    (obDatos.RolId == 0 || u.RolId == obDatos.RolId) &&
                    (string.IsNullOrEmpty(obDatos.NombreUsuario) || u.NombreUsuario.Contains(obDatos.NombreUsuario)) &&
                    (string.IsNullOrEmpty(obDatos.Email) || u.Email.Contains(obDatos.Email))
                );
                if (!resp.Success) return Result<IEnumerable<ETUsuario>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETUsuario>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener usuarios: {Mensaje}", ex.Message);
                resultado.Error = "Error al obtener usuarios : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }
    }
}
