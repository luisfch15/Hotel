using System.Text.RegularExpressions;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Controlador;

namespace Hotel.Interfaz.Formularios
{
    /// <summary>
    /// Pantalla de registro, búsqueda y mantenimiento de clientes y condiciones de cliente frecuente.
    /// Utilizada por los roles Administrador y Recepción.
    /// </summary>
    public partial class FrmClientes : Form
    {
        private readonly ClienteControlador _clienteCtrl;
        private List<ETCliente> _clientes = new();
        private int _idSeleccionado;
        private ETCliente? _clienteSeleccionado;
        private bool _ocupado;

        public FrmClientes(ClienteControlador clienteCtrl)
        {
            InitializeComponent();
            _clienteCtrl = clienteCtrl;
            cboTipoDoc.SelectedIndex = 0;
            dtpNacimiento.MaxDate = DateTime.Today;
            dtpNacimiento.Value = DateTime.Today.AddYears(-25);
        }

        private void MostrarCarga(string mensaje = "Procesando...")
        {
            _ocupado = true;
            btnGuardar.Enabled = false;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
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
            Cursor = Cursors.Default;
        }

        private async void FrmClientes_Load(object? sender, EventArgs e) => await CargarClientesAsync();
        private async void btnBuscar_Click(object? sender, EventArgs e) => await BuscarAsync();
        private async void btnTodos_Click(object? sender, EventArgs e) { txtBuscar.Clear(); await CargarClientesAsync(); }
        private async void btnGuardar_Click(object? sender, EventArgs e) => await GuardarAsync(true);
        private async void btnActualizar_Click(object? sender, EventArgs e) => await GuardarAsync(false);
        private void btnLimpiar_Click(object? sender, EventArgs e) => Limpiar();
        private async void btnEliminar_Click(object? sender, EventArgs e) => await EliminarAsync();

