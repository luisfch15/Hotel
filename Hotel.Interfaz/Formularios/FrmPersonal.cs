using System.Text.RegularExpressions;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    /// <summary>
    /// Administración de cuentas de personal del hotel y definición de puestos/roles de acceso.
    /// Utilizada exclusivamente por el rol Administrador.
    /// </summary>
    public partial class FrmPersonal : Form
    {
        private readonly UsuarioControlador _usuarioCtrl;
        private readonly SesionActual _sesion;

        private List<ETRole> _roles = new();
        private List<ETUsuario> _usuarios = new();
        private List<ETUsuario> _filtrados = new();
        private ETUsuario? _usuarioSeleccionado;
        private int _rolSeleccionadoId;
        private bool _ocupado;

        public FrmPersonal(UsuarioControlador usuarioCtrl, SesionActual sesion)
        {
            InitializeComponent();
            _usuarioCtrl = usuarioCtrl;
            _sesion = sesion;
            cboTipoInterfaz.SelectedIndex = 0;
        }

        private void MostrarCarga(string mensaje = "Procesando...")
        {
            _ocupado = true;
            btnGuardar.Enabled = false;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            btnGuardarRol.Enabled = false;
            btnActualizarRol.Enabled = false;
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
            btnGuardar.Enabled = true;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
            btnGuardarRol.Enabled = true;
            btnActualizarRol.Enabled = true;
            Cursor = Cursors.Default;
        }

        private async void FrmPersonal_Load(object? sender, EventArgs e) => await CargarTodoAsync();
        private async void btnRefrescar_Click(object? sender, EventArgs e) => await CargarTodoAsync();
        private void cboFiltroRol_SelectedIndexChanged(object? sender, EventArgs e) => FiltrarUsuarios();
        private void chkIncluirClientes_CheckedChanged(object? sender, EventArgs e) => FiltrarUsuarios();
        private void txtBuscar_TextChanged(object? sender, EventArgs e) => FiltrarUsuarios();
        private void chkMostrarPass_CheckedChanged(object? sender, EventArgs e) => txtPassword.UseSystemPasswordChar = !chkMostrarPass.Checked;
        private async void btnGuardar_Click(object? sender, EventArgs e) => await GuardarUsuarioAsync(esNuevo: true);
        private async void btnActualizar_Click(object? sender, EventArgs e) => await GuardarUsuarioAsync(esNuevo: false);
        private void btnLimpiar_Click(object? sender, EventArgs e) => LimpiarUsuario();
        private async void btnEliminar_Click(object? sender, EventArgs e) => await EliminarUsuarioAsync();
        private async void btnGuardarRol_Click(object? sender, EventArgs e) => await GuardarRolAsync(esNuevo: true);
        private async void btnActualizarRol_Click(object? sender, EventArgs e) => await GuardarRolAsync(esNuevo: false);
        private void btnLimpiarRol_Click(object? sender, EventArgs e) => LimpiarRol();

        private static bool EsRolCliente(ETRole r)
        {
            var nombre = (r.Nombre ?? string.Empty).Trim();
            var tipo = (r.TipoInterfaz ?? string.Empty).Trim();
            return (nombre.Contains("Cliente", StringComparison.OrdinalIgnoreCase)
                    || nombre.Contains("Huésped", StringComparison.OrdinalIgnoreCase)
                    || nombre.Contains("Huesped", StringComparison.OrdinalIgnoreCase)
                    || tipo.Equals("Cliente", StringComparison.OrdinalIgnoreCase))
                && !nombre.Contains("Admin", StringComparison.OrdinalIgnoreCase)
                && !nombre.Contains("Recep", StringComparison.OrdinalIgnoreCase)
                && !nombre.Contains("Cocin", StringComparison.OrdinalIgnoreCase);
        }

        // Carga roles y usuarios en paralelo para poblar las pestañas de personal y puestos
        private async Task CargarTodoAsync()
        {
            if (_ocupado) return;
            try
            {
                MostrarCarga("Cargando cuentas de personal y puestos...");
                var tRol = _usuarioCtrl.ListarRolesAsync();
                var tUsr = _usuarioCtrl.ListarUsuariosAsync();
                await Task.WhenAll(tRol, tUsr);
                if (IsDisposed) return;

                if (!tRol.Result.Success || !tUsr.Result.Success)
                {
                    var err = !tUsr.Result.Success ? tUsr.Result.Error : tRol.Result.Error;
                    MessageBox.Show(string.IsNullOrWhiteSpace(err) ? "No se pudo cargar el personal y los puestos." : err, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                _roles = (tRol.Result.Data ?? Enumerable.Empty<ETRole>()).OrderBy(r => r.Nombre).ToList();
                _usuarios = (tUsr.Result.Data ?? Enumerable.Empty<ETUsuario>()).OrderBy(u => u.Nombres).ThenBy(u => u.Apellidos).ToList();

                // Combo de puestos para crear/editar empleados (priorizando puestos de personal)
                var rolesActivos = _roles.Where(r => r.Activo).ToList();
                var rolesPersonal = rolesActivos.Where(r => !EsRolCliente(r)).ToList();
                cboRol.DataSource = null;
                cboRol.DataSource = rolesPersonal.Count > 0 ? rolesPersonal : rolesActivos;
                cboRol.DisplayMember = "Nombre";
                cboRol.ValueMember = "Id";

                // Combo filtro de tabla
                var filtroRoles = new List<ETRole> { new() { Id = 0, Nombre = "Todos los puestos" } };
                filtroRoles.AddRange(_roles);
                cboFiltroRol.SelectedIndexChanged -= cboFiltroRol_SelectedIndexChanged;
                cboFiltroRol.DataSource = filtroRoles;
                cboFiltroRol.DisplayMember = "Nombre";
                cboFiltroRol.ValueMember = "Id";
                cboFiltroRol.SelectedIndexChanged += cboFiltroRol_SelectedIndexChanged;

                // Tabla de puestos (Tab 2)
                dgvRoles.DataSource = _roles.Select(r => new
                {
                    r.Id,
                    Puesto = r.Nombre,
                    Acceso = r.TipoInterfaz,
                    Descripcion = r.Descripcion ?? "—",
                    Estado = r.Activo ? "Activo" : "Inactivo"
                }).ToList();

                FiltrarUsuarios();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al cargar personal: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        private string ObtenerNombreRol(int rolId)
        {
            return _roles.FirstOrDefault(r => r.Id == rolId)?.Nombre ?? $"Rol #{rolId}";
        }

        // Filtra el listado por puesto, texto de búsqueda y opción de incluir o excluir cuentas de huéspedes
        private void FiltrarUsuarios()
        {
            int rolFiltroId = cboFiltroRol.SelectedValue is int id ? id : 0;
            var texto = txtBuscar.Text.Trim();
            bool incluirClientes = chkIncluirClientes.Checked;

            IEnumerable<ETUsuario> q = _usuarios;

            if (!incluirClientes)
            {
                q = q.Where(u =>
                {
                    if (u.ClienteId.HasValue && u.ClienteId.Value > 0) return false;
                    var rol = _roles.FirstOrDefault(r => r.Id == u.RolId);
                    return rol == null || !EsRolCliente(rol);
                });
            }

            if (rolFiltroId > 0)
                q = q.Where(u => u.RolId == rolFiltroId);

            if (!string.IsNullOrEmpty(texto))
            {
                q = q.Where(u =>
                    (u.NombreUsuario ?? string.Empty).Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    (u.Nombres ?? string.Empty).Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    (u.Apellidos ?? string.Empty).Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    (u.Email ?? string.Empty).Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    ObtenerNombreRol(u.RolId).Contains(texto, StringComparison.OrdinalIgnoreCase));
            }

            _filtrados = q.ToList();
            if (_usuarioSeleccionado != null && !_filtrados.Any(u => u.Id == _usuarioSeleccionado.Id))
                LimpiarUsuario();

            dgvUsuarios.DataSource = _filtrados.Select(u => new
            {
                u.Id,
                Usuario = u.NombreUsuario,
                Nombre = $"{u.Nombres} {u.Apellidos}".Trim(),
                Puesto = ObtenerNombreRol(u.RolId),
                u.Email,
                Estado = u.Activo ? "Activo" : "Inactivo"
            }).ToList();
        }

        private void dgvUsuarios_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _filtrados.Count) return;

            var u = _filtrados[e.RowIndex];
            var fila = dgvUsuarios.Rows[e.RowIndex];
            if (!u.Activo)
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(148, 163, 184);
            }
            else
            {
                fila.DefaultCellStyle.BackColor = Color.White;
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            }
        }

        private void dgvUsuarios_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _filtrados.Count) return;

            var u = _filtrados[e.RowIndex];
            _usuarioSeleccionado = u;

            // Si el usuario tiene un rol que no estaba en la lista de solo-personal (ej. cliente), aseguramos que aparezca
            if (cboRol.DataSource is List<ETRole> lista && !lista.Any(r => r.Id == u.RolId))
            {
                cboRol.DataSource = null;
                cboRol.DataSource = _roles.ToList();
                cboRol.DisplayMember = "Nombre";
                cboRol.ValueMember = "Id";
            }

            cboRol.SelectedValue = u.RolId;
            txtNombres.Text = u.Nombres;
            txtApellidos.Text = u.Apellidos;
            txtEmail.Text = u.Email;
            txtTelefono.Text = u.Telefono ?? string.Empty;
            txtUsuario.Text = u.NombreUsuario;
            txtPassword.Clear();
            chkActivo.Checked = u.Activo;
            lblFormTit.Text = $"Editando: {u.NombreUsuario}";
        }

        private void LimpiarUsuario()
        {
            _usuarioSeleccionado = null;
            txtNombres.Clear();
            txtApellidos.Clear();
            txtEmail.Clear();
            txtTelefono.Clear();
            txtUsuario.Clear();
            txtPassword.Clear();
            chkActivo.Checked = true;
            lblFormTit.Text = "Nueva Cuenta de Personal";

            var rolesPersonal = _roles.Where(r => r.Activo && !EsRolCliente(r)).ToList();
            if (rolesPersonal.Count > 0)
            {
                cboRol.DataSource = null;
                cboRol.DataSource = rolesPersonal;
                cboRol.DisplayMember = "Nombre";
                cboRol.ValueMember = "Id";
            }
        }

        /// <summary>
        /// Valida formato, duplicidad y reglas de seguridad sobre la sesión propia antes de crear o editar una cuenta.
        /// </summary>
        private async Task GuardarUsuarioAsync(bool esNuevo)
        {
            if (_ocupado) return;
            if (cboRol.SelectedValue is not int rolId || rolId <= 0)
            {
                MessageBox.Show("Selecciona el puesto / rol para esta cuenta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!esNuevo && _usuarioSeleccionado == null)
            {
                MessageBox.Show("Selecciona primero una cuenta de la tabla para actualizarla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var nombres = txtNombres.Text.Trim();
            var apellidos = txtApellidos.Text.Trim();
            var email = txtEmail.Text.Trim();
            var telefono = txtTelefono.Text.Trim();
            var nombreUsuario = txtUsuario.Text.Trim();
            var password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(nombres) ||
                string.IsNullOrWhiteSpace(apellidos) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(nombreUsuario))
            {
                MessageBox.Show("Completa todos los campos obligatorios (*).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nombreUsuario.Any(char.IsWhiteSpace))
            {
                MessageBox.Show("El nombre de usuario no puede contener espacios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            if (esNuevo && string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Debes asignar una contraseña inicial al crear la cuenta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(password) && (string.IsNullOrWhiteSpace(password) || password.Length < 4))
            {
                MessageBox.Show("La contraseña debe tener al menos 4 caracteres no vacíos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int actualId = esNuevo ? 0 : _usuarioSeleccionado!.Id;

            if (!esNuevo && _sesion.Usuario != null && actualId == _sesion.Usuario.Id)
            {
                if (!chkActivo.Checked)
                {
                    MessageBox.Show("No puedes desactivar tu propia cuenta mientras tienes sesión abierta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (rolId != _sesion.Usuario.RolId)
                {
                    MessageBox.Show("No puedes cambiar tu propio puesto/rol mientras tienes sesión abierta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Validar duplicados antes de enviar
            if (_usuarios.Any(u => u.Id != actualId && string.Equals(u.NombreUsuario, nombreUsuario, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Ese nombre de usuario ya está en uso. Elige otro.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_usuarios.Any(u => u.Id != actualId && string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Ya existe otra cuenta registrada con ese correo electrónico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dto = new ETUsuario
            {
                Id = actualId,
                RolId = rolId,
                ClienteId = esNuevo ? null : _usuarioSeleccionado!.ClienteId,
                NombreUsuario = nombreUsuario,
                // Si se deja vacío al editar, el servidor conserva el hash actual
                PasswordHash = !string.IsNullOrEmpty(password)
                    ? UsuarioControlador.GenerarHashPassword(password)
                    : string.Empty,
                Nombres = nombres,
                Apellidos = apellidos,
                Email = email,
                Telefono = string.IsNullOrWhiteSpace(telefono) ? null : telefono,
                UltimoAcceso = esNuevo ? null : _usuarioSeleccionado!.UltimoAcceso,
                FechaRegistro = esNuevo ? DateTime.Now : _usuarioSeleccionado!.FechaRegistro,
                Activo = chkActivo.Checked
            };

            try
            {
                MostrarCarga(esNuevo ? "Creando cuenta de personal..." : "Actualizando cuenta...");
                var resp = esNuevo
                    ? await _usuarioCtrl.InsertarUsuarioAsync(dto)
                    : await _usuarioCtrl.ModificarUsuarioAsync(dto);
                if (IsDisposed) return;

                if (!resp.Success)
                {
                    MessageBox.Show(
                        string.IsNullOrWhiteSpace(resp.Error) ? "No se pudo guardar la cuenta." : resp.Error,
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(
                    esNuevo
                        ? $"Cuenta '{nombreUsuario}' creada correctamente con el puesto '{ObtenerNombreRol(rolId)}'."
                        : $"Cuenta '{nombreUsuario}' actualizada correctamente.",
                    "Operación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarUsuario();
                _ocupado = false;
                await CargarTodoAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al guardar cuenta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        // Elimina la cuenta seleccionada impidiendo el borrado del usuario autenticado actualmente
        private async Task EliminarUsuarioAsync()
        {
            if (_ocupado) return;
            if (_usuarioSeleccionado == null)
            {
                MessageBox.Show("Selecciona una cuenta de la tabla primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_sesion.Usuario != null && _usuarioSeleccionado.Id == _sesion.Usuario.Id)
            {
                MessageBox.Show("No puedes eliminar tu propia cuenta mientras tienes sesión abierta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(
                $"¿Eliminar la cuenta '{_usuarioSeleccionado.NombreUsuario}'?\n\nSi la cuenta tiene operaciones registradas en el sistema, te recomendamos desmarcar 'Cuenta activa' y guardar cambios en lugar de eliminarla.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                MostrarCarga("Eliminando cuenta...");
                var resp = await _usuarioCtrl.EliminarUsuarioAsync(_usuarioSeleccionado.Id);
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(
                        string.IsNullOrWhiteSpace(resp.Error)
                            ? "No se pudo eliminar la cuenta. Puedes desactivarla desmarcando 'Cuenta activa'."
                            : resp.Error,
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Cuenta eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarUsuario();
                _ocupado = false;
                await CargarTodoAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al eliminar cuenta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        private void dgvRoles_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _roles.Count) return;

            var r = _roles[e.RowIndex];
            _rolSeleccionadoId = r.Id;
            txtRolNombre.Text = r.Nombre;
            if (!string.IsNullOrWhiteSpace(r.TipoInterfaz) && !cboTipoInterfaz.Items.Contains(r.TipoInterfaz))
                cboTipoInterfaz.Items.Add(r.TipoInterfaz);
            int idxTipo = cboTipoInterfaz.Items.IndexOf(r.TipoInterfaz);
            cboTipoInterfaz.SelectedIndex = idxTipo >= 0 ? idxTipo : 0;
            txtRolDesc.Text = r.Descripcion ?? string.Empty;
            chkRolActivo.Checked = r.Activo;
            lblFormRolTit.Text = $"Editando puesto: {r.Nombre}";
        }

        private void LimpiarRol()
        {
            _rolSeleccionadoId = 0;
            txtRolNombre.Clear();
            txtRolDesc.Clear();
            cboTipoInterfaz.SelectedIndex = 0;
            chkRolActivo.Checked = true;
            lblFormRolTit.Text = "Nuevo Puesto / Rol";
        }

        /// <summary>
        /// Valida nombre único y protege el rol activo en sesión al crear o actualizar un puesto de trabajo.
        /// </summary>
        private async Task GuardarRolAsync(bool esNuevo)
        {
            if (_ocupado) return;
            var nombre = txtRolNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Escribe el nombre del puesto.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!esNuevo && _rolSeleccionadoId <= 0)
            {
                MessageBox.Show("Selecciona un puesto de la tabla para actualizarlo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int actualRolId = esNuevo ? 0 : _rolSeleccionadoId;
            if (!esNuevo && _sesion.Rol != null && actualRolId == _sesion.Rol.Id && !chkRolActivo.Checked)
            {
                MessageBox.Show("No puedes desactivar tu propio puesto/rol mientras tienes sesión abierta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_roles.Any(r => r.Id != actualRolId && string.Equals(r.Nombre, nombre, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show($"Ya existe un puesto/rol llamado '{nombre}'.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dto = new ETRole
            {
                Id = actualRolId,
                Nombre = nombre,
                TipoInterfaz = cboTipoInterfaz.SelectedItem?.ToString() ?? "Administrativa",
                Descripcion = string.IsNullOrWhiteSpace(txtRolDesc.Text) ? null : txtRolDesc.Text.Trim(),
                Activo = chkRolActivo.Checked
            };

            try
            {
                MostrarCarga(esNuevo ? "Creando puesto..." : "Actualizando puesto...");
                var resp = esNuevo
                    ? await _usuarioCtrl.InsertarRolAsync(dto)
                    : await _usuarioCtrl.ModificarRolAsync(dto);
                if (IsDisposed) return;

                if (!resp.Success)
                {
                    MessageBox.Show(
                        string.IsNullOrWhiteSpace(resp.Error) ? "No se pudo guardar el puesto." : resp.Error,
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(esNuevo ? "Puesto creado correctamente." : "Puesto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarRol();
                _ocupado = false;
                await CargarTodoAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al guardar puesto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
