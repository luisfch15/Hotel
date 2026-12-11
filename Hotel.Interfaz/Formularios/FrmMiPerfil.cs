using System.Text.RegularExpressions;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    public partial class FrmMiPerfil : Form
    {
        private readonly UsuarioControlador _usuarioCtrl;
        private readonly ClienteControlador _clienteCtrl;
        private readonly SesionActual _sesion;

        private ETUsuario? _usuarioActual;
        private ETCliente? _clienteActual;

        public Action? OnPerfilActualizado { get; set; }

        public FrmMiPerfil(
            UsuarioControlador usuarioCtrl,
            ClienteControlador clienteCtrl,
            SesionActual sesion)
        {
            InitializeComponent();
            _usuarioCtrl = usuarioCtrl;
            _clienteCtrl = clienteCtrl;
            _sesion = sesion;
            cboTipoDoc.SelectedIndex = 0;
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

        private async void FrmMiPerfil_Load(object? sender, EventArgs e) => await CargarPerfilAsync();
        private async void btnRecargar_Click(object? sender, EventArgs e) => await CargarPerfilAsync();
        private async void btnGuardarInfo_Click(object? sender, EventArgs e) => await GuardarInformacionAsync();
        private async void btnGuardarAcceso_Click(object? sender, EventArgs e) => await GuardarAccesoAsync();

        private void chkMostrarPass_CheckedChanged(object? sender, EventArgs e)
        {
            bool ocultar = !chkMostrarPass.Checked;
            txtPassActual.UseSystemPasswordChar = ocultar;
            txtPassNueva.UseSystemPasswordChar = ocultar;
            txtPassConfirmar.UseSystemPasswordChar = ocultar;
        }

        private async Task CargarPerfilAsync()
        {
            lblErrorAcceso.Text = string.Empty;

            if (_sesion.Usuario == null || _sesion.Usuario.Id <= 0)
            {
                lblEstatusCuenta.Text = "No hay una sesión de usuario activa.";
                btnGuardarInfo.Enabled = false;
                btnGuardarAcceso.Enabled = false;
                return;
            }

            try
            {
                MostrarCarga("Cargando datos de tu cuenta...");

                var usrResp = await _usuarioCtrl.BuscarUsuarioAsync(_sesion.Usuario.Id);
                if (!usrResp.Success || usrResp.Data == null)
                {
                    MessageBox.Show(
                        string.IsNullOrWhiteSpace(usrResp.Error)
                            ? "No se pudo consultar la información de tu cuenta."
                            : usrResp.Error,
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                _usuarioActual = usrResp.Data;
                _clienteActual = null;

                int clienteId = _usuarioActual.ClienteId ?? _sesion.Cliente?.Id ?? 0;
                if (clienteId > 0)
                {
                    var cliResp = await _clienteCtrl.BuscarAsync(clienteId);
                    if (cliResp.Success && cliResp.Data != null)
                        _clienteActual = cliResp.Data;
                }

                PoblarCampos();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private void PoblarCampos()
        {
            if (_usuarioActual == null) return;

            txtNombres.Text = _clienteActual?.Nombres ?? _usuarioActual.Nombres;
            txtApellidos.Text = _clienteActual?.Apellidos ?? _usuarioActual.Apellidos;
            txtEmail.Text = _clienteActual?.Email ?? _usuarioActual.Email;
            txtTelefono.Text = _clienteActual?.Telefono ?? _usuarioActual.Telefono ?? string.Empty;
            txtUsuario.Text = _usuarioActual.NombreUsuario;

            bool tieneCliente = _clienteActual != null;
            pnlDatosCliente.Visible = tieneCliente;

            if (tieneCliente && _clienteActual != null)
            {
                int idxTipo = cboTipoDoc.Items.IndexOf(_clienteActual.TipoDocumento);
                cboTipoDoc.SelectedIndex = idxTipo >= 0 ? idxTipo : 0;
                txtNumDoc.Text = _clienteActual.NumeroDocumento;
                txtNacionalidad.Text = _clienteActual.Nacionalidad;
                dtpNacimiento.Value = _clienteActual.FechaNacimiento.ToDateTime(TimeOnly.MinValue);
                txtTelEmergencia.Text = _clienteActual.TelefonoEmergencia ?? string.Empty;
                txtDireccion.Text = _clienteActual.DireccionResidencia ?? string.Empty;
                txtPreferencias.Text = _clienteActual.PreferenciasHabitacion ?? string.Empty;

                string estadoFrecuente = _clienteActual.EsClienteFrecuente
                    ? $"Cliente Frecuente ({_clienteActual.PorcentajeDescuento:0.##}% desc.)"
                    : "Cuenta Estándar";

                lblEstatusCuenta.Text =
                    $"{_sesion.NombreRol}  ·  Usuario: {_usuarioActual.NombreUsuario}  ·  {estadoFrecuente}  ·  Acumulado: {_clienteActual.TotalFacturadoAcumulado:C2}";
            }
            else
            {
                string registro = _usuarioActual.FechaRegistro == default
                    ? string.Empty
                    : $"  ·  Registrado: {_usuarioActual.FechaRegistro:dd/MM/yyyy}";
                lblEstatusCuenta.Text =
                    $"Perfil: {_sesion.NombreRol}  ·  Usuario: {_usuarioActual.NombreUsuario}  ·  Cuenta Activa{registro}";
            }
        }

        private async Task GuardarInformacionAsync()
        {
            if (_usuarioActual == null) return;

            var nombres = txtNombres.Text.Trim();
            var apellidos = txtApellidos.Text.Trim();
            var email = txtEmail.Text.Trim();
            var telefono = txtTelefono.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombres) ||
                string.IsNullOrWhiteSpace(apellidos) ||
                string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Completa nombres, apellidos y correo electrónico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("El formato del correo electrónico no es válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_clienteActual != null)
            {
                if (string.IsNullOrWhiteSpace(txtNumDoc.Text) || string.IsNullOrWhiteSpace(telefono))
                {
                    MessageBox.Show("El número de documento y el teléfono son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            try
            {
                MostrarCarga("Guardando información de tu cuenta...");

                ETCliente? clienteActualizado = _clienteActual;

                if (_clienteActual != null)
                {
                    var cliDto = new ETCliente
                    {
                        Id = _clienteActual.Id,
                        TipoDocumento = cboTipoDoc.SelectedItem?.ToString() ?? _clienteActual.TipoDocumento,
                        NumeroDocumento = txtNumDoc.Text.Trim(),
                        Nombres = nombres,
                        Apellidos = apellidos,
                        Nacionalidad = string.IsNullOrWhiteSpace(txtNacionalidad.Text) ? "Nacional" : txtNacionalidad.Text.Trim(),
                        FechaNacimiento = DateOnly.FromDateTime(dtpNacimiento.Value),
                        Email = email,
                        Telefono = telefono,
                        TelefonoEmergencia = string.IsNullOrWhiteSpace(txtTelEmergencia.Text) ? null : txtTelEmergencia.Text.Trim(),
                        DireccionResidencia = string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text.Trim(),
                        PreferenciasHabitacion = string.IsNullOrWhiteSpace(txtPreferencias.Text) ? null : txtPreferencias.Text.Trim(),
                        EsClienteFrecuente = _clienteActual.EsClienteFrecuente,
                        PorcentajeDescuento = _clienteActual.PorcentajeDescuento,
                        TotalFacturadoAcumulado = _clienteActual.TotalFacturadoAcumulado,
                        FechaRegistro = _clienteActual.FechaRegistro,
                        Activo = _clienteActual.Activo
                    };

                    var cliResp = await _clienteCtrl.ModificarAsync(cliDto);
                    if (!cliResp.Success || cliResp.Data == null)
                    {
                        MessageBox.Show(
                            string.IsNullOrWhiteSpace(cliResp.Error) ? "No se pudo actualizar tu información personal." : cliResp.Error,
                            "Aviso",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }
                    clienteActualizado = cliResp.Data;
                }

                var usrDto = new ETUsuario
                {
                    Id = _usuarioActual.Id,
                    RolId = _usuarioActual.RolId,
                    ClienteId = _usuarioActual.ClienteId,
                    NombreUsuario = _usuarioActual.NombreUsuario,
                    PasswordHash = _usuarioActual.PasswordHash,
                    Nombres = nombres,
                    Apellidos = apellidos,
                    Email = email,
                    Telefono = string.IsNullOrWhiteSpace(telefono) ? null : telefono,
                    UltimoAcceso = _usuarioActual.UltimoAcceso,
                    FechaRegistro = _usuarioActual.FechaRegistro,
                    Activo = _usuarioActual.Activo
                };

                var usrResp = await _usuarioCtrl.ModificarUsuarioAsync(usrDto);
                if (!usrResp.Success || usrResp.Data == null)
                {
                    MessageBox.Show(
                        string.IsNullOrWhiteSpace(usrResp.Error) ? "No se pudo actualizar los datos de tu cuenta." : usrResp.Error,
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                _usuarioActual = usrResp.Data;
                _clienteActual = clienteActualizado;

                if (_sesion.Rol != null)
                    _sesion.Iniciar(_usuarioActual, _sesion.Rol, _clienteActual);

                PoblarCampos();
                OnPerfilActualizado?.Invoke();

                MessageBox.Show("Tu información fue actualizada correctamente.", "Perfil actualizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task GuardarAccesoAsync()
        {
            lblErrorAcceso.Text = string.Empty;
            if (_usuarioActual == null) return;

            var nuevoUsuario = txtUsuario.Text.Trim();
            var passActual = txtPassActual.Text;
            var passNueva = txtPassNueva.Text;
            var passConfirmar = txtPassConfirmar.Text;

            if (string.IsNullOrWhiteSpace(nuevoUsuario))
            {
                lblErrorAcceso.Text = "El nombre de usuario no puede quedar vacío.";
                return;
            }

            if (string.IsNullOrWhiteSpace(passActual))
            {
                lblErrorAcceso.Text = "Ingresa tu contraseña actual para confirmar los cambios.";
                return;
            }

            if (!UsuarioControlador.VerificarPassword(passActual, _usuarioActual.PasswordHash))
            {
                lblErrorAcceso.Text = "La contraseña actual es incorrecta.";
                return;
            }

            bool cambiaPassword = !string.IsNullOrEmpty(passNueva) || !string.IsNullOrEmpty(passConfirmar);
            if (cambiaPassword)
            {
                if (passNueva.Length < 4)
                {
                    lblErrorAcceso.Text = "La nueva contraseña debe tener al menos 4 caracteres.";
                    return;
                }
                if (passNueva != passConfirmar)
                {
                    lblErrorAcceso.Text = "La nueva contraseña y su confirmación no coinciden.";
                    return;
                }
            }

            try
            {
                MostrarCarga("Actualizando credenciales de acceso...");

                var usrDto = new ETUsuario
                {
                    Id = _usuarioActual.Id,
                    RolId = _usuarioActual.RolId,
                    ClienteId = _usuarioActual.ClienteId,
                    NombreUsuario = nuevoUsuario,
                    PasswordHash = cambiaPassword
                        ? UsuarioControlador.GenerarHashPassword(passNueva)
                        : _usuarioActual.PasswordHash,
                    Nombres = _usuarioActual.Nombres,
                    Apellidos = _usuarioActual.Apellidos,
                    Email = _usuarioActual.Email,
                    Telefono = _usuarioActual.Telefono,
                    UltimoAcceso = _usuarioActual.UltimoAcceso,
                    FechaRegistro = _usuarioActual.FechaRegistro,
                    Activo = _usuarioActual.Activo
                };

                var resp = await _usuarioCtrl.ModificarUsuarioAsync(usrDto);
                if (!resp.Success || resp.Data == null)
                {
                    lblErrorAcceso.Text = string.IsNullOrWhiteSpace(resp.Error)
                        ? "No se pudo actualizar tus credenciales."
                        : resp.Error;
                    return;
                }

                _usuarioActual = resp.Data;
                if (_sesion.Rol != null)
                    _sesion.Iniciar(_usuarioActual, _sesion.Rol, _clienteActual);

                txtPassActual.Clear();
                txtPassNueva.Clear();
                txtPassConfirmar.Clear();
                PoblarCampos();
                OnPerfilActualizado?.Invoke();

                MessageBox.Show(
                    cambiaPassword
                        ? "Tu usuario y contraseña han sido actualizados correctamente."
                        : "Tu nombre de usuario ha sido actualizado correctamente.",
                    "Acceso actualizado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
