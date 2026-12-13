using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;
using Hotel.Dominio.DTO;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Interfaz.Controlador
{
    /// <summary>
    /// Controlador HTTP para cuentas de usuario, roles, autenticación y cambio de contraseña.
    /// </summary>
    public class UsuarioControlador : ApiClientBase
    {
        public UsuarioControlador(IConfiguration configuration) : base(configuration) { }

        public Task<Result<IEnumerable<ETUsuario>>> ListarUsuariosAsync()
            => GetAsync<IEnumerable<ETUsuario>>("Usuario/Listar");

        public Task<Result<IEnumerable<ETRole>>> ListarRolesAsync()
            => GetAsync<IEnumerable<ETRole>>("Role/Listar");

        public Task<Result<ETRole>> InsertarRolAsync(ETRole rol)
            => PostAsync<ETRole>("Role/Insertar", rol);

        public Task<Result<ETRole>> ModificarRolAsync(ETRole rol)
            => PutAsync<ETRole>("Role/Modificar", rol);

        public Task<Result<ETUsuario>> BuscarUsuarioAsync(int id)
            => GetAsync<ETUsuario>($"Usuario/Buscar/{id}");

        public Task<Result<ETUsuario>> InsertarUsuarioAsync(ETUsuario usuario)
            => PostAsync<ETUsuario>("Usuario/Insertar", usuario);

        public Task<Result<ETUsuario>> ModificarUsuarioAsync(ETUsuario usuario)
            => PutAsync<ETUsuario>("Usuario/Modificar", usuario);

        public Task<Result<bool>> EliminarUsuarioAsync(int id)
            => DeleteAsync<bool>($"Usuario/Eliminar/{id}");

        public Task<Result<bool>> CambiarPasswordAsync(int usuarioId, string passwordActual, string passwordNueva)
            => PostAsync<bool>("Usuario/CambiarPassword", new CambioPasswordDTO
            {
                UsuarioId = usuarioId,
                PasswordActual = passwordActual,
                PasswordNueva = passwordNueva
            });

        /// <summary>Autentica al usuario contra la API y carga su rol y perfil de cliente asociado si aplica.</summary>
        public async Task<Result<(ETUsuario Usuario, ETRole Rol, ETCliente? Cliente)>> AutenticarAsync(
            string nombreUsuario,
            string password,
            ClienteControlador clienteControlador)
        {
            var loginResp = await PostAsync<ETUsuario>("Usuario/Autenticar", new LoginRequestDTO
            {
                NombreUsuario = nombreUsuario,
                Password = password
            });

            if (!loginResp.Success || loginResp.Data == null)
                return Result<(ETUsuario, ETRole, ETCliente?)>.Fail(
                    string.IsNullOrWhiteSpace(loginResp.Error)
                        ? "No se pudo validar el inicio de sesión en la API."
                        : loginResp.Error);

            var usuario = loginResp.Data;

            var rolesResp = await ListarRolesAsync();
            if (!rolesResp.Success || rolesResp.Data == null)
                return Result<(ETUsuario, ETRole, ETCliente?)>.Fail(
                    string.IsNullOrWhiteSpace(rolesResp.Error)
                        ? "No se pudo consultar la configuración de puestos/roles."
                        : rolesResp.Error);

            var rol = rolesResp.Data.FirstOrDefault(r => r.Id == usuario.RolId);
            if (rol == null || !rol.Activo)
                return Result<(ETUsuario, ETRole, ETCliente?)>.Fail("El puesto/rol asignado a esta cuenta no existe o está inactivo.");

            ETCliente? cliente = null;
            if (usuario.ClienteId.HasValue && usuario.ClienteId.Value > 0)
            {
                var cliResp = await clienteControlador.BuscarAsync(usuario.ClienteId.Value);
                if (!cliResp.Success || cliResp.Data == null)
                    return Result<(ETUsuario, ETRole, ETCliente?)>.Fail(
                        "No se pudo cargar el perfil de cliente vinculado a esta cuenta. Intenta de nuevo.");
                cliente = cliResp.Data;
            }

            return Result<(ETUsuario, ETRole, ETCliente?)>.Ok((usuario, rol, cliente));
        }

        public static string GenerarHashPassword(string password)
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));
        }
    }
}
