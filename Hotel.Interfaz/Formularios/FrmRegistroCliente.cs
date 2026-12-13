using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Controlador;

namespace Hotel.Interfaz.Formularios
{
    /// <summary>
    /// Modal de autorregistro que crea el perfil del huésped y su cuenta de usuario vinculada.
    /// Utilizado por clientes nuevos desde la pantalla de inicio de sesión.
    /// </summary>
    public partial class FrmRegistroCliente : Form
    {
        private readonly UsuarioControlador _usuarioCtrl;
        private readonly ClienteControlador _clienteCtrl;
        private bool _ocupado;

        public string? NombreUsuarioRegistrado { get; private set; }

        public FrmRegistroCliente(
            UsuarioControlador usuarioCtrl,
            ClienteControlador clienteCtrl)
        {
            InitializeComponent();
            _usuarioCtrl = usuarioCtrl;
            _clienteCtrl = clienteCtrl;
            cboTipoDoc.SelectedIndex = 0;
            dtpNacimiento.MaxDate = DateTime.Today;
            dtpNacimiento.Value = DateTime.Today.AddYears(-25);
        }

        private void MostrarCarga(string mensaje = "Procesando...")
        {
            _ocupado = true;
            AcceptButton = null;
            CancelButton = null;
            btnRegistrar.Enabled = false;
            btnCancelar.Enabled = false;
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
            btnRegistrar.Enabled = true;
            btnCancelar.Enabled = true;
            AcceptButton = btnRegistrar;
            CancelButton = btnCancelar;
            Cursor = Cursors.Default;
        }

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
            bool ocultar = !chkMostrar.Checked;
            txtPassword.UseSystemPasswordChar = ocultar;
            txtConfirmar.UseSystemPasswordChar = ocultar;
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            if (_ocupado) return;
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private async void btnRegistrar_Click(object? sender, EventArgs e)
        {
            await RegistrarAsync();
        }

