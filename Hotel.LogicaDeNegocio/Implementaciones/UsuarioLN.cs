using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.InterfazAD;
using Hotel.Dominio.InterfazLN;
using Hotel.Utilitario;

namespace Hotel.LogicaDeNegocio.Implementaciones
{
    /// <summary>
    /// Gestiona cuentas de usuario, autenticación, cifrado de contraseñas con SHA-256 y protección del último administrador activo.
    /// </summary>
    public class UsuarioLN : BaseLN<UsuarioLN>, IUsuarioLN
    {
        public UsuarioLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<UsuarioLN> logger) : base(unidadDeTrabajo, mapper, logger)
        {
        }

        /// <summary>
        /// Limpia el hash de contraseña antes de devolver el DTO fuera de la capa de negocio.
        /// </summary>
        private static ETUsuario? Sanitizar(ETUsuario? dto)
        {
            if (dto != null) dto.PasswordHash = string.Empty;
            return dto;
        }

        private static IEnumerable<ETUsuario> SanitizarLista(IEnumerable<ETUsuario> lista)
        {
            var res = lista.ToList();
            foreach (var u in res) u.PasswordHash = string.Empty;
            return res;
        }

        private static bool EsSha256Hex(string valor)
            => valor.Length == 64 && Regex.IsMatch(valor, "^[0-9a-fA-F]{64}$");

        private static bool EsSha256Base64(string valor)
            => valor.Length == 44 && valor.EndsWith("=", StringComparison.Ordinal) && Regex.IsMatch(valor, "^[A-Za-z0-9+/]{43}=$");

