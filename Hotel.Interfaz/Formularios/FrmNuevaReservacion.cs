using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    public partial class FrmNuevaReservacion : Form
    {
        private readonly HabitacionControlador _habCtrl;
        private readonly ReservacionControlador _resCtrl;
        private readonly ClienteControlador _cliCtrl;
        private readonly PagoFacturaControlador _pagoCtrl;
        private readonly SesionActual _sesion;

        private List<ETTiposHabitacion> _tipos = new();
        private List<ETHabitacione> _disponibles = new();
        private List<ETCliente> _clientes = new();
        private List<ETReservacione> _reservaciones = new();
        private ETHabitacione? _habSeleccionada;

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

            dtpEntrada.Value = DateTime.Today.AddDays(1);
            dtpSalida.Value = DateTime.Today.AddDays(3);
            tabLista.Text = _sesion.PuedeGestionarTodasReservaciones ? "Todas las Reservaciones" : "Mis Reservaciones";
            btnPagarAnticipo.Visible = !_sesion.PuedeGestionarTodasReservaciones;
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

        private async void FrmNuevaReservacion_Load(object? sender, EventArgs e) => await CargarInicialAsync();
        private void Fechas_ValueChanged(object? sender, EventArgs e) => ActualizarCotizacion();
        private async void btnBuscarDisp_Click(object? sender, EventArgs e) => await BuscarDisponiblesAsync();
        private async void btnConfirmar_Click(object? sender, EventArgs e) => await ConfirmarReservacionAsync();
        private async void btnRefrescarLista_Click(object? sender, EventArgs e) => await CargarReservacionesAsync();
        private async void btnCancelarReserva_Click(object? sender, EventArgs e) => await CancelarSeleccionadaAsync();
        private async void btnPagarAnticipo_Click(object? sender, EventArgs e) => await PagarAnticipoSeleccionadaAsync();

        private void dgvDisponibles_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < _disponibles.Count)
            {
                _habSeleccionada = _disponibles[e.RowIndex];
                ActualizarCotizacion();
            }
        }

        private async Task CargarInicialAsync()
        {
            try
            {
                MostrarCarga("Cargando catálogo y disponibilidad...");
                var tTipos = _habCtrl.ListarTiposAsync();
                var tCli = _cliCtrl.ListarAsync();
                await Task.WhenAll(tTipos, tCli);

                _tipos = tTipos.Result.Data?.ToList() ?? new();
                _clientes = tCli.Result.Data?.Where(c => c.Activo).ToList() ?? new();

                var listaTipos = new List<ETTiposHabitacion> { new() { Id = 0, Nombre = "Todos los tipos" } };
                listaTipos.AddRange(_tipos);
                cboTipoFiltro.DataSource = listaTipos;
                cboTipoFiltro.DisplayMember = "Nombre";
                cboTipoFiltro.ValueMember = "Id";

                var cliItems = _clientes.Select(c => new { c.Id, Nombre = $"{c.Nombres} {c.Apellidos} ({c.NumeroDocumento})" }).ToList();
                cboCliente.DataSource = cliItems;
                cboCliente.DisplayMember = "Nombre";
                cboCliente.ValueMember = "Id";

                if (!_sesion.PuedeGestionarTodasReservaciones)
                {
                    var cliId = _sesion.Cliente?.Id ?? _sesion.Usuario?.ClienteId ?? 0;
                    if (cliId > 0)
                    {
                        cboCliente.SelectedValue = cliId;
                        cboCliente.Enabled = false;
                    }
                }

                await CargarReservacionesInternoAsync();
                await BuscarDisponiblesInternoAsync();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task BuscarDisponiblesAsync()
        {
            try
            {
                MostrarCarga("Verificando disponibilidad en tiempo real...");
                await BuscarDisponiblesInternoAsync();
            }
            finally
            {
                OcultarCarga();
            }
        }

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

            _disponibles = resp.Data?.ToList() ?? new();
            _habSeleccionada = _disponibles.FirstOrDefault();

            dgvDisponibles.DataSource = _disponibles.Select(h =>
            {
                var tipo = _tipos.FirstOrDefault(t => t.Id == h.TipoHabitacionId);
                return new
                {
                    h.Id,
                    h.Numero,
                    h.Piso,
                    Tipo = tipo?.Nombre ?? $"Tipo #{h.TipoHabitacionId}",
                    Capacidad = tipo != null ? $"{tipo.CapacidadAdultos}A / {tipo.CapacidadNinos}N" : "-",
                    TarifaNoche = (tipo?.PrecioBasePorNoche ?? 0).ToString("C2"),
                    VistaMar = h.TieneVistaMar ? "Sí" : "No",
                    Jacuzzi = h.TieneJacuzzi ? "Sí" : "No"
                };
            }).ToList();

            ActualizarCotizacion();
        }

        private void ActualizarCotizacion()
        {
            if (_habSeleccionada == null)
            {
                lblResumenCotizacion.Text = "No hay habitaciones disponibles para los criterios elegidos.";
                return;
            }

            var noches = Math.Max(1, (int)Math.Ceiling((dtpSalida.Value.Date - dtpEntrada.Value.Date).TotalDays));
            var tipo = _tipos.FirstOrDefault(t => t.Id == _habSeleccionada.TipoHabitacionId);
            var tarifa = tipo?.PrecioBasePorNoche ?? 0m;
            var subtotal = noches * tarifa;
            var iva = Math.Round(subtotal * 0.13m, 2);
            var total = subtotal + iva;
            var anticipo = Math.Round(total * 0.30m, 2);

            lblResumenCotizacion.Text =
                $"Habitación: #{_habSeleccionada.Numero} ({tipo?.Nombre})\n" +
                $"Estadía: {noches} noche(s) · {tarifa:C2}/noche\n" +
                $"Subtotal hospedaje: {subtotal:C2}\n" +
                $"IVA (13%): {iva:C2}\n" +
                $"TOTAL PROYECTADO: {total:C2}\n" +
                $"Anticipo mínimo (30%): {anticipo:C2}";
        }

        private async Task ConfirmarReservacionAsync()
        {
            if (_habSeleccionada == null)
            {
                MessageBox.Show("Selecciona una habitación disponible.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            try
            {
                MostrarCarga("Confirmando reservación...");
                var resp = await _resCtrl.InsertarAsync(dto);
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "No se pudo reservar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(
                    $"Reservación {resp.Data?.Codigo} creada con éxito.\nTotal: {resp.Data?.CostoTotal:C2}\nAnticipo (30%): {resp.Data?.MontoAnticipoRequerido:C2}",
                    "Reservación Creada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtObservaciones.Clear();
                await CargarReservacionesInternoAsync();
                await BuscarDisponiblesInternoAsync();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task CargarReservacionesAsync()
        {
            try
            {
                MostrarCarga("Cargando reservaciones...");
                await CargarReservacionesInternoAsync();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task CargarReservacionesInternoAsync()
        {
            var resp = await _resCtrl.ListarAsync();
            var lista = resp.Data?.ToList() ?? new();

            if (!_sesion.EsAdministrador)
            {
                var cliId = _sesion.Cliente?.Id ?? _sesion.Usuario?.ClienteId ?? 0;
                if (cliId > 0) lista = lista.Where(r => r.ClienteId == cliId).ToList();
            }

            _reservaciones = lista.OrderByDescending(r => r.FechaRegistro).ToList();
            dgvReservas.DataSource = _reservaciones.Select(r => new
            {
                r.Id,
                r.Codigo,
                Entrada = r.FechaInicio.ToString("dd/MM/yyyy"),
                Salida = r.FechaFin.ToString("dd/MM/yyyy"),
                Huespedes = r.CantidadHuespedes,
                r.Estado,
                Total = r.CostoTotal.ToString("C2"),
                Pagado = r.TotalPagado.ToString("C2"),
                Saldo = r.SaldoPendiente.ToString("C2")
            }).ToList();
        }

        private async Task CancelarSeleccionadaAsync()
        {
            if (dgvReservas.CurrentRow == null || dgvReservas.CurrentRow.Index >= _reservaciones.Count)
            {
                MessageBox.Show("Selecciona una reservación de la tabla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var r = _reservaciones[dgvReservas.CurrentRow.Index];
            if (r.Estado == "EnCurso" || r.Estado == "Completada" || r.Estado == "Cancelada")
            {
                MessageBox.Show($"No se puede cancelar una reservación en estado '{r.Estado}'.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"¿Cancelar la reservación {r.Codigo}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            r.Estado = "Cancelada";
            try
            {
                MostrarCarga("Cancelando reservación...");
                var resp = await _resCtrl.ModificarAsync(r);
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                await CargarReservacionesInternoAsync();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task PagarAnticipoSeleccionadaAsync()
        {
            if (dgvReservas.CurrentRow == null || dgvReservas.CurrentRow.Index >= _reservaciones.Count)
            {
                MessageBox.Show("Selecciona una reservación de la tabla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var r = _reservaciones[dgvReservas.CurrentRow.Index];
            if (r.Estado != "Pendiente Pago" && r.Estado != "PendientePago")
            {
                MessageBox.Show($"La reservación {r.Codigo} no tiene anticipo pendiente (estado: '{r.Estado}').", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (FrmPagoAnticipo.CalcularAnticipoPendiente(r) <= 0)
            {
                MessageBox.Show($"La reservación {r.Codigo} ya tiene cubierto su anticipo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var frmPago = new FrmPagoAnticipo(_pagoCtrl, _sesion, r);
            if (frmPago.ShowDialog(this) == DialogResult.OK)
                await CargarReservacionesAsync();
        }
    }
}