        // Determina si un rol corresponde a personal interno para excluirlo del autorregistro público
        private static bool EsRolAdmin(ETRole r)
        {
            var tipo = (r.TipoInterfaz ?? string.Empty).Trim();
            var nombre = (r.Nombre ?? string.Empty).Trim();
            return tipo.Contains("Admin", StringComparison.OrdinalIgnoreCase)
                || tipo.Contains("Staff", StringComparison.OrdinalIgnoreCase)
                || tipo.Contains("Recep", StringComparison.OrdinalIgnoreCase)
                || tipo.Contains("Escritorio", StringComparison.OrdinalIgnoreCase)
                || tipo.Contains("Cocina", StringComparison.OrdinalIgnoreCase)
                || tipo.Contains("Limpieza", StringComparison.OrdinalIgnoreCase)
                || nombre.Contains("Admin", StringComparison.OrdinalIgnoreCase)
                || nombre.Contains("Recep", StringComparison.OrdinalIgnoreCase)
                || nombre.Contains("Gerente", StringComparison.OrdinalIgnoreCase)
                || nombre.Contains("Cocin", StringComparison.OrdinalIgnoreCase)
                || nombre.Contains("Limpiez", StringComparison.OrdinalIgnoreCase)
                || nombre.Contains("Manten", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Valida los datos del formulario, comprueba unicidad y registra el cliente junto con su usuario.
        /// </summary>
        private async Task RegistrarAsync()
        {
            if (_ocupado) return;
            lblError.Text = string.Empty;

            var numDoc = txtNumDoc.Text.Trim();
            var nombres = txtNombres.Text.Trim();
            var apellidos = txtApellidos.Text.Trim();
            var nacionalidad = string.IsNullOrWhiteSpace(txtNacionalidad.Text) ? "Costarricense" : txtNacionalidad.Text.Trim();
            var email = txtEmail.Text.Trim();
            var telefono = txtTelefono.Text.Trim();
            var direccion = txtDireccion.Text.Trim();
            var nombreUsuario = txtUsuario.Text.Trim();
            var password = txtPassword.Text;
            var confirmar = txtConfirmar.Text;

            if (string.IsNullOrWhiteSpace(numDoc) ||
                string.IsNullOrWhiteSpace(nombres) ||
                string.IsNullOrWhiteSpace(apellidos) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(telefono) ||
                string.IsNullOrWhiteSpace(nombreUsuario) ||
                string.IsNullOrWhiteSpace(password))
            {
                lblError.Text = "Completa todos los campos obligatorios (*).";
                return;
            }

            if (numDoc.Length < 4)
            {
                lblError.Text = "El número de documento debe tener al menos 4 caracteres.";
                return;
            }

            if (!Regex.IsMatch(telefono, @"^[\d\s+\-()]{7,30}$"))
            {
                lblError.Text = "Ingresa un número de teléfono válido (mínimo 7 dígitos).";
                return;
            }

            if (nombreUsuario.Any(char.IsWhiteSpace))
            {
                lblError.Text = "El nombre de usuario no puede contener espacios.";
                return;
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                lblError.Text = "El formato del correo electrónico no es válido.";
                return;
            }

            if (string.IsNullOrWhiteSpace(password) || password.Length < 4)
            {
                lblError.Text = "La contraseña debe tener al menos 4 caracteres.";
                return;
            }

            if (password != confirmar)
            {
                lblError.Text = "Las contraseñas no coinciden.";
                return;
            }

            try
            {
                MostrarCarga("Validando disponibilidad...");

                // Resolución del rol de cliente activo y validación de duplicados antes de insertar
                var rolesResp = await _usuarioCtrl.ListarRolesAsync();
                if (!rolesResp.Success || rolesResp.Data == null)
                {
                    lblError.Text = "No se pudo conectar con el servicio para obtener los roles.";
                    return;
                }

                var rolesActivos = rolesResp.Data.Where(r => r.Activo).ToList();
                var rolCliente = rolesActivos.FirstOrDefault(r =>
                        !EsRolAdmin(r) &&
                        ((r.Nombre ?? string.Empty).Contains("Cliente", StringComparison.OrdinalIgnoreCase) ||
                         (r.Nombre ?? string.Empty).Contains("Huésped", StringComparison.OrdinalIgnoreCase) ||
                         (r.Nombre ?? string.Empty).Contains("Huesped", StringComparison.OrdinalIgnoreCase) ||
                         (r.TipoInterfaz ?? string.Empty).Contains("Cliente", StringComparison.OrdinalIgnoreCase)))
                    ?? rolesActivos.FirstOrDefault(r => !EsRolAdmin(r));

                if (rolCliente == null)
                {
                    lblError.Text = "No se encontró un rol de Cliente activo en el sistema.";
                    return;
                }

                var usuariosResp = await _usuarioCtrl.ListarUsuariosAsync();
                if (!usuariosResp.Success)
                {
                    lblError.Text = string.IsNullOrWhiteSpace(usuariosResp.Error)
                        ? "No se pudo verificar el nombre de usuario."
                        : usuariosResp.Error;
                    return;
                }

                var usuarios = usuariosResp.Data?.ToList() ?? new List<ETUsuario>();
                if (usuarios.Any(u => string.Equals(u.NombreUsuario, nombreUsuario, StringComparison.OrdinalIgnoreCase)))
                {
                    lblError.Text = "Ese nombre de usuario ya está en uso. Elige otro.";
                    return;
                }

                if (usuarios.Any(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)))
                {
                    lblError.Text = "Ya existe una cuenta registrada con ese correo electrónico.";
                    return;
                }

                MostrarCarga("Creando perfil de cliente...");

                var clienteDto = new ETCliente
                {
                    TipoDocumento = cboTipoDoc.SelectedItem?.ToString() ?? "Cédula",
                    NumeroDocumento = numDoc,
                    Nombres = nombres,
                    Apellidos = apellidos,
                    Nacionalidad = nacionalidad,
                    FechaNacimiento = DateOnly.FromDateTime(dtpNacimiento.Value),
                    Email = email,
                    Telefono = telefono,
                    DireccionResidencia = string.IsNullOrWhiteSpace(direccion) ? null : direccion,
                    EsClienteFrecuente = false,
                    PorcentajeDescuento = 0,
                    TotalFacturadoAcumulado = 0,
                    FechaRegistro = DateTime.Now,
                    Activo = true
                };

                var cliResp = await _clienteCtrl.InsertarAsync(clienteDto);
                if (!cliResp.Success || cliResp.Data == null)
                {
                    lblError.Text = string.IsNullOrWhiteSpace(cliResp.Error)
                        ? "No se pudo registrar el perfil del cliente."
                        : cliResp.Error;
                    return;
                }

                MostrarCarga("Creando cuenta de acceso...");

                var passwordHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));
                var usuarioDto = new ETUsuario
                {
                    RolId = rolCliente.Id,
                    ClienteId = cliResp.Data.Id,
                    NombreUsuario = nombreUsuario,
                    PasswordHash = passwordHash,
                    Nombres = nombres,
                    Apellidos = apellidos,
                    Email = email,
                    Telefono = telefono,
                    FechaRegistro = DateTime.Now,
                    Activo = true
                };

                var usrResp = await _usuarioCtrl.InsertarUsuarioAsync(usuarioDto);
                if (!usrResp.Success || usrResp.Data == null)
                {
                    // Revertir el cliente si falló la creación del usuario
                    await _clienteCtrl.EliminarAsync(cliResp.Data.Id);
                    lblError.Text = string.IsNullOrWhiteSpace(usrResp.Error)
                        ? "No se pudo crear la cuenta de usuario."
                        : usrResp.Error;
                    return;
                }

                if (IsDisposed) return;
                NombreUsuarioRegistrado = nombreUsuario;
                MessageBox.Show(
                    "¡Registro completado con éxito! Ahora puedes iniciar sesión con tu usuario y contraseña.",
                    "Cuenta creada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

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