        private static string GenerarHashSha256(string texto)
            => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(texto)));

        /// <summary>
        /// Valida la contraseña ingresada contra el hash SHA-256 (Hex o Base64) almacenado, o texto plano heredado.
        /// </summary>
        private static bool VerificarPasswordServidor(string ingresada, string? almacenada)
        {
            if (string.IsNullOrEmpty(ingresada) || string.IsNullOrEmpty(almacenada))
                return false;

            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(ingresada));
            var hex = Convert.ToHexString(bytes);
            var b64 = Convert.ToBase64String(bytes);

            if (string.Equals(hex, almacenada, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(b64, almacenada, StringComparison.Ordinal))
            {
                return true;
            }

            // Compatibilidad únicamente con claves heredadas en texto plano (nunca aceptar un hash pegado directamente)
            if (!EsSha256Hex(almacenada) && !EsSha256Base64(almacenada))
                return string.Equals(ingresada, almacenada, StringComparison.Ordinal);

            return false;
        }

        private static string? ValidarDatosBasicosUsuario(ETUsuario obDatos, bool esNuevo)
        {
            if (string.IsNullOrWhiteSpace(obDatos.NombreUsuario) ||
                string.IsNullOrWhiteSpace(obDatos.Nombres) ||
                string.IsNullOrWhiteSpace(obDatos.Apellidos) ||
                string.IsNullOrWhiteSpace(obDatos.Email))
            {
                return "Nombre de usuario, nombres, apellidos y correo electrónico son obligatorios.";
            }

            obDatos.NombreUsuario = obDatos.NombreUsuario.Trim();
            obDatos.Nombres = obDatos.Nombres.Trim();
            obDatos.Apellidos = obDatos.Apellidos.Trim();
            obDatos.Email = obDatos.Email.Trim();
            obDatos.Telefono = string.IsNullOrWhiteSpace(obDatos.Telefono) ? null : obDatos.Telefono.Trim();

            if (obDatos.NombreUsuario.Any(char.IsWhiteSpace))
                return "El nombre de usuario no puede contener espacios.";

            if (obDatos.NombreUsuario.Length > 50)
                return "El nombre de usuario no puede exceder 50 caracteres.";

            if (obDatos.Nombres.Length > 100 || obDatos.Apellidos.Length > 100)
                return "Nombres y apellidos no pueden exceder 100 caracteres.";

            if (obDatos.Email.Length > 150 || !Regex.IsMatch(obDatos.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return "El formato del correo electrónico no es válido (máx. 150 caracteres).";

            if (obDatos.Telefono != null && obDatos.Telefono.Length > 30)
                return "El teléfono no puede exceder 30 caracteres.";

            if (obDatos.RolId <= 0)
                return "Debe asignar un puesto/rol válido al usuario.";

            if (esNuevo)
            {
                if (string.IsNullOrWhiteSpace(obDatos.PasswordHash) || obDatos.PasswordHash.Length < 4)
                    return "La contraseña es obligatoria y debe tener al menos 4 caracteres.";
                if (obDatos.PasswordHash.Length > 256)
                    return "La contraseña excede el límite permitido.";
            }
            else if (!string.IsNullOrEmpty(obDatos.PasswordHash))
            {
                if (string.IsNullOrWhiteSpace(obDatos.PasswordHash) || obDatos.PasswordHash.Length < 4)
                    return "La nueva contraseña debe tener al menos 4 caracteres no vacíos.";
                if (obDatos.PasswordHash.Length > 256)
                    return "La contraseña excede el límite permitido.";
            }

            return null;
        }

        /// <summary>
        /// Determina si el usuario indicado es el único administrador activo restante en el sistema.
        /// </summary>
        private async Task<bool> EsUltimoAdminActivoAsync(int usuarioId)
        {
            var rolesAdminIds = await _unidadDeTrabajo.TRole.Consultar()
                .Where(r => r.Activo && r.Nombre.Contains("Admin"))
                .Select(r => r.Id)
                .ToListAsync();

            if (rolesAdminIds.Count == 0) return false;

            int otrosAdminsActivos = await _unidadDeTrabajo.TUsuario.Consultar()
                .CountAsync(u => u.Id != usuarioId && u.Activo && rolesAdminIds.Contains(u.RolId));

            return otrosAdminsActivos == 0;
        }

        /// <summary>
        /// Autentica un usuario activo con rol vigente por nombre de usuario o correo, verifica su contraseña y actualiza el último acceso.
        /// </summary>
        public async Task<Result<ETUsuario>> AutenticarAsync(string nombreUsuarioOEmail, string password)
        {
            Result<ETUsuario> resultado = new Result<ETUsuario>();
            try
            {
                if (string.IsNullOrWhiteSpace(nombreUsuarioOEmail) || string.IsNullOrEmpty(password))
                    return Result<ETUsuario>.Fail("Debes ingresar usuario y contraseña.");

                var clave = nombreUsuarioOEmail.Trim().ToLower();
                var userResp = await _unidadDeTrabajo.TUsuario.ObtenerEntidadAsync(
                    u => u.NombreUsuario.ToLower() == clave || u.Email.ToLower() == clave,
                    new List<string> { "Rol" });

                if (!userResp.Success)
                    return Result<ETUsuario>.Fail(userResp.Error);

                var usuario = userResp.Data;
                if (usuario == null || !usuario.Activo)
                    return Result<ETUsuario>.Fail("Usuario no encontrado o inactivo.");

                if (usuario.Rol == null || !usuario.Rol.Activo)
                    return Result<ETUsuario>.Fail("El puesto/rol asignado a esta cuenta se encuentra inactivo.");

                if (!VerificarPasswordServidor(password, usuario.PasswordHash))
                    return Result<ETUsuario>.Fail("Contraseña incorrecta.");

                usuario.UltimoAcceso = DateTime.Now;
                await _unidadDeTrabajo.TUsuario.ModificarAsync(usuario);

                resultado.Data = Sanitizar(_mapper.Map<ETUsuario>(usuario));
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al autenticar usuario: {Mensaje}", ex.Message);
                resultado.Error = "Error al autenticar usuario : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Verifica la contraseña actual del usuario y actualiza su credencial almacenándola como hash SHA-256.
        /// </summary>
        public async Task<Result<bool>> CambiarPasswordAsync(int usuarioId, string passwordActual, string passwordNueva)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                if (usuarioId <= 0)
                    return Result<bool>.Fail("Debe indicar un identificador de usuario válido.");

                if (string.IsNullOrEmpty(passwordActual))
                    return Result<bool>.Fail("Debes ingresar tu contraseña actual.");

                if (string.IsNullOrWhiteSpace(passwordNueva) || passwordNueva.Length < 4)
                    return Result<bool>.Fail("La nueva contraseña debe tener al menos 4 caracteres.");

                var userResp = await _unidadDeTrabajo.TUsuario.ObtenerEntidadAsync(u => u.Id == usuarioId);
                if (userResp.Data == null || !userResp.Data.Activo)
                    return Result<bool>.Fail("El usuario no existe o está inactivo.");

                if (!VerificarPasswordServidor(passwordActual, userResp.Data.PasswordHash))
                    return Result<bool>.Fail("La contraseña actual es incorrecta.");

                userResp.Data.PasswordHash = GenerarHashSha256(passwordNueva);
                var modResp = await _unidadDeTrabajo.TUsuario.ModificarAsync(userResp.Data);
                if (!modResp.Success) return Result<bool>.Fail(modResp.Error);

                resultado.Data = true;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al cambiar contraseña: {Mensaje}", ex.Message);
                resultado.Error = "Error al cambiar contraseña : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<ETUsuario>> BuscarAsync(ETUsuario obDatos)
        {
            Result<ETUsuario> resultado = new Result<ETUsuario>();
            try
            {
                var resp = await _unidadDeTrabajo.TUsuario.ObtenerEntidadAsync(u => u.Id == obDatos.Id);
                if (!resp.Success) return Result<ETUsuario>.Fail(resp.Error);
                resultado.Data = Sanitizar(_mapper.Map<ETUsuario>(resp.Data));
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al buscar usuario: {Mensaje}", ex.Message);
                resultado.Error = "Error al buscar usuario : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Elimina una cuenta impidiendo borrar al último administrador activo o usuarios con historial operativo.
        /// </summary>
        public async Task<Result<bool>> EliminarAsync(ETUsuario obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<bool>.Fail("Debe indicar un identificador de usuario válido.");

                var existente = await _unidadDeTrabajo.TUsuario.ObtenerEntidadAsync(
                    u => u.Id == obDatos.Id,
                    new List<string> { "Rol" });
                if (existente.Data == null)
                    return Result<bool>.Fail("El usuario no existe.");

                if (existente.Data.Rol != null &&
                    existente.Data.Rol.Nombre.Contains("Admin", StringComparison.OrdinalIgnoreCase) &&
                    await EsUltimoAdminActivoAsync(obDatos.Id))
                {
                    return Result<bool>.Fail("No se puede eliminar al último administrador activo del sistema.");
                }

                bool tieneReservas = await _unidadDeTrabajo.TReservacione.Consultar().AnyAsync(r => r.UsuarioRegistroId == obDatos.Id);
                bool tienePagos = await _unidadDeTrabajo.TPago.Consultar().AnyAsync(p => p.UsuarioRegistroId == obDatos.Id);
                bool tieneFacturas = await _unidadDeTrabajo.TFactura.Consultar().AnyAsync(f => f.UsuarioEmisorId == obDatos.Id);
                bool tienePedidos = await _unidadDeTrabajo.TPedidosRestaurante.Consultar().AnyAsync(p => p.UsuarioSolicitanteId == obDatos.Id);
                bool tieneConsumos = await _unidadDeTrabajo.TConsumosAdicionale.Consultar().AnyAsync(c => c.UsuarioRegistroId == obDatos.Id);

                if (tieneReservas || tienePagos || tieneFacturas || tienePedidos || tieneConsumos)
                    return Result<bool>.Fail("No se puede eliminar esta cuenta porque tiene historial operativo (reservaciones, pagos, facturas o pedidos). Desactívala en su lugar.");

                var resp = await _unidadDeTrabajo.TUsuario.EliminarAsync(existente.Data);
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

        /// <summary>
        /// Registra un usuario validando rol activo, unicidad de usuario/correo/cliente, aplica hash SHA-256 a la contraseña y sanitiza la respuesta.
        /// </summary>
        public async Task<Result<ETUsuario>> InsertarAsync(ETUsuario obDatos)
        {
            Result<ETUsuario> resultado = new Result<ETUsuario>();
            try
            {
                var errorVal = ValidarDatosBasicosUsuario(obDatos, esNuevo: true);
                if (errorVal != null)
                    return Result<ETUsuario>.Fail(errorVal);

                var rolResp = await _unidadDeTrabajo.TRole.ObtenerEntidadAsync(r => r.Id == obDatos.RolId);
                if (rolResp.Data == null || !rolResp.Data.Activo)
                    return Result<ETUsuario>.Fail("El puesto/rol seleccionado no existe o está inactivo.");

                if (obDatos.ClienteId.HasValue)
                {
                    bool cliExiste = await _unidadDeTrabajo.TCliente.Consultar().AnyAsync(c => c.Id == obDatos.ClienteId.Value);
                    if (!cliExiste)
                        return Result<ETUsuario>.Fail("El cliente asociado al usuario no existe.");

                    bool cliDup = await _unidadDeTrabajo.TUsuario.Consultar().AnyAsync(u => u.ClienteId == obDatos.ClienteId);
                    if (cliDup)
                        return Result<ETUsuario>.Fail("Este cliente ya tiene una cuenta de usuario asociada.");
                }

                bool dupUser = await _unidadDeTrabajo.TUsuario.Consultar().AnyAsync(u => u.NombreUsuario == obDatos.NombreUsuario);
                if (dupUser)
                    return Result<ETUsuario>.Fail($"El nombre de usuario '{obDatos.NombreUsuario}' ya está en uso.");

                bool dupEmail = await _unidadDeTrabajo.TUsuario.Consultar().AnyAsync(u => u.Email == obDatos.Email);
                if (dupEmail)
                    return Result<ETUsuario>.Fail($"El correo '{obDatos.Email}' ya está registrado en otra cuenta.");

                if (!EsSha256Hex(obDatos.PasswordHash))
                    obDatos.PasswordHash = GenerarHashSha256(obDatos.PasswordHash);

                if (obDatos.FechaRegistro == default)
                    obDatos.FechaRegistro = DateTime.Now;

                var entidad = _mapper.Map<Usuario>(obDatos);
                var resp = await _unidadDeTrabajo.TUsuario.InsertarAsync(entidad);
                if (!resp.Success) return Result<ETUsuario>.Fail(resp.Error);
                resultado.Data = Sanitizar(_mapper.Map<ETUsuario>(resp.Data));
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
                resultado.Data = SanitizarLista(_mapper.Map<IEnumerable<ETUsuario>>(resp.Data));
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al listar usuarios: {Mensaje}", ex.Message);
                resultado.Error = "Error al listar usuarios : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Modifica un usuario protegiendo al último administrador activo frente a desactivación o cambio de rol y re-hasheando la contraseña solo si cambia.
        /// </summary>
        public async Task<Result<ETUsuario>> ModificarAsync(ETUsuario obDatos)
        {
            Result<ETUsuario> resultado = new Result<ETUsuario>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<ETUsuario>.Fail("Debe indicar un identificador de usuario válido.");

                var errorVal = ValidarDatosBasicosUsuario(obDatos, esNuevo: false);
                if (errorVal != null)
                    return Result<ETUsuario>.Fail(errorVal);

                var existente = await _unidadDeTrabajo.TUsuario.ObtenerEntidadAsync(
                    u => u.Id == obDatos.Id,
                    new List<string> { "Rol" });
                if (existente.Data == null)
                    return Result<ETUsuario>.Fail("El usuario que intenta modificar no existe.");

                var rolResp = await _unidadDeTrabajo.TRole.ObtenerEntidadAsync(r => r.Id == obDatos.RolId);
                if (rolResp.Data == null || !rolResp.Data.Activo)
                    return Result<ETUsuario>.Fail("El puesto/rol seleccionado no existe o está inactivo.");

                bool eraAdmin = existente.Data.Rol != null &&
                                existente.Data.Rol.Nombre.Contains("Admin", StringComparison.OrdinalIgnoreCase);
                bool seguiraSiendoAdmin = rolResp.Data.Nombre.Contains("Admin", StringComparison.OrdinalIgnoreCase);
                if (eraAdmin && (!obDatos.Activo || !seguiraSiendoAdmin) && await EsUltimoAdminActivoAsync(obDatos.Id))
                {
                    return Result<ETUsuario>.Fail("No se puede desactivar ni cambiar de puesto al último administrador activo del sistema.");
                }

                bool dupUser = await _unidadDeTrabajo.TUsuario.Consultar().AnyAsync(u =>
                    u.Id != obDatos.Id && u.NombreUsuario == obDatos.NombreUsuario);
                if (dupUser)
                    return Result<ETUsuario>.Fail("Ese nombre de usuario ya está en uso.");

                bool dupEmail = await _unidadDeTrabajo.TUsuario.Consultar().AnyAsync(u =>
                    u.Id != obDatos.Id && u.Email == obDatos.Email);
                if (dupEmail)
                    return Result<ETUsuario>.Fail("Otro usuario ya está registrado con ese correo electrónico.");

                if (obDatos.ClienteId.HasValue)
                {
                    bool cliDup = await _unidadDeTrabajo.TUsuario.Consultar().AnyAsync(u =>
                        u.Id != obDatos.Id && u.ClienteId == obDatos.ClienteId);
                    if (cliDup)
                        return Result<ETUsuario>.Fail("Ese cliente ya está vinculado a otra cuenta de usuario.");
                }

                // Preservar contraseña actual si no se envió una nueva
                if (string.IsNullOrWhiteSpace(obDatos.PasswordHash))
                    obDatos.PasswordHash = existente.Data.PasswordHash;
                else if (!EsSha256Hex(obDatos.PasswordHash))
                    obDatos.PasswordHash = GenerarHashSha256(obDatos.PasswordHash);

                if (obDatos.FechaRegistro == default)
                    obDatos.FechaRegistro = existente.Data.FechaRegistro;

                _unidadDeTrabajo.DiscardChanges();
                var entidad = _mapper.Map<Usuario>(obDatos);
                var resp = await _unidadDeTrabajo.TUsuario.ModificarAsync(entidad);
                if (!resp.Success) return Result<ETUsuario>.Fail(resp.Error);
                resultado.Data = Sanitizar(_mapper.Map<ETUsuario>(resp.Data));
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
                resultado.Data = SanitizarLista(_mapper.Map<IEnumerable<ETUsuario>>(resp.Data));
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
