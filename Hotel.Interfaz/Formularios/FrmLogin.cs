using Microsoft.Extensions.DependencyInjection;
using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    public partial class FrmLogin : Form
    {
        private readonly UsuarioControlador _usuarioCtrl;
        private readonly ClienteControlador _clienteCtrl;
        private readonly SesionActual _sesion;
        private readonly IServiceProvider _serviceProvider;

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

        private void btnRegistrarse_Click(object? sender, EventArgs e)
        {
            lblError.Text = string.Empty;
            using var frmRegistro = _serviceProvider.GetRequiredService<FrmRegistroCliente>();
            if (frmRegistro.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(frmRegistro.NombreUsuarioRegistrado))
            {
                txtUsuario.Text = frmRegistro.NombreUsuarioRegistrado;
                txtPassword.Clear();
                txtPassword.Focus();
            }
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
                MostrarCarga("Verificando credenciales...");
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
    }
}
