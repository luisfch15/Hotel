using Microsoft.Extensions.DependencyInjection;
using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    /// <summary>
    /// Pantalla de inicio de sesión para autenticar cuentas y abrir el registro de nuevos huéspedes.
    /// Acceso público para todos los roles antes de ingresar al sistema.
    /// </summary>
    public partial class FrmLogin : Form
    {
        private readonly UsuarioControlador _usuarioCtrl;
        private readonly ClienteControlador _clienteCtrl;
        private readonly SesionActual _sesion;
        private readonly IServiceProvider _serviceProvider;
        private bool _ocupado;

        public FrmLogin(
            UsuarioControlador usuarioCtrl,
            ClienteControlador clienteCtrl,
            SesionActual sesion,
            IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _usuarioCtrl = usuarioCtrl;
            _clienteCtrl = clienteCtrl;
            _sesion = sesion;
            _serviceProvider = serviceProvider;
        }

        private void MostrarCarga(string mensaje = "Procesando...")
        {
            _ocupado = true;
            AcceptButton = null;
            btnIngresar.Enabled = false;
            btnRegistrarse.Enabled = false;
            lblLoading.Text = mensaje;
            pnlLoading.Visible = true;
            pnlLoading.BringToFront();
            Cursor = Cursors.WaitCursor;
        }

        private void OcultarCarga()
        {
            _ocupado = false;
            if (IsDisposed) return;
            pnlLoading.Visible = false;
            btnIngresar.Enabled = true;
            btnRegistrarse.Enabled = true;
            AcceptButton = btnIngresar;
            Cursor = Cursors.Default;
        }

        // Impide cerrar la ventana mientras una solicitud de autenticación está en curso
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_ocupado && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                return;
            }
            base.OnFormClosing(e);
        }

        private void chkMostrar_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkMostrar.Checked;
        }

        private async void btnIngresar_Click(object? sender, EventArgs e)
        {
            await IniciarSesionAsync();
        }

        private void btnRegistrarse_Click(object? sender, EventArgs e)
        {
            if (_ocupado) return;
            lblError.Text = string.Empty;
            using var frmRegistro = _serviceProvider.GetRequiredService<FrmRegistroCliente>();
            if (frmRegistro.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(frmRegistro.NombreUsuarioRegistrado))
            {
                txtUsuario.Text = frmRegistro.NombreUsuarioRegistrado;
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        /// <summary>
        /// Valida las credenciales contra la API e inicializa la sesión activa si el acceso es exitoso.
        /// </summary>
        private async Task IniciarSesionAsync()
        {
            if (_ocupado) return;
            lblError.Text = string.Empty;
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblError.Text = "Por favor ingresa tu usuario y contraseña.";
                return;
            }

            try
            {
                MostrarCarga("Verificando credenciales...");
                var resp = await _usuarioCtrl.AutenticarAsync(txtUsuario.Text.Trim(), txtPassword.Text, _clienteCtrl);
                if (IsDisposed) return;

                if (!resp.Success)
                {
                    lblError.Text = resp.Error;
                    return;
                }

                _sesion.Iniciar(resp.Data.Usuario, resp.Data.Rol, resp.Data.Cliente);
                _ocupado = false;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                if (!IsDisposed) lblError.Text = $"Ocurrió un error inesperado: {ex.Message}";
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
