using System.Text.RegularExpressions;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    /// <summary>
    /// Pantalla de autogestión para editar datos personales y credenciales de acceso de la cuenta activa.
    /// Disponible para todos los roles autenticados del sistema.
    /// </summary>
    public partial class FrmMiPerfil : Form
    {
        private readonly UsuarioControlador _usuarioCtrl;
        private readonly ClienteControlador _clienteCtrl;
        private readonly SesionActual _sesion;

        private ETUsuario? _usuarioActual;
        private ETCliente? _clienteActual;
        private bool _ocupado;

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
            dtpNacimiento.MaxDate = DateTime.Today;
        }

        private void MostrarCarga(string mensaje = "Procesando...")
        {
            _ocupado = true;
            btnGuardarInfo.Enabled = false;
            btnGuardarAcceso.Enabled = false;
            btnRecargar.Enabled = false;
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
            btnGuardarInfo.Enabled = _usuarioActual != null;
            btnGuardarAcceso.Enabled = _usuarioActual != null;
            btnRecargar.Enabled = true;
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

        // Recupera los datos vigentes del usuario en sesión y, si aplica, su ficha de cliente asociada
        private async Task CargarPerfilAsync()
        {
            if (_ocupado) return;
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
                if (IsDisposed) return;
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
                    if (IsDisposed) return;
                    if (cliResp.Success && cliResp.Data != null)
                        _clienteActual = cliResp.Data;
                }

                PoblarCampos();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al cargar tu perfil: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                var fechaNac = _clienteActual.FechaNacimiento == default
                    ? DateTime.Today.AddYears(-25)
                    : _clienteActual.FechaNacimiento.ToDateTime(TimeOnly.MinValue);
                if (fechaNac < dtpNacimiento.MinDate) fechaNac = DateTime.Today.AddYears(-25);
                if (fechaNac > dtpNacimiento.MaxDate) fechaNac = dtpNacimiento.MaxDate;
                dtpNacimiento.Value = fechaNac;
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

        /// <summary>
        /// Valida y guarda los datos personales sincronizando las entidades Cliente y Usuario con reversión ante fallo.
        /// </summary>
        private async Task GuardarInformacionAsync()
        {
            if (_ocupado || _usuarioActual == null) return;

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

            if (!string.IsNullOrWhiteSpace(telefono) && !Regex.IsMatch(telefono, @"^[\d\s+\-()]{7,30}$"))
            {
                MessageBox.Show("El formato del teléfono no es válido (mínimo 7 dígitos).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                ETCliente? clienteAnterior = _clienteActual;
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
                        Nacionalidad = string.IsNullOrWhiteSpace(txtNacionalidad.Text) ? "Costarricense" : txtNacionalidad.Text.Trim(),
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
                    if (IsDisposed) return;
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
                    PasswordHash = string.Empty,
                    Nombres = nombres,
                    Apellidos = apellidos,
                    Email = email,
                    Telefono = string.IsNullOrWhiteSpace(telefono) ? null : telefono,
                    UltimoAcceso = _usuarioActual.UltimoAcceso,
                    FechaRegistro = _usuarioActual.FechaRegistro,
                    Activo = _usuarioActual.Activo
                };

                var usrResp = await _usuarioCtrl.ModificarUsuarioAsync(usrDto);
                if (IsDisposed) return;
                if (!usrResp.Success || usrResp.Data == null)
                {
                    // Revertir el cambio en Clientes si falló la actualización del Usuario
                    if (clienteAnterior != null)
                        await _clienteCtrl.ModificarAsync(clienteAnterior);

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
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al guardar tu perfil: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        /// <summary>
        /// Verifica la contraseña actual en servidor y aplica cambios de contraseña y/o nombre de usuario.
        /// </summary>
        private async Task GuardarAccesoAsync()
        {
            if (_ocupado || _usuarioActual == null) return;
            lblErrorAcceso.Text = string.Empty;

            var nuevoUsuario = txtUsuario.Text.Trim();
            var passActual = txtPassActual.Text;
            var passNueva = txtPassNueva.Text;
            var passConfirmar = txtPassConfirmar.Text;

            if (string.IsNullOrWhiteSpace(nuevoUsuario))
            {
                lblErrorAcceso.Text = "El nombre de usuario no puede quedar vacío.";
                return;
            }

            if (nuevoUsuario.Any(char.IsWhiteSpace))
            {
                lblErrorAcceso.Text = "El nombre de usuario no puede contener espacios.";
                return;
            }

            if (string.IsNullOrEmpty(passActual))
            {
                lblErrorAcceso.Text = "Ingresa tu contraseña actual para confirmar los cambios.";
                return;
            }

            bool cambiaPassword = !string.IsNullOrEmpty(passNueva) || !string.IsNullOrEmpty(passConfirmar);
            bool cambiaUsuario = !string.Equals(nuevoUsuario, _usuarioActual.NombreUsuario, StringComparison.Ordinal);

            if (!cambiaPassword && !cambiaUsuario)
            {
                lblErrorAcceso.Text = "No hay cambios por guardar en usuario o contraseña.";
                return;
            }

            if (cambiaPassword)
            {
                if (string.IsNullOrWhiteSpace(passNueva) || passNueva.Length < 4)
                {
                    lblErrorAcceso.Text = "La nueva contraseña debe tener al menos 4 caracteres no vacíos.";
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

                // Verificar contraseña actual en el servidor (sin exponer PasswordHash)
                if (cambiaPassword)
                {
                    var passResp = await _usuarioCtrl.CambiarPasswordAsync(_usuarioActual.Id, passActual, passNueva);
                    if (IsDisposed) return;
                    if (!passResp.Success)
                    {
                        lblErrorAcceso.Text = string.IsNullOrWhiteSpace(passResp.Error)
                            ? "La contraseña actual es incorrecta."
                            : passResp.Error;
                        return;
                    }
                }
                else
                {
                    var authResp = await _usuarioCtrl.AutenticarAsync(_usuarioActual.NombreUsuario, passActual, _clienteCtrl);
                    if (IsDisposed) return;
                    if (!authResp.Success)
                    {
                        lblErrorAcceso.Text = "La contraseña actual es incorrecta.";
                        return;
                    }
                }

                if (cambiaUsuario)
                {
                    var usrDto = new ETUsuario
                    {
                        Id = _usuarioActual.Id,
                        RolId = _usuarioActual.RolId,
                        ClienteId = _usuarioActual.ClienteId,
                        NombreUsuario = nuevoUsuario,
                        PasswordHash = string.Empty,
                        Nombres = _usuarioActual.Nombres,
                        Apellidos = _usuarioActual.Apellidos,
                        Email = _usuarioActual.Email,
                        Telefono = _usuarioActual.Telefono,
                        UltimoAcceso = _usuarioActual.UltimoAcceso,
                        FechaRegistro = _usuarioActual.FechaRegistro,
                        Activo = _usuarioActual.Activo
                    };

                    var resp = await _usuarioCtrl.ModificarUsuarioAsync(usrDto);
                    if (IsDisposed) return;
                    if (!resp.Success || resp.Data == null)
                    {
                        lblErrorAcceso.Text = string.IsNullOrWhiteSpace(resp.Error)
                            ? "No se pudo actualizar tu nombre de usuario."
                            : resp.Error;
                        return;
                    }

                    _usuarioActual = resp.Data;
                    if (_sesion.Rol != null)
                        _sesion.Iniciar(_usuarioActual, _sesion.Rol, _clienteActual);
                }

                txtPassActual.Clear();
                txtPassNueva.Clear();
                txtPassConfirmar.Clear();
                PoblarCampos();
                OnPerfilActualizado?.Invoke();

                MessageBox.Show(
                    cambiaPassword && cambiaUsuario
                        ? "Tu usuario y contraseña han sido actualizados correctamente."
                        : cambiaPassword
                            ? "Tu contraseña ha sido actualizada correctamente."
                            : "Tu nombre de usuario ha sido actualizado correctamente.",
                    "Acceso actualizado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (!IsDisposed) lblErrorAcceso.Text = $"Ocurrió un error inesperado: {ex.Message}";
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
