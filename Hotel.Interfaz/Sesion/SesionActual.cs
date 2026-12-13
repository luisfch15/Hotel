using Hotel.Dominio.EntidadesTipadas;

namespace Hotel.Interfaz.Sesion
{
    public enum TipoPerfil
    {
        Cliente,
        Administrador,
        Recepcion,
        Cocina,
        Limpieza
    }

    /// <summary>
    /// Mantiene en memoria el usuario autenticado, su rol y los permisos de acceso a cada módulo del sistema.
    /// </summary>
    public class SesionActual
    {
        public ETUsuario? Usuario { get; private set; }
        public ETRole? Rol { get; private set; }
        public ETCliente? Cliente { get; private set; }

        public bool EstaAutenticado => Usuario != null && Rol != null;

        /// <summary>Determina el perfil operativo del usuario a partir del nombre y tipo de interfaz de su rol.</summary>
        public TipoPerfil Perfil
        {
            get
            {
                if (Rol == null) return TipoPerfil.Cliente;

                var tipo = (Rol.TipoInterfaz ?? string.Empty).Trim();
                var nombre = (Rol.Nombre ?? string.Empty).Trim();

                if (nombre.Contains("Cocin", StringComparison.OrdinalIgnoreCase)
                    || nombre.Contains("Chef", StringComparison.OrdinalIgnoreCase)
                    || nombre.Contains("Restaur", StringComparison.OrdinalIgnoreCase)
                    || nombre.Contains("Meser", StringComparison.OrdinalIgnoreCase)
                    || tipo.Contains("Cocin", StringComparison.OrdinalIgnoreCase)
                    || tipo.Contains("Restaur", StringComparison.OrdinalIgnoreCase))
                    return TipoPerfil.Cocina;

                if (nombre.Contains("Recep", StringComparison.OrdinalIgnoreCase)
                    || nombre.Contains("Front", StringComparison.OrdinalIgnoreCase)
                    || tipo.Contains("Recep", StringComparison.OrdinalIgnoreCase))
                    return TipoPerfil.Recepcion;

                if (nombre.Contains("Limpiez", StringComparison.OrdinalIgnoreCase)
                    || nombre.Contains("Camarer", StringComparison.OrdinalIgnoreCase)
                    || nombre.Contains("House", StringComparison.OrdinalIgnoreCase)
                    || nombre.Contains("Manten", StringComparison.OrdinalIgnoreCase)
                    || tipo.Contains("Limpiez", StringComparison.OrdinalIgnoreCase))
                    return TipoPerfil.Limpieza;

                if (nombre.Contains("Admin", StringComparison.OrdinalIgnoreCase)
                    || nombre.Contains("Gerent", StringComparison.OrdinalIgnoreCase)
                    || nombre.Contains("Direct", StringComparison.OrdinalIgnoreCase)
                    || nombre.Contains("Super", StringComparison.OrdinalIgnoreCase)
                    || tipo.Contains("Admin", StringComparison.OrdinalIgnoreCase)
                    || tipo.Contains("Staff", StringComparison.OrdinalIgnoreCase)
                    || tipo.Contains("Escritorio", StringComparison.OrdinalIgnoreCase))
                    return TipoPerfil.Administrador;

                return TipoPerfil.Cliente;
            }
        }

        // Identificación rápida por puesto
        public bool EsAdministrador => Perfil == TipoPerfil.Administrador;
        public bool EsRecepcion => Perfil == TipoPerfil.Recepcion;
        public bool EsCocina => Perfil == TipoPerfil.Cocina;
        public bool EsLimpieza => Perfil == TipoPerfil.Limpieza;
        public bool EsCliente => Perfil == TipoPerfil.Cliente;

        // Permisos explícitos por módulo
        public bool PuedeVerDashboard => EsAdministrador || EsRecepcion;
        public bool PuedeVerHabitaciones => EsAdministrador || EsRecepcion || EsLimpieza;
        public bool PuedeVerTiposTarifas => EsAdministrador;
        public bool PuedeVerClientes => EsAdministrador || EsRecepcion;
        public bool PuedeVerReservaciones => EsAdministrador || EsRecepcion || EsCliente;
        public bool PuedeGestionarTodasReservaciones => EsAdministrador || EsRecepcion;
        public bool PuedeHacerCheckInOut => EsAdministrador || EsRecepcion;
        public bool PuedeVerCocina => EsAdministrador || EsCocina;
        public bool PuedeVerReportes => EsAdministrador;
        public bool PuedeGestionarPersonal => EsAdministrador;
        public bool PuedeVerMiEstadia => EsCliente;
        public bool PuedePedirRestaurante => EsCliente;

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
