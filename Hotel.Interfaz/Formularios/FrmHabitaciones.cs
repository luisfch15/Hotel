using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Componentes;
using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    /// <summary>
    /// Mapa visual y gestión del inventario de habitaciones y su estado operativo.
    /// Utilizada por Administrador, Recepción y Limpieza (con permisos limitados a estado y observaciones).
    /// </summary>
    public partial class FrmHabitaciones : Form
    {
        private readonly HabitacionControlador _habCtrl;
        private readonly SesionActual _sesion;
        private List<ETHabitacione> _habitaciones = new();
        private List<ETTiposHabitacion> _tipos = new();
        private int _idSeleccionado;
        private ETHabitacione? _habSeleccionada;
        private bool _ocupado;

        public FrmHabitaciones(HabitacionControlador habCtrl, SesionActual sesion)
        {
            InitializeComponent();
            _habCtrl = habCtrl;
            _sesion = sesion;
            cboFiltroEstado.SelectedIndex = 0;
            cboEstado.SelectedIndex = 0;

            if (_sesion.EsLimpieza)
            {
                // Personal de limpieza actualiza estado operativo y observaciones sin alterar el catálogo
                txtNumero.ReadOnly = true;
                numPiso.Enabled = false;
                cboTipo.Enabled = false;
                chkJacuzzi.Enabled = false;
                chkVistaMar.Enabled = false;
                chkWifi6.Enabled = false;
                chkFrigobar.Enabled = false;
                chkActivo.Enabled = false;
                btnGuardar.Enabled = false;
                btnEliminar.Enabled = false;
            }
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
            btnGuardar.Enabled = !_sesion.EsLimpieza;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = !_sesion.EsLimpieza;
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

        // Carga en paralelo los tipos de habitación y el inventario para poblar el mapa visual
        private async Task CargarDatosAsync()
        {
            if (_ocupado) return;
            try
            {
                MostrarCarga("Cargando mapa de habitaciones...");
                var tTipos = _habCtrl.ListarTiposAsync();
                var tHabs = _habCtrl.ListarAsync();
                await Task.WhenAll(tTipos, tHabs);
                if (IsDisposed) return;

                if (!tTipos.Result.Success || !tHabs.Result.Success)
                {
                    var err = !tHabs.Result.Success ? tHabs.Result.Error : tTipos.Result.Error;
                    MessageBox.Show(string.IsNullOrWhiteSpace(err) ? "No se pudo cargar el mapa de habitaciones." : err, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                _tipos = tTipos.Result.Data?.ToList() ?? new();
                _habitaciones = tHabs.Result.Data?.ToList() ?? new();

                cboTipo.DataSource = null;
                cboTipo.DataSource = _tipos;
                cboTipo.DisplayMember = "Nombre";
                cboTipo.ValueMember = "Id";

                RenderizarMapa();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al cargar habitaciones: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task CargarOrdenadasAsync()
        {
            if (_ocupado) return;
            try
            {
                MostrarCarga("Ordenando habitaciones...");
                var resp = await _habCtrl.OrdenadasPorTarifaYCapacidadAsync();
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                _habitaciones = resp.Data?.ToList() ?? new();
                RenderizarMapa();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al ordenar habitaciones: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        // Reconstruye dinámicamente las tarjetas del mapa aplicando el filtro de estado operativo
        private void RenderizarMapa()
        {
            flowMapa.SuspendLayout();
            foreach (Control old in flowMapa.Controls) old.Dispose();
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

                var habActual = h;
                EventHandler sel = (s, e) => CargarEnFormulario(habActual);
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
            _habSeleccionada = h;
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
            _habSeleccionada = null;
            txtNumero.Clear();
            numPiso.Value = 1;
            if (cboTipo.Items.Count > 0) cboTipo.SelectedIndex = 0;
            cboEstado.SelectedIndex = 0;
            chkJacuzzi.Checked = false;
            chkVistaMar.Checked = false;
            chkWifi6.Checked = true;
            chkFrigobar.Checked = false;
            chkActivo.Checked = true;
            txtObservaciones.Clear();
        }

        /// <summary>
        /// Valida número único y tipo asignado para registrar o actualizar la habitación seleccionada.
        /// </summary>
        private async Task GuardarAsync(bool esNuevo)
        {
            if (_ocupado) return;
            if (esNuevo && _sesion.EsLimpieza) return;

            var numero = txtNumero.Text.Trim();
            if (string.IsNullOrWhiteSpace(numero) || cboTipo.SelectedValue is not int tipoId || tipoId <= 0)
            {
                MessageBox.Show("Indica el número y tipo de habitación válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!esNuevo && _idSeleccionado <= 0)
            {
                MessageBox.Show("Selecciona una habitación del mapa primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int actualId = esNuevo ? 0 : _idSeleccionado;
            if (_habitaciones.Any(h => h.Id != actualId && string.Equals(h.Numero, numero, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show($"Ya existe una habitación con el número '{numero}'.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dto = new ETHabitacione
            {
                Id = actualId,
                Numero = numero,
                Piso = (int)numPiso.Value,
                TipoHabitacionId = tipoId,
                EstadoOperativo = cboEstado.SelectedItem?.ToString() ?? "Disponible",
                TieneJacuzzi = chkJacuzzi.Checked,
                TieneVistaMar = chkVistaMar.Checked,
                TieneWifi6 = chkWifi6.Checked,
                TieneFrigobar = chkFrigobar.Checked,
                ListaAmenidades = esNuevo ? null : _habSeleccionada?.ListaAmenidades,
                Observaciones = string.IsNullOrWhiteSpace(txtObservaciones.Text) ? null : txtObservaciones.Text.Trim(),
                Activo = chkActivo.Checked
            };

            try
            {
                MostrarCarga(esNuevo ? "Registrando habitación..." : "Actualizando habitación...");
                var resp = esNuevo ? await _habCtrl.InsertarAsync(dto) : await _habCtrl.ModificarAsync(dto);
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Validación / Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show(esNuevo ? "Habitación guardada correctamente." : "Habitación actualizada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                _ocupado = false;
                await CargarDatosAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al guardar habitación: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        // Impide eliminar habitaciones ocupadas o reservadas antes de confirmar el borrado
        private async Task EliminarAsync()
        {
            if (_ocupado || _sesion.EsLimpieza) return;
            if (_idSeleccionado <= 0)
            {
                MessageBox.Show("Selecciona una habitación del mapa primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_habSeleccionada != null &&
                (string.Equals(_habSeleccionada.EstadoOperativo, "Ocupada", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(_habSeleccionada.EstadoOperativo, "Reservada", StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show($"No se puede eliminar la habitación #{_habSeleccionada.Numero} mientras está '{_habSeleccionada.EstadoOperativo}'.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Eliminar esta habitación?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                MostrarCarga("Eliminando habitación...");
                var resp = await _habCtrl.EliminarAsync(_idSeleccionado);
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "No se pudo eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Habitación eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                _ocupado = false;
                await CargarDatosAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al eliminar habitación: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
