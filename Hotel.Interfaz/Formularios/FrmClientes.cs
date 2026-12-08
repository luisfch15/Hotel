using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Controlador;

namespace Hotel.Interfaz.Formularios
{
    public partial class FrmClientes : Form
    {
        private readonly ClienteControlador _clienteCtrl;
        private List<ETCliente> _clientes = new();
        private int _idSeleccionado;

        public FrmClientes(ClienteControlador clienteCtrl)
        {
            InitializeComponent();
            _clienteCtrl = clienteCtrl;
            cboTipoDoc.SelectedIndex = 0;
            dtpNacimiento.Value = DateTime.Today.AddYears(-25);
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

        private async Task CargarClientesAsync()
        {
            try
            {
                MostrarCarga("Cargando clientes...");
                var resp = await _clienteCtrl.ListarAsync();
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                _clientes = resp.Data?.ToList() ?? new();
                RefrescarTabla();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task BuscarAsync()
        {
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
                var todos = resp.Data?.ToList() ?? new();
                _clientes = todos.Where(c =>
                    c.NumeroDocumento.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    c.Nombres.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    c.Apellidos.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    c.Email.Contains(texto, StringComparison.OrdinalIgnoreCase)).ToList();
                RefrescarTabla();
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
            cboTipoDoc.SelectedItem = cboTipoDoc.Items.Contains(c.TipoDocumento) ? c.TipoDocumento : "Cédula";
            txtNumDoc.Text = c.NumeroDocumento;
            txtNombres.Text = c.Nombres;
            txtApellidos.Text = c.Apellidos;
            txtNacionalidad.Text = c.Nacionalidad;
            dtpNacimiento.Value = c.FechaNacimiento == default ? DateTime.Today.AddYears(-25) : c.FechaNacimiento.ToDateTime(TimeOnly.MinValue);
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
            txtNumDoc.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtEmail.Clear();
            txtTelefono.Clear();
            txtEmergencia.Clear();
            txtPreferencias.Clear();
            chkFrecuente.Checked = false;
            numDescuento.Value = 0;
        }

        private async Task GuardarAsync(bool esNuevo)
        {
            if (!esNuevo && _idSeleccionado <= 0)
            {
                MessageBox.Show("Selecciona un cliente de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dto = new ETCliente
            {
                Id = esNuevo ? 0 : _idSeleccionado,
                TipoDocumento = cboTipoDoc.SelectedItem?.ToString() ?? "Cédula",
                NumeroDocumento = txtNumDoc.Text.Trim(),
                Nombres = txtNombres.Text.Trim(),
                Apellidos = txtApellidos.Text.Trim(),
                Nacionalidad = string.IsNullOrWhiteSpace(txtNacionalidad.Text) ? "Nacional" : txtNacionalidad.Text.Trim(),
                FechaNacimiento = DateOnly.FromDateTime(dtpNacimiento.Value),
                Email = txtEmail.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                TelefonoEmergencia = txtEmergencia.Text.Trim(),
                PreferenciasHabitacion = txtPreferencias.Text.Trim(),
                EsClienteFrecuente = chkFrecuente.Checked,
                PorcentajeDescuento = numDescuento.Value,
                Activo = true
            };

            try
            {
                MostrarCarga(esNuevo ? "Registrando cliente..." : "Actualizando cliente...");
                var resp = esNuevo ? await _clienteCtrl.InsertarAsync(dto) : await _clienteCtrl.ModificarAsync(dto);
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Validación / Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show(esNuevo ? "Cliente registrado correctamente." : "Cliente actualizado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                await CargarClientesAsync();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task EliminarAsync()
        {
            if (_idSeleccionado <= 0) return;
            if (MessageBox.Show("¿Seguro que deseas eliminar este cliente?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                MostrarCarga("Eliminando cliente...");
                var resp = await _clienteCtrl.EliminarAsync(_idSeleccionado);
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Limpiar();
                await CargarClientesAsync();
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
