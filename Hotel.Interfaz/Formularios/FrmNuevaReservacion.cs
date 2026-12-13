using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Componentes;
using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    /// <summary>
    /// Gestión de reservaciones: consulta de disponibilidad, cotización, alta, pago de anticipo y cancelación.
    /// Utilizada por Administrador y Recepción (todas las reservas) y por Cliente (solo sus propias reservas).
    /// </summary>
    public partial class FrmNuevaReservacion : Form
    {
        private readonly HabitacionControlador _habCtrl;
        private readonly ReservacionControlador _resCtrl;
        private readonly ClienteControlador _cliCtrl;
        private readonly PagoFacturaControlador _pagoCtrl;
        private readonly SesionActual _sesion;

        private List<ETTiposHabitacion> _tipos = new();
        private Dictionary<int, ETHabitacione> _habitacionesPorId = new();
        private List<ETHabitacione> _disponiblesBase = new();
        private List<ETHabitacione> _disponibles = new();
        private List<ETCliente> _clientes = new();
        private List<ETReservacione> _reservaciones = new();
        private ETHabitacione? _habSeleccionada;
        private int _reservaSeleccionadaId;
        private bool _ocupado;
        private bool _inicializado;

        public FrmNuevaReservacion(
            HabitacionControlador habCtrl,
            ReservacionControlador resCtrl,
            ClienteControlador cliCtrl,
            PagoFacturaControlador pagoCtrl,
            SesionActual sesion)
        {
            InitializeComponent();
            _habCtrl = habCtrl;
            _resCtrl = resCtrl;
            _cliCtrl = cliCtrl;
            _pagoCtrl = pagoCtrl;
            _sesion = sesion;

            dtpEntrada.MinDate = DateTime.Today;
            dtpEntrada.Value = DateTime.Today.AddDays(1);
            dtpSalida.MinDate = DateTime.Today.AddDays(1);
            dtpSalida.Value = DateTime.Today.AddDays(3);

            tabLista.Text = _sesion.PuedeGestionarTodasReservaciones ? "Todas las Reservaciones" : "Mis Reservaciones";
            btnPagarAnticipo.Visible = !_sesion.PuedeGestionarTodasReservaciones;

            numAdultos.ValueChanged += CriteriosBusqueda_Changed;
            numNinos.ValueChanged += CriteriosBusqueda_Changed;
            cboTipoFiltro.SelectedIndexChanged += CriteriosBusqueda_Changed;
        }

        private void MostrarCarga(string mensaje = "Procesando...")
        {
            _ocupado = true;
            btnConfirmar.Enabled = false;
            btnBuscarDisp.Enabled = false;
            btnCancelarReserva.Enabled = false;
            btnPagarAnticipo.Enabled = false;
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
            btnBuscarDisp.Enabled = true;
            btnConfirmar.Enabled = _habSeleccionada != null;
            if (dgvReservas.CurrentRow != null && dgvReservas.CurrentRow.Index >= 0 && dgvReservas.CurrentRow.Index < _reservaciones.Count)
                ActualizarEstadoAccionesLista(_reservaciones[dgvReservas.CurrentRow.Index]);
            Cursor = Cursors.Default;
        }

        private async void FrmNuevaReservacion_Load(object? sender, EventArgs e) => await CargarInicialAsync();
        private async void btnBuscarDisp_Click(object? sender, EventArgs e) => await BuscarDisponiblesAsync();
        private async void btnConfirmar_Click(object? sender, EventArgs e) => await ConfirmarReservacionAsync();
        private async void btnRefrescarLista_Click(object? sender, EventArgs e) => await CargarReservacionesAsync();
        private async void btnCancelarReserva_Click(object? sender, EventArgs e) => await CancelarSeleccionadaAsync();
        private async void btnPagarAnticipo_Click(object? sender, EventArgs e) => await PagarAnticipoSeleccionadaAsync();
        private void FiltrosAmenidades_CheckedChanged(object? sender, EventArgs e) => AplicarFiltrosAmenidades();

        private void Fechas_ValueChanged(object? sender, EventArgs e)
        {
            if (dtpSalida.Value.Date <= dtpEntrada.Value.Date && dtpEntrada.Value.Date < dtpSalida.MaxDate.Date)
                dtpSalida.Value = dtpEntrada.Value.Date.AddDays(1);

            if (_inicializado)
                InvalidarDisponibilidadPorCambio();
            else
                ActualizarCotizacion();
        }

        private void CriteriosBusqueda_Changed(object? sender, EventArgs e)
        {
            if (_inicializado)
                InvalidarDisponibilidadPorCambio();
        }

        // Invalida la lista de disponibles cuando cambian fechas, huéspedes o tipo para evitar cotizar datos obsoletos
        private void InvalidarDisponibilidadPorCambio()
        {
            _habSeleccionada = null;
            _disponiblesBase.Clear();
            _disponibles.Clear();
            RenderizarTarjetasDisponibles();
            lblPaso1.Text = "1. Cambiaste fechas/huéspedes — pulsa 'Buscar Disponibles' para actualizar";
            ActualizarCotizacion();
        }

        /// <summary>
        /// Carga catálogos iniciales, restringe el selector de cliente según el rol y ejecuta la primera búsqueda.
        /// </summary>
        private async Task CargarInicialAsync()
        {
            if (_ocupado) return;
            try
            {
                MostrarCarga("Cargando catálogo y disponibilidad...");
                var tTipos = _habCtrl.ListarTiposAsync();
                var tCli = _cliCtrl.ListarAsync();
                var tHab = _habCtrl.ListarAsync();
                await Task.WhenAll(tTipos, tCli, tHab);
                if (IsDisposed) return;

                if (!tTipos.Result.Success || !tCli.Result.Success || !tHab.Result.Success)
                {
                    var err = !tTipos.Result.Success ? tTipos.Result.Error : (!tCli.Result.Success ? tCli.Result.Error : tHab.Result.Error);
                    MessageBox.Show(string.IsNullOrWhiteSpace(err) ? "No se pudo cargar todo el catálogo desde la API." : err, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                _tipos = tTipos.Result.Data?.ToList() ?? new();
                _clientes = tCli.Result.Data?.Where(c => c.Activo).ToList() ?? new();
                _habitacionesPorId = (tHab.Result.Data ?? Enumerable.Empty<ETHabitacione>()).ToDictionary(h => h.Id);

                var listaTipos = new List<ETTiposHabitacion> { new() { Id = 0, Nombre = "Todos los tipos" } };
                listaTipos.AddRange(_tipos);
                cboTipoFiltro.DataSource = listaTipos;
                cboTipoFiltro.DisplayMember = "Nombre";
                cboTipoFiltro.ValueMember = "Id";

                if (!_sesion.PuedeGestionarTodasReservaciones)
                {
                    var cliId = _sesion.Cliente?.Id ?? _sesion.Usuario?.ClienteId ?? 0;
                    var soloYo = cliId > 0
                        ? _clientes.Where(c => c.Id == cliId).Select(c => new { c.Id, Nombre = $"{c.Nombres} {c.Apellidos} ({c.NumeroDocumento})" }).ToList()
                        : new[] { new { Id = 0, Nombre = "(Cuenta sin perfil de cliente asociado)" } }.ToList();
                    cboCliente.DataSource = soloYo;
                    cboCliente.DisplayMember = "Nombre";
                    cboCliente.ValueMember = "Id";
                    cboCliente.Enabled = false;
                }
                else
                {
                    var cliItems = _clientes.Select(c => new { c.Id, Nombre = $"{c.Nombres} {c.Apellidos} ({c.NumeroDocumento})" }).ToList();
                    cboCliente.DataSource = cliItems;
                    cboCliente.DisplayMember = "Nombre";
                    cboCliente.ValueMember = "Id";
                    cboCliente.Enabled = true;
                }

                await CargarReservacionesInternoAsync();
                await BuscarDisponiblesInternoAsync();
                _inicializado = true;
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al cargar reservaciones: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task BuscarDisponiblesAsync()
        {
            if (_ocupado) return;
            try
            {
                MostrarCarga("Verificando disponibilidad en tiempo real...");
                await BuscarDisponiblesInternoAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al consultar disponibilidad: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        // Consulta en la API las habitaciones libres para el rango de fechas, capacidad y tipo seleccionados
        private async Task BuscarDisponiblesInternoAsync()
        {
            int huespedes = (int)(numAdultos.Value + numNinos.Value);
            int? tipoId = cboTipoFiltro.SelectedValue is int id && id > 0 ? id : null;

            var resp = await _habCtrl.DisponiblesAsync(dtpEntrada.Value.Date, dtpSalida.Value.Date, huespedes, tipoId);
            if (!resp.Success)
            {
                MessageBox.Show(resp.Error, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Permite habitaciones activas en estado 'Disponible' o 'Reservada' sin traslape en las fechas elegidas
            _disponiblesBase = (resp.Data ?? Enumerable.Empty<ETHabitacione>())
                .Where(h => h.Activo &&
                    (string.Equals(h.EstadoOperativo, "Disponible", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(h.EstadoOperativo, "Reservada", StringComparison.OrdinalIgnoreCase)))
                .ToList();

            AplicarFiltrosAmenidades();
        }

        private void AplicarFiltrosAmenidades()
        {
            IEnumerable<ETHabitacione> q = _disponiblesBase;
            if (chkSoloVistaMar.Checked) q = q.Where(h => h.TieneVistaMar);
            if (chkSoloJacuzzi.Checked) q = q.Where(h => h.TieneJacuzzi);

            _disponibles = q.ToList();
            if (_habSeleccionada == null || !_disponibles.Any(h => h.Id == _habSeleccionada.Id))
                _habSeleccionada = _disponibles.FirstOrDefault();

            int noches = Math.Max(1, (int)Math.Ceiling((dtpSalida.Value.Date - dtpEntrada.Value.Date).TotalDays));
            lblPaso1.Text = $"1. Habitaciones disponibles ({_disponibles.Count} encontrada(s) · {noches} noche(s))";

            RenderizarTarjetasDisponibles();
            ActualizarCotizacion();
        }

        private void RenderizarTarjetasDisponibles()
        {
            flowDisponibles.SuspendLayout();
            foreach (Control old in flowDisponibles.Controls) old.Dispose();
            flowDisponibles.Controls.Clear();

            if (_disponibles.Count == 0)
            {
                var lblVacio = new Label
                {
                    Text = "No hay habitaciones disponibles para las fechas y filtros seleccionados.",
                    Font = TemaMinimalista.FuenteNormal,
                    ForeColor = TemaMinimalista.TextoSecundario,
                    AutoSize = true,
                    Padding = new Padding(8, 16, 8, 8)
                };
                flowDisponibles.Controls.Add(lblVacio);
                flowDisponibles.ResumeLayout();
                return;
            }

            foreach (var h in _disponibles)
            {
                var tipo = _tipos.FirstOrDefault(t => t.Id == h.TipoHabitacionId);
                bool seleccionada = _habSeleccionada != null && _habSeleccionada.Id == h.Id;
                var colorBarra = seleccionada ? TemaMinimalista.Primario : TemaMinimalista.ColorEstadoHabitacion(h.EstadoOperativo);

                var card = new Panel
                {
                    Size = new Size(232, 168),
                    BackColor = seleccionada ? Color.FromArgb(239, 246, 255) : Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(6),
                    Cursor = Cursors.Hand
                };

                var topColor = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 6,
                    BackColor = colorBarra
                };

                var lblTipoC = new Label
                {
                    Text = (tipo?.Nombre ?? $"Tipo #{h.TipoHabitacionId}").ToUpperInvariant(),
                    Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                    ForeColor = TemaMinimalista.Primario,
                    Location = new Point(10, 12),
                    Size = new Size(134, 15)
                };

                var lblEstado = new Label
                {
                    Text = h.EstadoOperativo,
                    Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                    ForeColor = TemaMinimalista.ColorEstadoHabitacion(h.EstadoOperativo),
                    Location = new Point(146, 12),
                    Size = new Size(74, 15),
                    TextAlign = ContentAlignment.TopRight
                };

                var lblNum = new Label
                {
                    Text = $"Hab. #{h.Numero} · Piso {h.Piso}",
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                    ForeColor = TemaMinimalista.TextoPrincipal,
                    Location = new Point(10, 32),
                    Size = new Size(210, 22)
                };

                var capacidad = tipo != null ? $"Capacidad: {tipo.CapacidadAdultos} adultos / {tipo.CapacidadNinos} niños" : "Capacidad estándar";
                var lblCap = new Label
                {
                    Text = capacidad,
                    Font = new Font("Segoe UI", 8F),
                    ForeColor = TemaMinimalista.TextoSecundario,
                    Location = new Point(10, 56),
                    Size = new Size(210, 18)
                };

                var amen = new List<string>();
                if (h.TieneVistaMar) amen.Add("Vista al mar");
                if (h.TieneJacuzzi) amen.Add("Jacuzzi");
                if (h.TieneWifi6) amen.Add("WiFi 6");
                if (h.TieneFrigobar) amen.Add("Frigobar");

                var lblAmen = new Label
                {
                    Text = amen.Count > 0 ? string.Join(" · ", amen) : "Equipamiento estándar",
                    Font = new Font("Segoe UI", 7.5F),
                    ForeColor = TemaMinimalista.TextoSecundario,
                    Location = new Point(10, 78),
                    Size = new Size(210, 28)
                };

                var lblPrecio = new Label
                {
                    Text = $"{(tipo?.PrecioBasePorNoche ?? 0):C2}/noche",
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = TemaMinimalista.Exito,
                    Location = new Point(10, 110),
                    Size = new Size(210, 20)
                };

                var btnSel = new Button
                {
                    Text = seleccionada ? "✓ Seleccionada" : "Seleccionar",
                    Size = new Size(210, 28),
                    Location = new Point(10, 132),
                    BackColor = seleccionada ? TemaMinimalista.Exito : TemaMinimalista.Primario,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
                };
                btnSel.FlatAppearance.BorderSize = 0;

                var habActual = h;
                EventHandler onSelect = (_, _) =>
                {
                    _habSeleccionada = habActual;
                    RenderizarTarjetasDisponibles();
                    ActualizarCotizacion();
                };

                card.Click += onSelect;
                btnSel.Click += onSelect;
                foreach (Control c in new Control[] { lblTipoC, lblEstado, lblNum, lblCap, lblAmen, lblPrecio })
                {
                    c.Click += onSelect;
                    card.Controls.Add(c);
                }
                card.Controls.Add(btnSel);
                card.Controls.Add(topColor);
                flowDisponibles.Controls.Add(card);
            }

            flowDisponibles.ResumeLayout();
        }

        /// <summary>
        /// Calcula la proyección de noches, subtotal, IVA (13%), total estimado y anticipo mínimo (30%).
        /// </summary>
        private void ActualizarCotizacion()
        {
            if (_habSeleccionada == null)
            {
                lblAmenidadesSel.Text = "No hay habitaciones disponibles para los filtros seleccionados.";
                lblResumenCotizacion.Text = "Cambia las fechas, huéspedes o filtros y pulsa 'Buscar Disponibles'.";
                btnConfirmar.Enabled = false;
                return;
            }

            btnConfirmar.Enabled = true;
            var noches = Math.Max(1, (int)Math.Ceiling((dtpSalida.Value.Date - dtpEntrada.Value.Date).TotalDays));
            var tipo = _tipos.FirstOrDefault(t => t.Id == _habSeleccionada.TipoHabitacionId);
            var tarifa = tipo?.PrecioBasePorNoche ?? 0m;
            var subtotal = noches * tarifa;
            var iva = Math.Round(subtotal * 0.13m, 2);
            var total = subtotal + iva;
            var anticipo = Math.Round(total * 0.30m, 2);

            var extras = new List<string> { $"Hab. #{_habSeleccionada.Numero}", $"Piso {_habSeleccionada.Piso}" };
            if (_habSeleccionada.TieneVistaMar) extras.Add("Vista al mar");
            if (_habSeleccionada.TieneJacuzzi) extras.Add("Jacuzzi");
            lblAmenidadesSel.Text = string.Join("  ·  ", extras);

            lblResumenCotizacion.Text =
                $"Habitación: #{_habSeleccionada.Numero} ({tipo?.Nombre})\n" +
                $"Estadía: {dtpEntrada.Value:dd/MM} al {dtpSalida.Value:dd/MM} ({noches} noche/s · {tarifa:C2}/noche)\n" +
                $"Subtotal hospedaje: {subtotal:C2}\n" +
                $"IVA (13%): {iva:C2}\n" +
                $"TOTAL PROYECTADO: {total:C2}\n" +
                $"Anticipo mínimo (30%): {anticipo:C2}";
        }

        /// <summary>
        /// Crea la reservación en estado 'Pendiente Pago' y, si es huésped, ofrece abrir el modal de anticipo.
        /// </summary>
        private async Task ConfirmarReservacionAsync()
        {
            if (_ocupado) return;
            if (_habSeleccionada == null)
            {
                MessageBox.Show("Selecciona una habitación disponible.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!string.Equals(_habSeleccionada.EstadoOperativo, "Disponible", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(_habSeleccionada.EstadoOperativo, "Reservada", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"La habitación #{_habSeleccionada.Numero} no está disponible (estado: '{_habSeleccionada.EstadoOperativo}').", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboCliente.SelectedValue is not int clienteId || clienteId <= 0)
            {
                MessageBox.Show("Selecciona el cliente titular.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dto = new ETReservacione
            {
                ClienteId = clienteId,
                HabitacionId = _habSeleccionada.Id,
                UsuarioRegistroId = _sesion.Usuario?.Id > 0 ? _sesion.Usuario.Id : null,
                FechaInicio = dtpEntrada.Value.Date,
                FechaFin = dtpSalida.Value.Date,
                CantidadAdultos = (int)numAdultos.Value,
                CantidadNinos = (int)numNinos.Value,
                CantidadHuespedes = (int)(numAdultos.Value + numNinos.Value),
                PorcentajeIva = 13.00m,
                Estado = "Pendiente Pago",
                Observaciones = txtObservaciones.Text.Trim()
            };

            ETReservacione? nuevaReserva = null;
            try
            {
                MostrarCarga("Confirmando reservación...");
                var resp = await _resCtrl.InsertarAsync(dto);
                if (IsDisposed) return;
                if (!resp.Success || resp.Data == null)
                {
                    MessageBox.Show(resp.Error, "No se pudo reservar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                nuevaReserva = resp.Data;
                _reservaSeleccionadaId = nuevaReserva.Id;
                txtObservaciones.Clear();
                await CargarReservacionesInternoAsync();
                await BuscarDisponiblesInternoAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al crear la reservación: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }

            if (nuevaReserva == null) return;

            if (!_sesion.PuedeGestionarTodasReservaciones)
            {
                var pagarAhora = MessageBox.Show(
                    $"¡Reservación {nuevaReserva.Codigo} creada con éxito!\n\n" +
                    $"Total: {nuevaReserva.CostoTotal:C2}\n" +
                    $"Anticipo mínimo (30%): {nuevaReserva.MontoAnticipoRequerido:C2}\n\n" +
                    "¿Deseas realizar el pago o adelanto ahora mismo?",
                    "Reservación Creada",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                tabControl.SelectedTab = tabLista;

                if (pagarAhora == DialogResult.Yes)
                {
                    using var frmPago = new FrmPagoAnticipo(_pagoCtrl, _sesion, nuevaReserva);
                    if (frmPago.ShowDialog(this) == DialogResult.OK)
                        await CargarReservacionesAsync();
                }
            }
            else
            {
                MessageBox.Show(
                    $"Reservación {nuevaReserva.Codigo} creada con éxito.\nTotal: {nuevaReserva.CostoTotal:C2}\nAnticipo (30%): {nuevaReserva.MontoAnticipoRequerido:C2}",
                    "Reservación Creada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private async Task CargarReservacionesAsync()
        {
            if (_ocupado) return;
            try
            {
                MostrarCarga("Cargando reservaciones...");
                await CargarReservacionesInternoAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al cargar reservaciones: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task CargarReservacionesInternoAsync()
        {
            var resp = await _resCtrl.ListarAsync();
            if (IsDisposed) return;
            if (!resp.Success)
            {
                MessageBox.Show(string.IsNullOrWhiteSpace(resp.Error) ? "No se pudieron cargar las reservaciones." : resp.Error, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            var lista = resp.Data?.ToList() ?? new();

            if (!_sesion.PuedeGestionarTodasReservaciones)
            {
                var cliId = _sesion.Cliente?.Id ?? _sesion.Usuario?.ClienteId ?? 0;
                lista = cliId > 0 ? lista.Where(r => r.ClienteId == cliId).ToList() : new List<ETReservacione>();
            }

            _reservaciones = lista.OrderByDescending(r => r.FechaRegistro).ToList();

            var prevId = _reservaSeleccionadaId;
            dgvReservas.SelectionChanged -= dgvReservas_SelectionChanged;
            dgvReservas.DataSource = _reservaciones.Select(r =>
            {
                var numHab = _habitacionesPorId.TryGetValue(r.HabitacionId, out var h) ? $"#{h.Numero}" : $"#{r.HabitacionId}";
                return new
                {
                    r.Codigo,
                    Hab = numHab,
                    Entrada = r.FechaInicio.ToString("dd/MM/yyyy"),
                    Salida = r.FechaFin.ToString("dd/MM/yyyy"),
                    Huespedes = r.CantidadHuespedes,
                    r.Estado,
                    Total = r.CostoTotal.ToString("C2"),
                    Pagado = r.TotalPagado.ToString("C2"),
                    Saldo = r.SaldoPendiente.ToString("C2")
                };
            }).ToList();

            int idx = _reservaciones.FindIndex(r => r.Id == prevId);
            if (idx < 0 && _reservaciones.Count > 0) idx = 0;

            if (idx >= 0 && idx < dgvReservas.Rows.Count)
            {
                dgvReservas.ClearSelection();
                dgvReservas.Rows[idx].Selected = true;
                dgvReservas.CurrentCell = dgvReservas.Rows[idx].Cells[0];
                _reservaSeleccionadaId = _reservaciones[idx].Id;
                ActualizarEstadoAccionesLista(_reservaciones[idx]);
            }
            else
            {
                ActualizarEstadoAccionesLista(null);
            }
            dgvReservas.SelectionChanged += dgvReservas_SelectionChanged;
        }

        private void dgvReservas_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvReservas.CurrentRow == null || dgvReservas.CurrentRow.Index < 0 || dgvReservas.CurrentRow.Index >= _reservaciones.Count)
            {
                ActualizarEstadoAccionesLista(null);
                return;
            }

            var r = _reservaciones[dgvReservas.CurrentRow.Index];
            _reservaSeleccionadaId = r.Id;
            ActualizarEstadoAccionesLista(r);
        }

        private void dgvReservas_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _reservaciones.Count) return;

            var estado = _reservaciones[e.RowIndex].Estado ?? string.Empty;
            var fila = dgvReservas.Rows[e.RowIndex];

            if (estado.Equals("Pendiente Pago", StringComparison.OrdinalIgnoreCase) || estado.Equals("PendientePago", StringComparison.OrdinalIgnoreCase))
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(254, 243, 199);
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(120, 53, 15);
            }
            else if (estado.Equals("Confirmada", StringComparison.OrdinalIgnoreCase))
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(219, 234, 254);
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(30, 58, 138);
            }
            else if (estado.Equals("EnCurso", StringComparison.OrdinalIgnoreCase) || estado.Equals("En Curso", StringComparison.OrdinalIgnoreCase))
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(220, 252, 231);
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(20, 83, 45);
            }
            else if (estado.Equals("Completada", StringComparison.OrdinalIgnoreCase))
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
            }
            else if (estado.Equals("Cancelada", StringComparison.OrdinalIgnoreCase))
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(153, 27, 27);
            }
        }

        private void ActualizarEstadoAccionesLista(ETReservacione? r)
        {
            if (r == null)
            {
                lblDetalleReservaSel.Text = "No hay reservaciones seleccionadas.";
                btnCancelarReserva.Enabled = false;
                btnPagarAnticipo.Enabled = false;
                return;
            }

            var estado = (r.Estado ?? string.Empty).Trim();
            bool esEnCurso = estado.Equals("EnCurso", StringComparison.OrdinalIgnoreCase) || estado.Equals("En Curso", StringComparison.OrdinalIgnoreCase);
            bool esCompletada = estado.Equals("Completada", StringComparison.OrdinalIgnoreCase);
            bool esCancelada = estado.Equals("Cancelada", StringComparison.OrdinalIgnoreCase);

            bool puedeCancelar = !esEnCurso && !esCompletada && !esCancelada;
            bool puedePagar = !esCancelada && !esCompletada && r.SaldoPendiente > 0;

            btnCancelarReserva.Enabled = puedeCancelar;
            btnPagarAnticipo.Enabled = puedePagar;

            var numHab = _habitacionesPorId.TryGetValue(r.HabitacionId, out var h) ? $"Hab. #{h.Numero}" : $"Hab. #{r.HabitacionId}";
            lblDetalleReservaSel.Text =
                $"{r.Codigo} · {numHab} · Estado: {r.Estado} · Total: {r.CostoTotal:C2} · Pagado: {r.TotalPagado:C2} · Saldo: {r.SaldoPendiente:C2}";
        }

        // Cancela una reservación que aún no está en curso ni completada, llevando su saldo pendiente a cero
        private async Task CancelarSeleccionadaAsync()
        {
            if (_ocupado) return;
            if (dgvReservas.CurrentRow == null || dgvReservas.CurrentRow.Index < 0 || dgvReservas.CurrentRow.Index >= _reservaciones.Count)
            {
                MessageBox.Show("Selecciona una reservación de la tabla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var r = _reservaciones[dgvReservas.CurrentRow.Index];
            var estadoActual = r.Estado ?? string.Empty;
            if (estadoActual.Equals("EnCurso", StringComparison.OrdinalIgnoreCase) ||
                estadoActual.Equals("En Curso", StringComparison.OrdinalIgnoreCase) ||
                estadoActual.Equals("Completada", StringComparison.OrdinalIgnoreCase) ||
                estadoActual.Equals("Cancelada", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"No se puede cancelar una reservación en estado '{r.Estado}'.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string avisoSaldo = r.TotalPagado > 0
                ? $"\n\nNota: esta reservación tiene {r.TotalPagado:C2} pagados. Al cancelar, el saldo pendiente pasará a ₡0.00."
                : "\n\nAl cancelar, el saldo pendiente pasará a ₡0.00.";

            if (MessageBox.Show($"¿Seguro que deseas cancelar la reservación {r.Codigo}?{avisoSaldo}", "Confirmar cancelación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            // Clon limpio sin la colección hija para evitar conflictos de rastreo en la actualización
            var dtoCancelar = new ETReservacione
            {
                Id = r.Id,
                Codigo = r.Codigo,
                ClienteId = r.ClienteId,
                HabitacionId = r.HabitacionId,
                UsuarioRegistroId = r.UsuarioRegistroId,
                TemporadaId = r.TemporadaId,
                FechaRegistro = r.FechaRegistro,
                FechaInicio = r.FechaInicio,
                FechaFin = r.FechaFin,
                CantidadAdultos = r.CantidadAdultos,
                CantidadNinos = r.CantidadNinos,
                CantidadHuespedes = r.CantidadHuespedes,
                Estado = "Cancelada",
                NochesHospedaje = r.NochesHospedaje,
                TarifaBasePorNoche = r.TarifaBasePorNoche,
                FactorTemporada = r.FactorTemporada,
                RecargoFinDeSemana = r.RecargoFinDeSemana,
                RecargoPersonasExtra = r.RecargoPersonasExtra,
                DescuentoCliente = r.DescuentoCliente,
                SubtotalHospedaje = r.SubtotalHospedaje,
                PorcentajeIva = r.PorcentajeIva,
                MontoIva = r.MontoIva,
                TotalConsumosRestaurante = r.TotalConsumosRestaurante,
                TotalConsumosMinibarOtros = r.TotalConsumosMinibarOtros,
                AjustesAutorizados = r.AjustesAutorizados,
                CostoTotal = r.CostoTotal,
                PorcentajeAnticipo = r.PorcentajeAnticipo,
                MontoAnticipoRequerido = r.MontoAnticipoRequerido,
                TotalPagado = r.TotalPagado,
                SaldoPendiente = 0m,
                FechaHoraCheckInReal = r.FechaHoraCheckInReal,
                FechaHoraCheckOutReal = r.FechaHoraCheckOutReal,
                CodigoLlaveMagnetica = r.CodigoLlaveMagnetica,
                InspeccionHabitacionOk = r.InspeccionHabitacionOk,
                ObservacionesCheckOut = r.ObservacionesCheckOut,
                Observaciones = r.Observaciones,
                AcompanantesReservas = new List<ETAcompanantesReserva>()
            };

            try
            {
                MostrarCarga("Cancelando reservación...");
                var resp = await _resCtrl.ModificarAsync(dtoCancelar);
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "No se pudo cancelar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show($"La reservación {r.Codigo} fue cancelada correctamente.", "Cancelada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarReservacionesInternoAsync();
                await BuscarDisponiblesInternoAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al cancelar la reservación: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        // Abre el diálogo de pago de anticipo/abono para la reservación seleccionada por el huésped
        private async Task PagarAnticipoSeleccionadaAsync()
        {
            if (_ocupado) return;
            if (dgvReservas.CurrentRow == null || dgvReservas.CurrentRow.Index < 0 || dgvReservas.CurrentRow.Index >= _reservaciones.Count)
            {
                MessageBox.Show("Selecciona una reservación de la tabla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var r = _reservaciones[dgvReservas.CurrentRow.Index];
            var estadoActual = r.Estado ?? string.Empty;
            if (estadoActual.Equals("Cancelada", StringComparison.OrdinalIgnoreCase) ||
                estadoActual.Equals("Completada", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"No se pueden registrar pagos para una reservación en estado '{r.Estado}'.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (r.SaldoPendiente <= 0)
            {
                MessageBox.Show($"La reservación {r.Codigo} ya se encuentra pagada en su totalidad.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var frmPago = new FrmPagoAnticipo(_pagoCtrl, _sesion, r);
            if (frmPago.ShowDialog(this) == DialogResult.OK)
                await CargarReservacionesAsync();
        }
    }
}
