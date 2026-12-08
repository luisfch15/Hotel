using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Componentes;
using Hotel.Interfaz.Controlador;

namespace Hotel.Interfaz.Formularios
{
    public partial class FrmHabitaciones : Form
    {
        private readonly HabitacionControlador _habCtrl;
        private List<ETHabitacione> _habitaciones = new();
        private List<ETTiposHabitacion> _tipos = new();
        private int _idSeleccionado;

        public FrmHabitaciones(HabitacionControlador habCtrl)
        {
            InitializeComponent();
            _habCtrl = habCtrl;
            cboFiltroEstado.SelectedIndex = 0;
            cboEstado.SelectedIndex = 0;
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

        private async void FrmHabitaciones_Load(object? sender, EventArgs e) => await CargarDatosAsync();
        private async void btnRefrescar_Click(object? sender, EventArgs e) => await CargarDatosAsync();
        private async void btnOrdenar_Click(object? sender, EventArgs e) => await CargarOrdenadasAsync();
        private void cboFiltroEstado_SelectedIndexChanged(object? sender, EventArgs e) => RenderizarMapa();
        private async void btnGuardar_Click(object? sender, EventArgs e) => await GuardarAsync(true);
        private async void btnActualizar_Click(object? sender, EventArgs e) => await GuardarAsync(false);
        private void btnLimpiar_Click(object? sender, EventArgs e) => Limpiar();
        private async void btnEliminar_Click(object? sender, EventArgs e) => await EliminarAsync();

        private async Task CargarDatosAsync()
        {
            try
            {
                MostrarCarga("Cargando mapa de habitaciones...");
                var tTipos = _habCtrl.ListarTiposAsync();
                var tHabs = _habCtrl.ListarAsync();
                await Task.WhenAll(tTipos, tHabs);

                _tipos = tTipos.Result.Data?.ToList() ?? new();
                _habitaciones = tHabs.Result.Data?.ToList() ?? new();

                cboTipo.DataSource = null;
                cboTipo.DataSource = _tipos;
                cboTipo.DisplayMember = "Nombre";
                cboTipo.ValueMember = "Id";

                RenderizarMapa();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task CargarOrdenadasAsync()
        {
            try
            {
                MostrarCarga("Ordenando por tarifa y capacidad (LINQ)...");
                var resp = await _habCtrl.OrdenadasPorTarifaYCapacidadAsync();
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                _habitaciones = resp.Data?.ToList() ?? new();
                RenderizarMapa();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private void RenderizarMapa()
        {
            flowMapa.SuspendLayout();
            flowMapa.Controls.Clear();

            var filtro = cboFiltroEstado.SelectedItem?.ToString() ?? "Todos";
            var lista = filtro == "Todos"
                ? _habitaciones
                : _habitaciones.Where(h => string.Equals(h.EstadoOperativo, filtro, StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var h in lista)
            {
                var tipo = _tipos.FirstOrDefault(t => t.Id == h.TipoHabitacionId);
                var color = TemaMinimalista.ColorEstadoHabitacion(h.EstadoOperativo);

                var card = new Panel
                {
                    Size = new Size(184, 128),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(6),
                    Cursor = Cursors.Hand
                };

                var topColor = new Panel { Dock = DockStyle.Top, Height = 6, BackColor = color };
                var lblNum = new Label { Text = $"Hab. {h.Numero}", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), Location = new Point(10, 14), AutoSize = true };
                var lblTipoC = new Label { Text = tipo?.Nombre ?? $"Tipo #{h.TipoHabitacionId}", Font = TemaMinimalista.FuentePequena, ForeColor = TemaMinimalista.TextoSecundario, Location = new Point(10, 38), AutoSize = true };
                var lblTarifa = new Label { Text = tipo != null ? $"{tipo.PrecioBasePorNoche:C2} · Piso {h.Piso}" : $"Piso {h.Piso}", Font = TemaMinimalista.FuentePequena, Location = new Point(10, 58), AutoSize = true };
                var lblEst = new Label { Text = h.EstadoOperativo, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = color, Location = new Point(10, 82), AutoSize = true };

                var amen = new List<string>();
                if (h.TieneVistaMar) amen.Add("Mar");
                if (h.TieneJacuzzi) amen.Add("Jacuzzi");
                if (h.TieneWifi6) amen.Add("WiFi6");
                if (h.TieneFrigobar) amen.Add("Frigobar");

                var lblAmen = new Label { Text = string.Join(" · ", amen), Font = new Font("Segoe UI", 7.5F), ForeColor = TemaMinimalista.TextoSecundario, Location = new Point(10, 104), AutoSize = true };

                EventHandler sel = (s, e) => CargarEnFormulario(h);
                card.Click += sel;
                foreach (Control c in new Control[] { lblNum, lblTipoC, lblTarifa, lblEst, lblAmen })
                {
                    c.Click += sel;
                    card.Controls.Add(c);
                }
                card.Controls.Add(topColor);
                flowMapa.Controls.Add(card);
            }

            flowMapa.ResumeLayout();
        }

        private void CargarEnFormulario(ETHabitacione h)
        {
            _idSeleccionado = h.Id;
            txtNumero.Text = h.Numero;
            numPiso.Value = Math.Clamp(h.Piso, 1, 50);
            cboTipo.SelectedValue = h.TipoHabitacionId;
            cboEstado.SelectedItem = cboEstado.Items.Contains(h.EstadoOperativo) ? h.EstadoOperativo : "Disponible";
            chkJacuzzi.Checked = h.TieneJacuzzi;
            chkVistaMar.Checked = h.TieneVistaMar;
            chkWifi6.Checked = h.TieneWifi6;
            chkFrigobar.Checked = h.TieneFrigobar;
            chkActivo.Checked = h.Activo;
            txtObservaciones.Text = h.Observaciones ?? string.Empty;
        }

        private void Limpiar()
        {
            _idSeleccionado = 0;
            txtNumero.Clear();
            numPiso.Value = 1;
            cboEstado.SelectedIndex = 0;
            chkJacuzzi.Checked = false;
            chkVistaMar.Checked = false;
            chkWifi6.Checked = true;
            chkFrigobar.Checked = false;
            chkActivo.Checked = true;
            txtObservaciones.Clear();
        }

        private async Task GuardarAsync(bool esNuevo)
        {
            if (string.IsNullOrWhiteSpace(txtNumero.Text) || cboTipo.SelectedValue == null)
            {
                MessageBox.Show("Indica el número y tipo de habitación.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!esNuevo && _idSeleccionado <= 0)
            {
                MessageBox.Show("Selecciona una habitación del mapa primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dto = new ETHabitacione
            {
                Id = esNuevo ? 0 : _idSeleccionado,
                Numero = txtNumero.Text.Trim(),
                Piso = (int)numPiso.Value,
                TipoHabitacionId = (int)cboTipo.SelectedValue,
                EstadoOperativo = cboEstado.SelectedItem?.ToString() ?? "Disponible",
                TieneJacuzzi = chkJacuzzi.Checked,
                TieneVistaMar = chkVistaMar.Checked,
                TieneWifi6 = chkWifi6.Checked,
                TieneFrigobar = chkFrigobar.Checked,
                Observaciones = txtObservaciones.Text.Trim(),
                Activo = chkActivo.Checked
            };

            try
            {
                MostrarCarga(esNuevo ? "Registrando habitación..." : "Actualizando habitación...");
                var resp = esNuevo ? await _habCtrl.InsertarAsync(dto) : await _habCtrl.ModificarAsync(dto);
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                MessageBox.Show(esNuevo ? "Habitación guardada correctamente." : "Habitación actualizada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                await CargarDatosAsync();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task EliminarAsync()
        {
            if (_idSeleccionado <= 0) return;
            if (MessageBox.Show("¿Eliminar esta habitación?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                MostrarCarga("Eliminando habitación...");
                var resp = await _habCtrl.EliminarAsync(_idSeleccionado);
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Limpiar();
                await CargarDatosAsync();
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
