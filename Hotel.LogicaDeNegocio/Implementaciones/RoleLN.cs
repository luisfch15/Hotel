using AutoMapper;
using Microsoft.EntityFrameworkCore;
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
    /// Gestiona los roles y perfiles de interfaz del sistema, protegiendo la integridad del rol Administrador.
    /// </summary>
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

        private static string? ValidarDatosRol(ETRole obDatos)
        {
            if (string.IsNullOrWhiteSpace(obDatos.Nombre))
                return "El nombre del puesto/rol es obligatorio.";

            if (string.IsNullOrWhiteSpace(obDatos.TipoInterfaz))
                return "Debe indicar el tipo de interfaz del puesto/rol.";

            obDatos.Nombre = obDatos.Nombre.Trim();
            obDatos.TipoInterfaz = obDatos.TipoInterfaz.Trim();
            obDatos.Descripcion = string.IsNullOrWhiteSpace(obDatos.Descripcion) ? null : obDatos.Descripcion.Trim();

            if (obDatos.Nombre.Length > 50)
                return "El nombre del puesto/rol no puede exceder 50 caracteres.";

            if (obDatos.TipoInterfaz.Length > 30)
                return "El tipo de interfaz no puede exceder 30 caracteres.";

            var tiposInterfazValidos = new[] { "Administrativa", "Recepción", "Recepcion", "Cocina", "Limpieza", "Cliente" };
            if (!Array.Exists(tiposInterfazValidos, t => string.Equals(t, obDatos.TipoInterfaz, StringComparison.OrdinalIgnoreCase)))
                return $"El tipo de interfaz '{obDatos.TipoInterfaz}' no es válido. Valores permitidos: Administrativa, Recepción, Cocina, Limpieza o Cliente.";

            if (obDatos.Descripcion != null && obDatos.Descripcion.Length > 250)
                return "La descripción no puede exceder 250 caracteres.";

            return null;
        }

        private static bool EsRolAdministrador(Role rol)
            => (rol.Nombre ?? string.Empty).Contains("Admin", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Elimina un rol siempre que no sea el de Administrador ni tenga usuarios asignados.
        /// </summary>
        public async Task<Result<bool>> EliminarAsync(ETRole obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<bool>.Fail("Debe indicar un identificador de rol válido.");

                var existente = await _unidadDeTrabajo.TRole.ObtenerEntidadAsync(r => r.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<bool>.Fail("El rol no existe.");

                if (EsRolAdministrador(existente.Data))
                    return Result<bool>.Fail("No se permite eliminar el rol de Administrador del sistema.");

                bool tieneUsuarios = await _unidadDeTrabajo.TUsuario.Consultar().AnyAsync(u => u.RolId == obDatos.Id);
                if (tieneUsuarios)
                    return Result<bool>.Fail("No se puede eliminar este puesto/rol porque tiene usuarios asignados. Puedes desactivarlo.");

                var resp = await _unidadDeTrabajo.TRole.EliminarAsync(existente.Data);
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

        /// <summary>
        /// Registra un rol validando su tipo de interfaz permitido y la unicidad de su nombre.
        /// </summary>
        public async Task<Result<ETRole>> InsertarAsync(ETRole obDatos)
        {
            Result<ETRole> resultado = new Result<ETRole>();
            try
            {
                var errorVal = ValidarDatosRol(obDatos);
                if (errorVal != null)
                    return Result<ETRole>.Fail(errorVal);

                bool dup = await _unidadDeTrabajo.TRole.Consultar().AnyAsync(r => r.Nombre == obDatos.Nombre);
                if (dup)
                    return Result<ETRole>.Fail($"Ya existe un puesto/rol llamado '{obDatos.Nombre}'.");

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

        /// <summary>
        /// Actualiza un rol validando nombre único e impidiendo desactivar el rol Administrador.
        /// </summary>
        public async Task<Result<ETRole>> ModificarAsync(ETRole obDatos)
        {
            Result<ETRole> resultado = new Result<ETRole>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<ETRole>.Fail("Debe indicar un identificador de rol válido.");

                var errorVal = ValidarDatosRol(obDatos);
                if (errorVal != null)
                    return Result<ETRole>.Fail(errorVal);

                var existente = await _unidadDeTrabajo.TRole.ObtenerEntidadAsync(r => r.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<ETRole>.Fail("El rol que intenta modificar no existe.");

                if (EsRolAdministrador(existente.Data) && !obDatos.Activo)
                    return Result<ETRole>.Fail("No se permite desactivar el rol de Administrador del sistema.");

                bool dup = await _unidadDeTrabajo.TRole.Consultar()
                    .AnyAsync(r => r.Id != obDatos.Id && r.Nombre == obDatos.Nombre);
                if (dup)
                    return Result<ETRole>.Fail($"Ya existe otro puesto/rol llamado '{obDatos.Nombre}'.");

                _unidadDeTrabajo.DiscardChanges();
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
