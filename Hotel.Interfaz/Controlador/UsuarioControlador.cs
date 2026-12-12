using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Interfaz.Controlador
{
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

        public async Task<Result<(ETUsuario Usuario, ETRole Rol, ETCliente? Cliente)>> AutenticarAsync(
            string nombreUsuario,
            string password,
            ClienteControlador clienteControlador)
        {
            var usuariosResp = await ListarUsuariosAsync();
            if (!usuariosResp.Success || usuariosResp.Data == null)
                return Result<(ETUsuario, ETRole, ETCliente?)>.Fail(
                    string.IsNullOrWhiteSpace(usuariosResp.Error)
                        ? "No se pudo consultar la lista de usuarios en la API."
                        : usuariosResp.Error);

            var usuario = usuariosResp.Data.FirstOrDefault(u =>
                u.Activo &&
                (string.Equals(u.NombreUsuario, nombreUsuario, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(u.Email, nombreUsuario, StringComparison.OrdinalIgnoreCase)));

            if (usuario == null)
                return Result<(ETUsuario, ETRole, ETCliente?)>.Fail("Usuario no encontrado o inactivo.");

            if (!VerificarPassword(password, usuario.PasswordHash))
                return Result<(ETUsuario, ETRole, ETCliente?)>.Fail("Contraseña incorrecta.");

            var rolesResp = await ListarRolesAsync();
            var rol = rolesResp.Data?.FirstOrDefault(r => r.Id == usuario.RolId)
                ?? new ETRole { Id = usuario.RolId, Nombre = "Usuario", TipoInterfaz = "Cliente", Activo = true };

            ETCliente? cliente = null;
            if (usuario.ClienteId.HasValue && usuario.ClienteId.Value > 0)
            {
                var cliResp = await clienteControlador.BuscarAsync(usuario.ClienteId.Value);
                if (cliResp.Success)
                    cliente = cliResp.Data;
            }

            return Result<(ETUsuario, ETRole, ETCliente?)>.Ok((usuario, rol, cliente));
        }

        public static bool VerificarPassword(string ingresada, string? almacenada)
        {
            if (string.IsNullOrEmpty(almacenada)) return false;
            if (string.Equals(ingresada, almacenada, StringComparison.Ordinal)) return true;

            // Compatibilidad si la BD guarda SHA-256 en hex (mayúsculas o minúsculas) o Base64
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(ingresada));
            var hex = Convert.ToHexString(bytes);
            var b64 = Convert.ToBase64String(bytes);

            return string.Equals(hex, almacenada, StringComparison.OrdinalIgnoreCase)
                || string.Equals(b64, almacenada, StringComparison.Ordinal);
        }

        public static string GenerarHashPassword(string password)
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));
        }
    }
}
