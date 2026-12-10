using Hotel.Dominio.EntidadesTipadas;

namespace Hotel.Interfaz.Sesion
{
    public class SesionActual
    {
        public ETUsuario? Usuario { get; private set; }
        public ETRole? Rol { get; private set; }
        public ETCliente? Cliente { get; private set; }

        public bool EstaAutenticado => Usuario != null && Rol != null;

        public bool EsAdministrador
        {
            get
            {
                if (Rol == null) return false;
                var tipo = (Rol.TipoInterfaz ?? string.Empty).Trim();
                var nombre = (Rol.Nombre ?? string.Empty).Trim();
                return tipo.Contains("Admin", StringComparison.OrdinalIgnoreCase)
                    || tipo.Contains("Staff", StringComparison.OrdinalIgnoreCase)
                    || tipo.Contains("Recep", StringComparison.OrdinalIgnoreCase)
                    || tipo.Contains("Escritorio", StringComparison.OrdinalIgnoreCase)
                    || nombre.Contains("Admin", StringComparison.OrdinalIgnoreCase)
                    || nombre.Contains("Recep", StringComparison.OrdinalIgnoreCase)
                    || nombre.Contains("Gerente", StringComparison.OrdinalIgnoreCase)
                    || nombre.Contains("Cocin", StringComparison.OrdinalIgnoreCase)
                    || nombre.Contains("Chef", StringComparison.OrdinalIgnoreCase);
            }
        }

        public bool EsCocina
        {
            get
            {
                if (Rol == null) return false;
                var tipo = (Rol.TipoInterfaz ?? string.Empty).Trim();
                var nombre = (Rol.Nombre ?? string.Empty).Trim();
                return nombre.Contains("Cocin", StringComparison.OrdinalIgnoreCase)
                    || nombre.Contains("Chef", StringComparison.OrdinalIgnoreCase)
                    || tipo.Contains("Cocin", StringComparison.OrdinalIgnoreCase);
            }
        }

        public string NombreCompleto => Usuario == null
            ? "Invitado"
            : $"{Usuario.Nombres} {Usuario.Apellidos}".Trim();

        public string NombreRol => Rol?.Nombre ?? "Usuario";

        public void Iniciar(ETUsuario usuario, ETRole rol, ETCliente? cliente = null)
        {
            Usuario = usuario;
            Rol = rol;
            Cliente = cliente;
        }

        public void Cerrar()
        {
            Usuario = null;
            Rol = null;
            Cliente = null;
        }
    }
}
