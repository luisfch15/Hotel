using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    public partial class FrmLogin : Form
    {
        private readonly UsuarioControlador _usuarioCtrl;
        private readonly ClienteControlador _clienteCtrl;
        private readonly SesionActual _sesion;

        public FrmLogin(
            UsuarioControlador usuarioCtrl,
            ClienteControlador clienteCtrl,
            SesionActual sesion)
        {
            InitializeComponent();
            _usuarioCtrl = usuarioCtrl;
            _clienteCtrl = clienteCtrl;
            _sesion = sesion;
        }

        private void MostrarCarga(string mensaje = "Procesando...")
        {
            lblLoading.Text = mensaje;
            pnlLoading.Visible = true;
            pnlLoading.BringToFront();
            Cursor = Cursors.WaitCursor;
        }

        private void OcultarCarga()
        {
            pnlLoading.Visible = false;
            Cursor = Cursors.Default;
        }

        private void chkMostrar_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkMostrar.Checked;
        }

        private async void btnIngresar_Click(object? sender, EventArgs e)
        {
            await IniciarSesionAsync();
        }

        private async void btnDemoAdmin_Click(object? sender, EventArgs e)
        {
            await AccesoRapidoAsync(true);
        }

        private async void btnDemoUsuario_Click(object? sender, EventArgs e)
        {
            await AccesoRapidoAsync(false);
        }

        private async Task IniciarSesionAsync()
        {
            lblError.Text = string.Empty;
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblError.Text = "Por favor ingresa tu usuario y contraseña.";
                return;
            }

            try
            {
                MostrarCarga("Verificando credenciales en Hotel.API...");
                var resp = await _usuarioCtrl.AutenticarAsync(txtUsuario.Text.Trim(), txtPassword.Text, _clienteCtrl);
                if (!resp.Success)
                {
                    lblError.Text = resp.Error;
                    return;
                }

                _sesion.Iniciar(resp.Data.Usuario, resp.Data.Rol, resp.Data.Cliente);
                DialogResult = DialogResult.OK;
                Close();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task AccesoRapidoAsync(bool comoAdmin)
        {
            lblError.Text = string.Empty;
            try
            {
                MostrarCarga(comoAdmin ? "Cargando perfil Administrador..." : "Cargando perfil Huésped...");

                var rolesResp = await _usuarioCtrl.ListarRolesAsync();
                var usersResp = await _usuarioCtrl.ListarUsuariosAsync();

                if (!rolesResp.Success || !usersResp.Success)
                {
                    lblError.Text = "No se pudo conectar con Hotel.API. Verifica que la API esté ejecutándose.";
                    return;
                }

                var roles = rolesResp.Data?.ToList() ?? new List<ETRole>();
                var users = usersResp.Data?.Where(u => u.Activo).ToList() ?? new List<ETUsuario>();

                bool EsRolAdmin(ETRole r) =>
                    (r.TipoInterfaz ?? "").Contains("Admin", StringComparison.OrdinalIgnoreCase) ||
                    (r.TipoInterfaz ?? "").Contains("Staff", StringComparison.OrdinalIgnoreCase) ||
                    (r.Nombre ?? "").Contains("Admin", StringComparison.OrdinalIgnoreCase) ||
                    (r.Nombre ?? "").Contains("Recep", StringComparison.OrdinalIgnoreCase);

                var rolElegido = roles.FirstOrDefault(r => comoAdmin ? EsRolAdmin(r) : !EsRolAdmin(r))
                    ?? new ETRole
                    {
                        Id = comoAdmin ? 1 : 4,
                        Nombre = comoAdmin ? "Administrador" : "Huésped",
                        TipoInterfaz = comoAdmin ? "Administrativa" : "Cliente",
                        Activo = true
                    };

                var userElegido = users.FirstOrDefault(u => u.RolId == rolElegido.Id)
                    ?? (comoAdmin
                        ? users.FirstOrDefault(u => !u.ClienteId.HasValue)
                        : users.FirstOrDefault(u => u.ClienteId.HasValue))
                    ?? new ETUsuario
                    {
                        Id = 0,
                        RolId = rolElegido.Id,
                        NombreUsuario = comoAdmin ? "admin" : "huesped",
                        Nombres = comoAdmin ? "Administrador" : "Huésped",
                        Apellidos = "Hotel",
                        Email = comoAdmin ? "admin@hotel.com" : "huesped@hotel.com",
                        Activo = true
                    };

                ETCliente? cliente = null;
                if (!comoAdmin)
                {
                    if (userElegido.ClienteId.HasValue && userElegido.ClienteId.Value > 0)
                    {
                        var cli = await _clienteCtrl.BuscarAsync(userElegido.ClienteId.Value);
                        cliente = cli.Data;
                    }
                    if (cliente == null)
                    {
                        var cliList = await _clienteCtrl.ListarAsync();
                        cliente = cliList.Data?.FirstOrDefault(c => c.Activo);
                    }
                }

                _sesion.Iniciar(userElegido, rolElegido, cliente);
                DialogResult = DialogResult.OK;
                Close();
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