        private void dgvClientes_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < _clientes.Count)
                CargarEnFormulario(_clientes[e.RowIndex]);
        }

        // Carga el listado completo de clientes desde la API y actualiza la tabla
        private async Task CargarClientesAsync()
        {
            if (_ocupado) return;
            try
            {
                MostrarCarga("Cargando clientes...");
                var resp = await _clienteCtrl.ListarAsync();
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                _clientes = resp.Data?.ToList() ?? new();
                RefrescarTabla();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al cargar clientes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        // Filtra clientes por documento, nombre, apellidos o correo electrónico
        private async Task BuscarAsync()
        {
            if (_ocupado) return;
            var texto = txtBuscar.Text.Trim();
            if (string.IsNullOrEmpty(texto))
            {
                await CargarClientesAsync();
                return;
            }

            try
            {
                MostrarCarga("Buscando clientes...");
                var resp = await _clienteCtrl.ListarAsync();
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var todos = resp.Data?.ToList() ?? new();
                _clientes = todos.Where(c =>
                    (c.NumeroDocumento ?? string.Empty).Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    (c.Nombres ?? string.Empty).Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    (c.Apellidos ?? string.Empty).Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    (c.Email ?? string.Empty).Contains(texto, StringComparison.OrdinalIgnoreCase)).ToList();
                RefrescarTabla();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al buscar clientes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        private void RefrescarTabla()
        {
            dgvClientes.DataSource = _clientes.Select(c => new
            {
                c.Id,
                Documento = $"{c.TipoDocumento} {c.NumeroDocumento}",
                Nombre = $"{c.Nombres} {c.Apellidos}",
                c.Email,
                c.Telefono,
                Frecuente = c.EsClienteFrecuente ? "Sí" : "No",
                Acumulado = c.TotalFacturadoAcumulado.ToString("C2")
            }).ToList();
        }

        private void CargarEnFormulario(ETCliente c)
        {
            _idSeleccionado = c.Id;
            _clienteSeleccionado = c;
            cboTipoDoc.SelectedItem = cboTipoDoc.Items.Contains(c.TipoDocumento) ? c.TipoDocumento : "Cédula";
            txtNumDoc.Text = c.NumeroDocumento;
            txtNombres.Text = c.Nombres;
            txtApellidos.Text = c.Apellidos;
            txtNacionalidad.Text = c.Nacionalidad;
            var fechaNac = c.FechaNacimiento == default ? DateTime.Today.AddYears(-25) : c.FechaNacimiento.ToDateTime(TimeOnly.MinValue);
            if (fechaNac < dtpNacimiento.MinDate) fechaNac = DateTime.Today.AddYears(-25);
            if (fechaNac > dtpNacimiento.MaxDate) fechaNac = dtpNacimiento.MaxDate;
            dtpNacimiento.Value = fechaNac;
            txtEmail.Text = c.Email;
            txtTelefono.Text = c.Telefono;
            txtEmergencia.Text = c.TelefonoEmergencia ?? string.Empty;
            txtPreferencias.Text = c.PreferenciasHabitacion ?? string.Empty;
            chkFrecuente.Checked = c.EsClienteFrecuente;
            numDescuento.Value = Math.Clamp(c.PorcentajeDescuento, 0, 50);
        }

        private void Limpiar()
        {
            _idSeleccionado = 0;
            _clienteSeleccionado = null;
            cboTipoDoc.SelectedIndex = 0;
            txtNumDoc.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtNacionalidad.Text = "Costarricense";
            dtpNacimiento.Value = DateTime.Today.AddYears(-25);
            txtEmail.Clear();
            txtTelefono.Clear();
            txtEmergencia.Clear();
            txtPreferencias.Clear();
            chkFrecuente.Checked = false;
            numDescuento.Value = 0;
        }

        /// <summary>
        /// Valida obligatoriedad, formatos y duplicidad de documento/correo antes de crear o actualizar un cliente.
        /// </summary>
        private async Task GuardarAsync(bool esNuevo)
        {
            if (_ocupado) return;
            if (!esNuevo && _idSeleccionado <= 0)
            {
                MessageBox.Show("Selecciona un cliente de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var numDoc = txtNumDoc.Text.Trim();
            var nombres = txtNombres.Text.Trim();
            var apellidos = txtApellidos.Text.Trim();
            var email = txtEmail.Text.Trim();
            var telefono = txtTelefono.Text.Trim();
            var emergencia = txtEmergencia.Text.Trim();

            if (string.IsNullOrWhiteSpace(numDoc) ||
                string.IsNullOrWhiteSpace(nombres) ||
                string.IsNullOrWhiteSpace(apellidos) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(telefono))
            {
                MessageBox.Show("Completa todos los campos obligatorios (*): documento, nombres, apellidos, correo y teléfono.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numDoc.Length < 4)
            {
                MessageBox.Show("El número de documento debe tener al menos 4 caracteres.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("El formato del correo electrónico no es válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(telefono, @"^[\d\s+\-()]{7,30}$"))
            {
                MessageBox.Show("Ingresa un teléfono válido (mínimo 7 dígitos).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(emergencia) && !Regex.IsMatch(emergencia, @"^[\d\s+\-()]{7,30}$"))
            {
                MessageBox.Show("El teléfono de emergencia no tiene un formato válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int actualId = esNuevo ? 0 : _idSeleccionado;
            if (_clientes.Any(c => c.Id != actualId && string.Equals(c.NumeroDocumento, numDoc, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Ya existe un cliente registrado con ese número de documento.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_clientes.Any(c => c.Id != actualId && string.Equals(c.Email, email, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Ya existe un cliente registrado con ese correo electrónico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dto = new ETCliente
            {
                Id = actualId,
                TipoDocumento = cboTipoDoc.SelectedItem?.ToString() ?? "Cédula",
                NumeroDocumento = numDoc,
                Nombres = nombres,
                Apellidos = apellidos,
                Nacionalidad = string.IsNullOrWhiteSpace(txtNacionalidad.Text) ? "Costarricense" : txtNacionalidad.Text.Trim(),
                FechaNacimiento = DateOnly.FromDateTime(dtpNacimiento.Value),
                Email = email,
                Telefono = telefono,
                TelefonoEmergencia = string.IsNullOrWhiteSpace(emergencia) ? null : emergencia,
                DireccionResidencia = esNuevo ? null : _clienteSeleccionado?.DireccionResidencia,
                PreferenciasHabitacion = string.IsNullOrWhiteSpace(txtPreferencias.Text) ? null : txtPreferencias.Text.Trim(),
                EsClienteFrecuente = chkFrecuente.Checked,
                PorcentajeDescuento = numDescuento.Value,
                TotalFacturadoAcumulado = esNuevo ? 0m : (_clienteSeleccionado?.TotalFacturadoAcumulado ?? 0m),
                FechaRegistro = esNuevo ? DateTime.Now : (_clienteSeleccionado?.FechaRegistro ?? DateTime.Now),
                Activo = esNuevo ? true : (_clienteSeleccionado?.Activo ?? true)
            };

            try
            {
                MostrarCarga(esNuevo ? "Registrando cliente..." : "Actualizando cliente...");
                var resp = esNuevo ? await _clienteCtrl.InsertarAsync(dto) : await _clienteCtrl.ModificarAsync(dto);
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Validación / Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show(esNuevo ? "Cliente registrado correctamente." : "Cliente actualizado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                _ocupado = false;
                await CargarClientesAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al guardar cliente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        // Elimina el cliente seleccionado previa confirmación del usuario
        private async Task EliminarAsync()
        {
            if (_ocupado) return;
            if (_idSeleccionado <= 0)
            {
                MessageBox.Show("Selecciona un cliente de la lista primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("¿Seguro que deseas eliminar este cliente?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                MostrarCarga("Eliminando cliente...");
                var resp = await _clienteCtrl.EliminarAsync(_idSeleccionado);
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "No se pudo eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Cliente eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                _ocupado = false;
                await CargarClientesAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al eliminar cliente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
