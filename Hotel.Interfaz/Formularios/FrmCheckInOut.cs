using System.Text;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    /// <summary>
    /// Módulo operativo para gestionar pagos, Check-In, Check-Out y emisión de facturas detalladas.
    /// Utilizado por los roles Administrador y Recepción.
    /// </summary>
    public partial class FrmCheckInOut : Form
    {
        private readonly ReservacionControlador _resCtrl;
        private readonly PagoFacturaControlador _pagoCtrl;
        private readonly ClienteControlador _cliCtrl;
        private readonly HabitacionControlador _habCtrl;
        private readonly RestauranteControlador _restCtrl;
        private readonly SesionActual _sesion;

        private List<ETReservacione> _reservas = new();
        private List<ETReservacione> _filtradas = new();
        private Dictionary<int, ETCliente> _clientesPorId = new();
        private Dictionary<int, ETHabitacione> _habitacionesPorId = new();
        private Dictionary<int, ETTiposHabitacion> _tiposPorId = new();
        private Dictionary<int, ETFactura> _facturasPorReserva = new();
        private Dictionary<int, ETPlatillo> _platillosPorId = new();

        private List<ETPago> _pagosReserva = new();
        private List<ETPedidosRestaurante> _pedidosReserva = new();
        private List<ETDetalleFactura> _lineasVistaPrevia = new();
        private ETReservacione? _seleccionada;
        private int _reservaSeleccionadaId;

        public FrmCheckInOut(
            ReservacionControlador resCtrl,
            PagoFacturaControlador pagoCtrl,
            ClienteControlador cliCtrl,
            HabitacionControlador habCtrl,
            RestauranteControlador restCtrl,
            SesionActual sesion)
        {
            InitializeComponent();
            _resCtrl = resCtrl;
            _pagoCtrl = pagoCtrl;
            _cliCtrl = cliCtrl;
            _habCtrl = habCtrl;
            _restCtrl = restCtrl;
            _sesion = sesion;

            cboMetodoPago.SelectedIndex = 0;
            cboEstadoFiltro.SelectedIndex = 0;
        }

        private void MostrarCarga(string mensaje = "Procesando...")
        {
            _ocupado = true;
            btnRegistrarPago.Enabled = false;
            btnCheckIn.Enabled = false;
            btnCheckOut.Enabled = false;
            btnEmitirFactura.Enabled = false;
            btnRefrescar.Enabled = false;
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
            btnRefrescar.Enabled = true;
            if (_seleccionada != null)
            {
                ActualizarPanelResumen(_seleccionada);
                ActualizarFacturacionDetallada(_seleccionada);
            }
            Cursor = Cursors.Default;
        }

        private bool _ocupado;

        private async void FrmCheckInOut_Load(object? sender, EventArgs e) => await CargarTodoAsync();
        private async void btnRefrescar_Click(object? sender, EventArgs e) => await CargarTodoAsync();
        private void cboEstadoFiltro_SelectedIndexChanged(object? sender, EventArgs e) => FiltrarTabla();
        private void txtBuscar_TextChanged(object? sender, EventArgs e) => FiltrarTabla();
        private async void btnRegistrarPago_Click(object? sender, EventArgs e) => await RegistrarPagoAsync();
        private async void btnCheckIn_Click(object? sender, EventArgs e) => await EjecutarCheckInAsync();
        private async void btnCheckOut_Click(object? sender, EventArgs e) => await EjecutarCheckOutAsync();
        private async void btnEmitirFactura_Click(object? sender, EventArgs e) => await EmitirFacturaAsync();
        private void btnVerComprobante_Click(object? sender, EventArgs e) => MostrarComprobanteDetallado();

        private void btnMontoAnticipo_Click(object? sender, EventArgs e)
        {
            if (_seleccionada == null) return;
            var anticipoFaltante = Math.Max(0m, _seleccionada.MontoAnticipoRequerido - _seleccionada.TotalPagado);
            if (_seleccionada.SaldoPendiente > 0 && anticipoFaltante > _seleccionada.SaldoPendiente)
                anticipoFaltante = _seleccionada.SaldoPendiente;

            if (anticipoFaltante > 0m)
                numMonto.Value = Math.Clamp(anticipoFaltante, numMonto.Minimum, numMonto.Maximum);
            else
                MessageBox.Show("El anticipo mínimo (30%) ya se encuentra cubierto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnMontoSaldo_Click(object? sender, EventArgs e)
        {
            if (_seleccionada == null) return;
            if (_seleccionada.SaldoPendiente > 0m)
                numMonto.Value = Math.Clamp(_seleccionada.SaldoPendiente, numMonto.Minimum, numMonto.Maximum);
            else
                MessageBox.Show("Esta reservación ya no tiene saldo pendiente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Carga en paralelo reservaciones, catálogos auxiliares e historial de facturas para operar la vista.
        /// </summary>
        private async Task CargarTodoAsync(bool enfocarPestanaSugerida = false)
        {
            if (_ocupado) return;
            try
            {
                MostrarCarga("Cargando reservaciones, pagos y facturación...");

                var tRes = _resCtrl.ListarAsync();
                var tCli = _cliCtrl.ListarAsync();
                var tHab = _habCtrl.ListarAsync();
                var tTip = _habCtrl.ListarTiposAsync();
                var tFac = _pagoCtrl.ListarFacturasAsync();
                var tPla = _restCtrl.ListarPlatillosAsync();
                await Task.WhenAll(tRes, tCli, tHab, tTip, tFac, tPla);
                if (IsDisposed) return;

                if (!tRes.Result.Success)
                {
                    MessageBox.Show(tRes.Result.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!tFac.Result.Success)
                {
                    MessageBox.Show("Advertencia: no se pudo consultar el historial de facturas. Intenta recargar antes de emitir nuevas facturas.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                _clientesPorId = (tCli.Result.Data ?? Enumerable.Empty<ETCliente>()).ToDictionary(c => c.Id);
                _habitacionesPorId = (tHab.Result.Data ?? Enumerable.Empty<ETHabitacione>()).ToDictionary(h => h.Id);
                _tiposPorId = (tTip.Result.Data ?? Enumerable.Empty<ETTiposHabitacion>()).ToDictionary(t => t.Id);
                _platillosPorId = (tPla.Result.Data ?? Enumerable.Empty<ETPlatillo>()).ToDictionary(p => p.Id);
                _facturasPorReserva = (tFac.Result.Data ?? Enumerable.Empty<ETFactura>())
                    .GroupBy(f => f.ReservacionId)
                    .ToDictionary(g => g.Key, g => g.OrderByDescending(f => f.FechaEmision).First());

                _reservas = (tRes.Result.Data ?? Enumerable.Empty<ETReservacione>())
                    .OrderByDescending(r => r.FechaRegistro)
                    .ToList();

                FiltrarTabla(enfocarPestanaSugerida);
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al cargar operaciones: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        private string ObtenerNombreCliente(int clienteId)
        {
            return _clientesPorId.TryGetValue(clienteId, out var c)
                ? $"{c.Nombres} {c.Apellidos}".Trim()
                : $"Cliente #{clienteId}";
        }

        private string ObtenerHabitacionCorta(int habitacionId)
        {
            return _habitacionesPorId.TryGetValue(habitacionId, out var h)
                ? $"#{h.Numero}"
                : $"#{habitacionId}";
        }

        private string ObtenerHabitacionConTipo(int habitacionId)
        {
            if (_habitacionesPorId.TryGetValue(habitacionId, out var h))
            {
                var tipo = _tiposPorId.TryGetValue(h.TipoHabitacionId, out var t) ? t.Nombre : string.Empty;
                return string.IsNullOrWhiteSpace(tipo) ? $"Hab. #{h.Numero}" : $"Hab. #{h.Numero} ({tipo})";
            }
            return $"Hab. #{habitacionId}";
        }

        // Filtra reservaciones por estado operativo y búsqueda libre preservando la selección vigente
        private void FiltrarTabla(bool enfocarPestanaSugerida = false)
        {
            var filtroEstado = cboEstadoFiltro.SelectedItem?.ToString() ?? "Activas (Operación)";
            var f = txtBuscar.Text.Trim();

            IEnumerable<ETReservacione> q = _reservas;

            if (filtroEstado.StartsWith("Activas", StringComparison.OrdinalIgnoreCase))
            {
                q = q.Where(r =>
                    !string.Equals(r.Estado, "Completada", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(r.Estado, "Cancelada", StringComparison.OrdinalIgnoreCase));
            }
            else if (!filtroEstado.Equals("Todas", StringComparison.OrdinalIgnoreCase))
            {
                q = q.Where(r => string.Equals(r.Estado, filtroEstado, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(f))
            {
                q = q.Where(r =>
                    (r.Codigo ?? string.Empty).Contains(f, StringComparison.OrdinalIgnoreCase) ||
                    (r.Estado ?? string.Empty).Contains(f, StringComparison.OrdinalIgnoreCase) ||
                    ObtenerNombreCliente(r.ClienteId).Contains(f, StringComparison.OrdinalIgnoreCase) ||
                    ObtenerHabitacionCorta(r.HabitacionId).Contains(f, StringComparison.OrdinalIgnoreCase));
            }

            _filtradas = q.ToList();

            var prevId = _reservaSeleccionadaId;
            dgvReservas.SelectionChanged -= dgvReservas_SelectionChanged;
            dgvReservas.DataSource = _filtradas.Select(r => new
            {
                r.Codigo,
                Huesped = ObtenerNombreCliente(r.ClienteId),
                Hab = ObtenerHabitacionCorta(r.HabitacionId),
                Entrada = r.FechaInicio.ToString("dd/MM"),
                Salida = r.FechaFin.ToString("dd/MM"),
                r.Estado,
                Saldo = r.SaldoPendiente.ToString("C2")
            }).ToList();

            int idx = _filtradas.FindIndex(r => r.Id == prevId);
            if (idx < 0 && _filtradas.Count > 0) idx = 0;

            if (idx >= 0 && idx < dgvReservas.Rows.Count)
            {
                dgvReservas.ClearSelection();
                dgvReservas.Rows[idx].Selected = true;
                dgvReservas.CurrentCell = dgvReservas.Rows[idx].Cells[0];
                _seleccionada = _filtradas[idx];
                _reservaSeleccionadaId = _seleccionada.Id;
                _ = CargarDetallesSeleccionadaAsync(_seleccionada, enfocarPestanaSugerida);
            }
            else
            {
                _seleccionada = null;
                LimpiarDetalleSeleccion();
            }

            dgvReservas.SelectionChanged += dgvReservas_SelectionChanged;
        }

        private void dgvReservas_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _filtradas.Count) return;

            var estado = _filtradas[e.RowIndex].Estado ?? string.Empty;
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

        private async void dgvReservas_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvReservas.CurrentRow == null || dgvReservas.CurrentRow.Index < 0 || dgvReservas.CurrentRow.Index >= _filtradas.Count)
            {
                _seleccionada = null;
                LimpiarDetalleSeleccion();
                return;
            }

            _seleccionada = _filtradas[dgvReservas.CurrentRow.Index];
            _reservaSeleccionadaId = _seleccionada.Id;
            await CargarDetallesSeleccionadaAsync(_seleccionada, enfocarPestanaSugerida: true);
        }

        private void LimpiarDetalleSeleccion()
        {
            lblSeleccion.Text = "Selecciona una reservación para operar";
            lblInfoHuesped.Text = "Haz clic en una fila de la izquierda para ver los detalles de estadía, pagos y facturación.";
            lblSiguientePaso.Text = "Guía: Selecciona una reservación para ver el siguiente paso recomendado.";
            lblSiguientePaso.BackColor = Color.FromArgb(239, 246, 255);
            lblSiguientePaso.ForeColor = Color.FromArgb(29, 78, 216);
            ActualizarPasos(null);

            dgvPagosReserva.DataSource = null;
            dgvDetalleFactura.DataSource = null;
            lblFacturaHeader.Text = "Selecciona una reservación para ver o emitir la factura detallada.";
            lblFacturaTotales.Text = "Total: ₡0.00";
            btnRegistrarPago.Enabled = false;
            btnMontoAnticipo.Enabled = false;
            btnMontoSaldo.Enabled = false;
            btnCheckIn.Enabled = false;
            btnCheckOut.Enabled = false;
            btnEmitirFactura.Enabled = false;
            btnVerComprobante.Enabled = false;
        }

        /// <summary>
        /// Carga pagos y pedidos de la reservación seleccionada y enfoca la pestaña correspondiente a su estado.
        /// </summary>
        private async Task CargarDetallesSeleccionadaAsync(ETReservacione r, bool enfocarPestanaSugerida)
        {
            try
            {
                if (IsDisposed) return;
                ActualizarPanelResumen(r);

                var tPagos = _pagoCtrl.ObtenerPagosPorReservacionAsync(r.Id);
                var tPedidos = _restCtrl.ObtenerPedidosPorReservacionAsync(r.Id);
                await Task.WhenAll(tPagos, tPedidos);

                if (IsDisposed || _seleccionada == null || _seleccionada.Id != r.Id) return;

                _pagosReserva = (tPagos.Result.Data ?? Enumerable.Empty<ETPago>())
                    .OrderByDescending(p => p.FechaPago)
                    .ToList();

                _pedidosReserva = (tPedidos.Result.Data ?? Enumerable.Empty<ETPedidosRestaurante>())
                    .Where(p => !string.Equals(p.EstadoPedido, "Cancelado", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(p => p.FechaPedido)
                    .ToList();

                dgvPagosReserva.DataSource = _pagosReserva.Select(p => new
                {
                    Comprobante = p.NumeroComprobante,
                    Fecha = p.FechaPago.ToString("dd/MM HH:mm"),
                    Metodo = p.MetodoPago,
                    Referencia = string.IsNullOrWhiteSpace(p.ReferenciaTransaccion) ? "—" : p.ReferenciaTransaccion,
                    Monto = p.Monto.ToString("C2"),
                    Estado = p.EstadoPago
                }).ToList();

                ActualizarFacturacionDetallada(r);

                if (enfocarPestanaSugerida)
                {
                    var estado = (r.Estado ?? string.Empty).ToLowerInvariant();
                    if (estado is "pendiente pago" or "pendientepago")
                        tabOperaciones.SelectedTab = tabPagos;
                    else if (estado == "confirmada")
                        tabOperaciones.SelectedTab = tabCheckIn;
                    else if (estado is "encurso" or "en curso")
                        tabOperaciones.SelectedTab = tabCheckOut;
                    else if (estado == "completada")
                        tabOperaciones.SelectedTab = tabFactura;
                }
            }
            catch
            {
                // Ignorar si el formulario fue cerrado mientras cargaban los detalles secundarios
            }
        }

        private void ActualizarPanelResumen(ETReservacione r)
        {
            var clienteNombre = ObtenerNombreCliente(r.ClienteId);
            var doc = _clientesPorId.TryGetValue(r.ClienteId, out var cli) ? $" ({cli.NumeroDocumento})" : string.Empty;
            var habTexto = ObtenerHabitacionConTipo(r.HabitacionId);

            lblSeleccion.Text = $"{r.Codigo}  ·  {r.Estado}";
            lblInfoHuesped.Text =
                $"Huésped: {clienteNombre}{doc}  ·  {habTexto}\n" +
                $"Estadía: {r.FechaInicio:dd/MM/yyyy} al {r.FechaFin:dd/MM/yyyy} ({r.NochesHospedaje} noche/s)\n" +
                $"Total: {r.CostoTotal:C2}   |   Pagado: {r.TotalPagado:C2}   |   Saldo: {r.SaldoPendiente:C2}";

            ActualizarPasos(r.Estado);

            var estado = (r.Estado ?? string.Empty).Trim();
            bool esPendiente = estado.Equals("Pendiente Pago", StringComparison.OrdinalIgnoreCase) || estado.Equals("PendientePago", StringComparison.OrdinalIgnoreCase);
            bool esConfirmada = estado.Equals("Confirmada", StringComparison.OrdinalIgnoreCase);
            bool esEnCurso = estado.Equals("EnCurso", StringComparison.OrdinalIgnoreCase) || estado.Equals("En Curso", StringComparison.OrdinalIgnoreCase);
            bool esCompletada = estado.Equals("Completada", StringComparison.OrdinalIgnoreCase);
            bool esCancelada = estado.Equals("Cancelada", StringComparison.OrdinalIgnoreCase);

            // Guía contextual
            if (esPendiente)
            {
                var faltaAnticipo = Math.Max(0m, r.MontoAnticipoRequerido - r.TotalPagado);
                lblSiguientePaso.BackColor = Color.FromArgb(254, 243, 199);
                lblSiguientePaso.ForeColor = Color.FromArgb(146, 64, 14);
                lblSiguientePaso.Text = $"Siguiente paso: Registra al menos el anticipo ({faltaAnticipo:C2}) en '1. Pagos' para confirmar.";
            }
            else if (esConfirmada)
            {
                lblSiguientePaso.BackColor = Color.FromArgb(219, 234, 254);
                lblSiguientePaso.ForeColor = Color.FromArgb(30, 64, 175);
                lblSiguientePaso.Text = "Siguiente paso: Reservación confirmada. Realiza el ingreso en '2. Check-In'.";
            }
            else if (esEnCurso)
            {
                lblSiguientePaso.BackColor = Color.FromArgb(220, 252, 231);
                lblSiguientePaso.ForeColor = Color.FromArgb(22, 101, 52);
                lblSiguientePaso.Text = r.SaldoPendiente > 0
                    ? $"Huésped hospedado (Llave: {r.CodigoLlaveMagnetica ?? "—"}). Saldo pendiente: {r.SaldoPendiente:C2}."
                    : $"Huésped hospedado (Llave: {r.CodigoLlaveMagnetica ?? "—"}). Saldo al día; listo para Check-Out.";
            }
            else if (esCompletada)
            {
                bool facturada = _facturasPorReserva.ContainsKey(r.Id);
                lblSiguientePaso.BackColor = Color.FromArgb(241, 245, 249);
                lblSiguientePaso.ForeColor = Color.FromArgb(51, 65, 85);
                lblSiguientePaso.Text = facturada
                    ? "Estadía finalizada y facturada. Puedes consultar o copiar el comprobante en '4. Facturación'."
                    : "Estadía finalizada. Puedes emitir la factura detallada en '4. Facturación'.";
            }
            else
            {
                lblSiguientePaso.BackColor = Color.FromArgb(254, 226, 226);
                lblSiguientePaso.ForeColor = Color.FromArgb(153, 27, 27);
                lblSiguientePaso.Text = "Esta reservación fue cancelada y no admite operaciones.";
            }

            // Habilitación inteligente de pestaña 1: Pagos
            bool puedePagar = !esCancelada && r.SaldoPendiente > 0;
            btnRegistrarPago.Enabled = puedePagar;
            btnMontoAnticipo.Enabled = puedePagar && r.TotalPagado < r.MontoAnticipoRequerido;
            btnMontoSaldo.Enabled = puedePagar;
            if (r.SaldoPendiente > 0m)
            {
                var sugerido = esPendiente && r.MontoAnticipoRequerido > r.TotalPagado
                    ? Math.Min(r.SaldoPendiente, r.MontoAnticipoRequerido - r.TotalPagado)
                    : r.SaldoPendiente;
                numMonto.Value = Math.Clamp(sugerido, numMonto.Minimum, numMonto.Maximum);
            }

            // Habilitación inteligente de pestaña 2: Check-In
            btnCheckIn.Enabled = esConfirmada;
            txtLlave.Enabled = esConfirmada;
            if (esConfirmada)
            {
                lblEstadoIn.BackColor = Color.FromArgb(240, 253, 244);
                lblEstadoIn.ForeColor = Color.FromArgb(22, 101, 52);
                lblEstadoIn.Text = $"Lista para Check-In.\nAl confirmar, la habitación {ObtenerHabitacionCorta(r.HabitacionId)} pasará automáticamente a estado 'Ocupada'.";
            }
            else if (esPendiente)
            {
                lblEstadoIn.BackColor = Color.FromArgb(254, 249, 195);
                lblEstadoIn.ForeColor = Color.FromArgb(133, 77, 14);
                lblEstadoIn.Text = $"No disponible todavía: la reservación está 'Pendiente Pago'.\nCubre primero el anticipo mínimo ({r.MontoAnticipoRequerido:C2}) en la pestaña '1. Pagos'.";
            }
            else if (esEnCurso || esCompletada)
            {
                var horaIn = r.FechaHoraCheckInReal?.ToString("dd/MM/yyyy HH:mm") ?? "registrado";
                lblEstadoIn.BackColor = Color.FromArgb(248, 250, 252);
                lblEstadoIn.ForeColor = Color.FromArgb(71, 85, 105);
                lblEstadoIn.Text = $"El Check-In ya fue realizado ({horaIn}).\nLlave asignada: {r.CodigoLlaveMagnetica ?? "—"}.";
            }
            else
            {
                lblEstadoIn.BackColor = Color.FromArgb(254, 226, 226);
                lblEstadoIn.ForeColor = Color.FromArgb(153, 27, 27);
                lblEstadoIn.Text = "Reservación cancelada. No se puede realizar Check-In.";
            }

            // Habilitación inteligente de pestaña 3: Check-Out
            btnCheckOut.Enabled = esEnCurso;
            chkInspeccion.Enabled = esEnCurso;
            numAjustes.Enabled = esEnCurso;
            txtObsOut.Enabled = esEnCurso;
            if (esEnCurso)
            {
                if (r.SaldoPendiente > 0)
                {
                    lblEstadoOut.BackColor = Color.FromArgb(254, 249, 195);
                    lblEstadoOut.ForeColor = Color.FromArgb(133, 77, 14);
                    lblEstadoOut.Text = $"Atención: queda un saldo pendiente de {r.SaldoPendiente:C2}.\nSe recomienda cobrar el saldo en '1. Pagos' antes de cerrar la estadía.";
                }
                else
                {
                    lblEstadoOut.BackColor = Color.FromArgb(240, 253, 244);
                    lblEstadoOut.ForeColor = Color.FromArgb(22, 101, 52);
                    lblEstadoOut.Text = $"Cuenta al día (Saldo ₡0.00).\nAl confirmar el Check-Out, la habitación {ObtenerHabitacionCorta(r.HabitacionId)} pasará a 'En Limpieza'.";
                }
            }
            else if (esCompletada)
            {
                var horaOut = r.FechaHoraCheckOutReal?.ToString("dd/MM/yyyy HH:mm") ?? "registrado";
                lblEstadoOut.BackColor = Color.FromArgb(248, 250, 252);
                lblEstadoOut.ForeColor = Color.FromArgb(71, 85, 105);
                lblEstadoOut.Text = $"El Check-Out ya fue completado ({horaOut}).\nPuedes consultar o emitir la factura en la pestaña '4. Facturación'.";
            }
            else
            {
                lblEstadoOut.BackColor = Color.FromArgb(248, 250, 252);
                lblEstadoOut.ForeColor = Color.FromArgb(100, 116, 139);
                lblEstadoOut.Text = "El Check-Out solo se habilita cuando el huésped está 'En Curso' (después del Check-In).";
            }
        }

        private void ActualizarPasos(string? estado)
        {
            var pasos = new[] { lblPaso1, lblPaso2, lblPaso3, lblPaso4 };
            foreach (var p in pasos)
            {
                p.BackColor = Color.FromArgb(241, 245, 249);
                p.ForeColor = Color.FromArgb(148, 163, 184);
            }

            if (string.IsNullOrWhiteSpace(estado)) return;

            if (estado.Equals("Cancelada", StringComparison.OrdinalIgnoreCase))
            {
                lblPaso1.BackColor = Color.FromArgb(254, 226, 226);
                lblPaso1.ForeColor = Color.FromArgb(185, 28, 28);
                return;
            }

            int nivel = estado.ToLowerInvariant() switch
            {
                "pendiente pago" or "pendientepago" => 1,
                "confirmada" => 2,
                "encurso" or "en curso" => 3,
                "completada" => 4,
                _ => 0
            };

            for (int i = 0; i < nivel; i++)
            {
                bool esActual = i == nivel - 1;
                pasos[i].BackColor = esActual
                    ? (nivel == 4 ? Color.FromArgb(22, 163, 74) : Color.FromArgb(37, 99, 235))
                    : Color.FromArgb(219, 234, 254);
                pasos[i].ForeColor = esActual
                    ? Color.White
                    : Color.FromArgb(30, 64, 175);
            }
        }

        private void ActualizarFacturacionDetallada(ETReservacione r)
        {
            _facturasPorReserva.TryGetValue(r.Id, out var facturaExistente);
            _clientesPorId.TryGetValue(r.ClienteId, out var cli);

            string clienteLinea = cli != null
                ? $"{cli.Nombres} {cli.Apellidos} ({cli.TipoDocumento}: {cli.NumeroDocumento}) · {cli.Email}"
                : ObtenerNombreCliente(r.ClienteId);

            if (facturaExistente != null)
            {
                lblFacturaHeader.Text =
                    $"FACTURA EMITIDA: {facturaExistente.NumeroFactura}  ·  Estado: {facturaExistente.EstadoFactura}  ·  Fecha: {facturaExistente.FechaEmision:dd/MM/yyyy HH:mm}\n" +
                    $"Cliente: {clienteLinea}\n" +
                    $"Estancia: {r.Codigo} · {ObtenerHabitacionConTipo(r.HabitacionId)} ({r.FechaInicio:dd/MM/yyyy} - {r.FechaFin:dd/MM/yyyy})";

                _lineasVistaPrevia = (facturaExistente.DetalleFacturas ?? new List<ETDetalleFactura>()).ToList();
                if (_lineasVistaPrevia.Count == 0)
                    _lineasVistaPrevia = ConstruirLineasDetalle(r);

                btnEmitirFactura.Enabled = false;
                btnEmitirFactura.Text = $"✓ Emitida ({facturaExistente.NumeroFactura})";
            }
            else
            {
                bool completada = string.Equals(r.Estado, "Completada", StringComparison.OrdinalIgnoreCase);
                lblFacturaHeader.Text =
                    $"VISTA PREVIA DE FACTURA ({(completada ? "lista para emitir" : "disponible al completar Check-Out")})  ·  Estado reserva: {r.Estado}\n" +
                    $"Cliente: {clienteLinea}\n" +
                    $"Estancia: {r.Codigo} · {ObtenerHabitacionConTipo(r.HabitacionId)} ({r.FechaInicio:dd/MM/yyyy} - {r.FechaFin:dd/MM/yyyy})";

                _lineasVistaPrevia = ConstruirLineasDetalle(r);

                btnEmitirFactura.Enabled = completada;
                btnEmitirFactura.Text = completada ? "✓ Emitir Factura Detallada" : "Emitir Factura (requiere Check-Out)";
            }

            dgvDetalleFactura.DataSource = _lineasVistaPrevia.Select(d => new
            {
                Categoria = d.CategoriaServicio,
                Concepto = d.Descripcion,
                Cant = d.Cantidad,
                Unitario = d.PrecioUnitario.ToString("C2"),
                Subtotal = d.Subtotal.ToString("C2")
            }).ToList();

            var subHosp = facturaExistente?.SubtotalHospedaje ?? r.SubtotalHospedaje;
            var subRest = facturaExistente?.SubtotalRestaurante ?? r.TotalConsumosRestaurante;
            var subOtros = facturaExistente?.SubtotalConsumosAdicionales ?? (r.TotalConsumosMinibarOtros + r.AjustesAutorizados);
            var desc = facturaExistente?.DescuentoTotal ?? r.DescuentoCliente;
            var ivaPct = facturaExistente?.PorcentajeIva ?? r.PorcentajeIva;
            var ivaMonto = facturaExistente?.MontoIva ?? r.MontoIva;
            var totalFac = facturaExistente?.TotalFactura ?? r.CostoTotal;

            lblFacturaTotales.Text =
                $"Hospedaje: {subHosp:C2}   |   Restaurante: {subRest:C2}   |   Otros/Ajustes: {subOtros:C2}   |   Descuento: -{desc:C2}\n" +
                $"IVA ({ivaPct:0.##}%): {ivaMonto:C2}   |   TOTAL FACTURA: {totalFac:C2}\n" +
                $"Total Pagado: {r.TotalPagado:C2}   |   Saldo Pendiente: {r.SaldoPendiente:C2}";

            btnVerComprobante.Enabled = !string.Equals(r.Estado, "Cancelada", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Construye el desglose de líneas de factura (hospedaje, recargos, descuentos, restaurante y ajustes).
        /// </summary>
        private List<ETDetalleFactura> ConstruirLineasDetalle(ETReservacione r)
        {
            var lineas = new List<ETDetalleFactura>();

            // 1. Hospedaje base
            int noches = Math.Max(1, r.NochesHospedaje);
            decimal tarifaEfectiva = Math.Round(r.TarifaBasePorNoche * (r.FactorTemporada > 0 ? r.FactorTemporada : 1m), 2);
            lineas.Add(new ETDetalleFactura
            {
                CategoriaServicio = "Hospedaje",
                Descripcion = $"{ObtenerHabitacionConTipo(r.HabitacionId)} ({r.FechaInicio:dd/MM} al {r.FechaFin:dd/MM})",
                Cantidad = noches,
                PrecioUnitario = tarifaEfectiva,
                Subtotal = Math.Round(noches * tarifaEfectiva, 2)
            });

            if (r.RecargoFinDeSemana > 0)
            {
                lineas.Add(new ETDetalleFactura
                {
                    CategoriaServicio = "Hospedaje",
                    Descripcion = "Recargo por fin de semana",
                    Cantidad = 1,
                    PrecioUnitario = r.RecargoFinDeSemana,
                    Subtotal = r.RecargoFinDeSemana
                });
            }

            if (r.RecargoPersonasExtra > 0)
            {
                lineas.Add(new ETDetalleFactura
                {
                    CategoriaServicio = "Hospedaje",
                    Descripcion = "Recargo por huéspedes adicionales",
                    Cantidad = 1,
                    PrecioUnitario = r.RecargoPersonasExtra,
                    Subtotal = r.RecargoPersonasExtra
                });
            }

            if (r.DescuentoCliente > 0)
            {
                lineas.Add(new ETDetalleFactura
                {
                    CategoriaServicio = "Descuento",
                    Descripcion = "Descuento cliente frecuente aplicado",
                    Cantidad = 1,
                    PrecioUnitario = -r.DescuentoCliente,
                    Subtotal = -r.DescuentoCliente
                });
            }

            // 2. Pedidos de restaurante cargados al folio (desglosados por platillo si existen detalles)
            var pedidosFolio = _pedidosReserva.Where(p => p.CargadoAfolio).ToList();
            if (pedidosFolio.Count > 0)
            {
                foreach (var ped in pedidosFolio)
                {
                    if (ped.DetallePedidos != null && ped.DetallePedidos.Count > 0)
                    {
                        foreach (var det in ped.DetallePedidos)
                        {
                            var nomPlatillo = _platillosPorId.TryGetValue(det.PlatilloId, out var pl)
                                ? pl.Nombre
                                : $"Platillo #{det.PlatilloId}";
                            lineas.Add(new ETDetalleFactura
                            {
                                CategoriaServicio = "Restaurante",
                                Descripcion = $"{nomPlatillo} ({ped.CodigoPedido})",
                                Cantidad = det.Cantidad,
                                PrecioUnitario = det.PrecioUnitario,
                                Subtotal = det.Subtotal
                            });
                        }
                    }
                    else
                    {
                        lineas.Add(new ETDetalleFactura
                        {
                            CategoriaServicio = "Restaurante",
                            Descripcion = $"Consumo restaurante {ped.CodigoPedido} ({ped.ModalidadPedido})",
                            Cantidad = 1,
                            PrecioUnitario = ped.Subtotal,
                            Subtotal = ped.Subtotal
                        });
                    }

                    if (ped.RecargoRoomService > 0)
                    {
                        lineas.Add(new ETDetalleFactura
                        {
                            CategoriaServicio = "Room Service",
                            Descripcion = $"Servicio a la habitación ({ped.CodigoPedido})",
                            Cantidad = 1,
                            PrecioUnitario = ped.RecargoRoomService,
                            Subtotal = ped.RecargoRoomService
                        });
                    }
                }
            }
            else if (r.TotalConsumosRestaurante > 0)
            {
                lineas.Add(new ETDetalleFactura
                {
                    CategoriaServicio = "Restaurante",
                    Descripcion = "Consumos de restaurante cargados al folio",
                    Cantidad = 1,
                    PrecioUnitario = r.TotalConsumosRestaurante,
                    Subtotal = r.TotalConsumosRestaurante
                });
            }

            // 3. Minibar / otros consumos
            if (r.TotalConsumosMinibarOtros > 0)
            {
                lineas.Add(new ETDetalleFactura
                {
                    CategoriaServicio = "Consumos Extra",
                    Descripcion = "Minibar y otros servicios adicionales",
                    Cantidad = 1,
                    PrecioUnitario = r.TotalConsumosMinibarOtros,
                    Subtotal = r.TotalConsumosMinibarOtros
                });
            }

            // 4. Ajustes autorizados en Check-Out
            if (r.AjustesAutorizados != 0)
            {
                var descAjuste = string.IsNullOrWhiteSpace(r.ObservacionesCheckOut)
                    ? "Ajustes autorizados en Check-Out"
                    : $"Ajuste Check-Out: {r.ObservacionesCheckOut}";
                if (descAjuste.Length > 200) descAjuste = descAjuste[..200];

                lineas.Add(new ETDetalleFactura
                {
                    CategoriaServicio = "Ajustes",
                    Descripcion = descAjuste,
                    Cantidad = 1,
                    PrecioUnitario = r.AjustesAutorizados,
                    Subtotal = r.AjustesAutorizados
                });
            }

            return lineas;
        }

        /// <summary>
        /// Valida monto y referencia de pago, registra el abono en la API y recarga el saldo de la reservación.
        /// </summary>
        private async Task RegistrarPagoAsync()
        {
            if (_ocupado) return;
            if (_seleccionada == null)
            {
                MessageBox.Show("Selecciona una reservación primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.Equals(_seleccionada.Estado, "Cancelada", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("No se pueden registrar pagos en una reservación cancelada.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_seleccionada.SaldoPendiente <= 0m)
            {
                MessageBox.Show("Esta reservación ya se encuentra completamente pagada.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal monto = Math.Round(numMonto.Value, 2);
            if (monto <= 0m || monto > _seleccionada.SaldoPendiente)
            {
                MessageBox.Show($"El monto ({monto:C2}) debe ser mayor a ₡0 y no puede exceder el saldo pendiente ({_seleccionada.SaldoPendiente:C2}).", "Validación de Pago", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var metodo = cboMetodoPago.SelectedItem?.ToString() ?? "Efectivo";
            var referencia = txtReferencia.Text.Trim();
            if (!metodo.Equals("Efectivo", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(referencia))
            {
                MessageBox.Show($"Para pagos con '{metodo}' debes indicar el número de comprobante o referencia.", "Validación de Pago", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtReferencia.Focus();
                return;
            }

            if (MessageBox.Show(
                $"¿Confirmar pago por {monto:C2} ({metodo}) para la reservación {_seleccionada.Codigo}?",
                "Confirmar Pago",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var pago = new ETPago
            {
                ReservacionId = _seleccionada.Id,
                UsuarioRegistroId = _sesion.Usuario?.Id > 0 ? _sesion.Usuario.Id : null,
                Monto = monto,
                MetodoPago = metodo,
                ReferenciaTransaccion = referencia,
                EstadoPago = "Confirmado",
                TipoComprobante = "Recibo"
            };

            try
            {
                MostrarCarga("Procesando pago...");
                var resp = await _pagoCtrl.RegistrarPagoAsync(pago);
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Validación de Pago", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show($"Pago registrado ({resp.Data?.NumeroComprobante}). Saldo actualizado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtReferencia.Clear();
                _ocupado = false;
                await CargarTodoAsync(enfocarPestanaSugerida: true);
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al registrar pago: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        /// <summary>
        /// Verifica que la habitación esté lista y registra el ingreso del huésped con su llave magnética.
        /// </summary>
        private async Task EjecutarCheckInAsync()
        {
            if (_ocupado) return;
            if (_seleccionada == null)
            {
                MessageBox.Show("Selecciona una reservación confirmada.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_habitacionesPorId.TryGetValue(_seleccionada.HabitacionId, out var hab) &&
                !string.Equals(hab.EstadoOperativo, "Disponible", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(hab.EstadoOperativo, "Reservada", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"No se puede realizar Check-In porque la habitación #{hab.Numero} se encuentra '{hab.EstadoOperativo}'.", "Habitación no lista", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(
                $"¿Confirmar el Check-In de la reservación {_seleccionada.Codigo}?",
                "Confirmar Check-In",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                MostrarCarga("Registrando Check-In...");
                var resp = await _resCtrl.RegistrarCheckInAsync(_seleccionada.Id, txtLlave.Text.Trim());
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "No se pudo hacer Check-In", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show($"Check-In realizado. Llave: {resp.Data?.CodigoLlaveMagnetica}.\nLa habitación pasó a estado 'Ocupada'.", "Check-In Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtLlave.Clear();
                _ocupado = false;
                await CargarTodoAsync(enfocarPestanaSugerida: true);
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al registrar Check-In: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        /// <summary>
        /// Valida ajustes e inspección, advierte si existe saldo pendiente y finaliza la estadía pasando a limpieza.
        /// </summary>
        private async Task EjecutarCheckOutAsync()
        {
            if (_ocupado) return;
            if (_seleccionada == null)
            {
                MessageBox.Show("Selecciona una reservación en curso.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal totalProyectado = _seleccionada.CostoTotal + numAjustes.Value;
            if (totalProyectado < 0m)
            {
                MessageBox.Show("El ajuste negativo excede el costo total de la reservación y produciría un monto negativo.", "Validación de Check-Out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if ((numAjustes.Value != 0m || !chkInspeccion.Checked) && string.IsNullOrWhiteSpace(txtObsOut.Text))
            {
                MessageBox.Show("Debes registrar una observación cuando hay ajustes autorizados o la inspección no fue conforme.", "Validación de Check-Out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtObsOut.Focus();
                return;
            }

            decimal saldoFinalProyectado = Math.Max(0m, totalProyectado - _seleccionada.TotalPagado);
            if (saldoFinalProyectado > 0)
            {
                var confirmar = MessageBox.Show(
                    $"Esta reservación aún tiene un saldo pendiente proyectado de {saldoFinalProyectado:C2}.\n\n¿Deseas continuar con el Check-Out de todas formas?",
                    "Saldo Pendiente",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (confirmar != DialogResult.Yes) return;
            }

            try
            {
                MostrarCarga("Procesando Check-Out...");
                var resp = await _resCtrl.RegistrarCheckOutAsync(
                    _seleccionada.Id,
                    chkInspeccion.Checked,
                    numAjustes.Value,
                    txtObsOut.Text.Trim());
                if (IsDisposed) return;

                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "No se pudo hacer Check-Out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(
                    "Check-Out completado. La habitación pasó a estado 'En Limpieza'.\n\nAhora puedes emitir la factura detallada en la pestaña '4. Facturación'.",
                    "Check-Out Exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                numAjustes.Value = 0;
                chkInspeccion.Checked = true;
                txtObsOut.Clear();

                // Si el filtro está en "Activas", cambiamos a "Todas" sin disparar FiltrarTabla doble
                if ((cboEstadoFiltro.SelectedItem?.ToString() ?? string.Empty).StartsWith("Activas", StringComparison.OrdinalIgnoreCase))
                {
                    cboEstadoFiltro.SelectedIndexChanged -= cboEstadoFiltro_SelectedIndexChanged;
                    cboEstadoFiltro.SelectedIndex = 1;
                    cboEstadoFiltro.SelectedIndexChanged += cboEstadoFiltro_SelectedIndexChanged;
                }

                _ocupado = false;
                await CargarTodoAsync(enfocarPestanaSugerida: true);
                if (!IsDisposed) tabOperaciones.SelectedTab = tabFactura;
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al registrar Check-Out: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        /// <summary>
        /// Emite la factura definitiva de una reservación completada evitando duplicados por reservación.
        /// </summary>
        private async Task EmitirFacturaAsync()
        {
            if (_ocupado || _seleccionada == null) return;

            if (!string.Equals(_seleccionada.Estado, "Completada", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Solo se puede emitir la factura definitiva una vez realizado el Check-Out de la reservación.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_facturasPorReserva.ContainsKey(_seleccionada.Id))
            {
                MessageBox.Show("Esta reservación ya cuenta con una factura emitida.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                $"¿Emitir la factura definitiva para {_seleccionada.Codigo} por {_seleccionada.CostoTotal:C2}?",
                "Confirmar Facturación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var estadoFac = _seleccionada.SaldoPendiente > 0 ? "Emitida" : "Pagada";
            var factura = new ETFactura
            {
                ReservacionId = _seleccionada.Id,
                ClienteId = _seleccionada.ClienteId,
                UsuarioEmisorId = _sesion.Usuario?.Id > 0 ? _sesion.Usuario.Id : null,
                FechaEmision = DateTime.Now,
                SubtotalHospedaje = _seleccionada.SubtotalHospedaje,
                SubtotalRestaurante = _seleccionada.TotalConsumosRestaurante,
                SubtotalConsumosAdicionales = _seleccionada.TotalConsumosMinibarOtros + _seleccionada.AjustesAutorizados,
                DescuentoTotal = _seleccionada.DescuentoCliente,
                PorcentajeIva = _seleccionada.PorcentajeIva > 0 ? _seleccionada.PorcentajeIva : 13m,
                MontoIva = _seleccionada.MontoIva,
                TotalFactura = _seleccionada.CostoTotal,
                EstadoFactura = estadoFac,
                DetalleFacturas = ConstruirLineasDetalle(_seleccionada)
            };

            try
            {
                MostrarCarga("Emitiendo factura detallada...");
                var resp = await _pagoCtrl.EmitirFacturaAsync(factura);
                if (IsDisposed) return;
                if (!resp.Success || resp.Data == null)
                {
                    MessageBox.Show(
                        string.IsNullOrWhiteSpace(resp.Error) ? "No se pudo emitir la factura." : resp.Error,
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(
                    $"Factura {resp.Data.NumeroFactura} emitida con éxito.\nTotal facturado: {resp.Data.TotalFactura:C2}\nEstado: {resp.Data.EstadoFactura}",
                    "Factura Emitida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                _ocupado = false;
                await CargarTodoAsync(enfocarPestanaSugerida: false);
                if (!IsDisposed) tabOperaciones.SelectedTab = tabFactura;
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al emitir factura: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        // Genera una vista imprimible/copiable en texto plano con el detalle de la factura y pagos aplicados
        private void MostrarComprobanteDetallado()
        {
            if (_seleccionada == null) return;

            var r = _seleccionada;
            _facturasPorReserva.TryGetValue(r.Id, out var fac);
            _clientesPorId.TryGetValue(r.ClienteId, out var cli);

            var sb = new StringBuilder();
            sb.AppendLine("============================================================");
            sb.AppendLine("                   HOTEL SUITE - FACTURA                    ");
            sb.AppendLine("============================================================");
            sb.AppendLine($"Documento : {(fac != null ? fac.NumeroFactura : "VISTA PREVIA (NO EMITIDA)")}");
            sb.AppendLine($"Fecha     : {(fac != null ? fac.FechaEmision : DateTime.Now):dd/MM/yyyy HH:mm}");
            sb.AppendLine($"Estado    : {(fac != null ? fac.EstadoFactura : r.Estado)}");
            sb.AppendLine("------------------------------------------------------------");
            sb.AppendLine($"Cliente   : {(cli != null ? $"{cli.Nombres} {cli.Apellidos}" : ObtenerNombreCliente(r.ClienteId))}");
            if (cli != null)
            {
                sb.AppendLine($"Documento : {cli.TipoDocumento} {cli.NumeroDocumento}");
                sb.AppendLine($"Correo    : {cli.Email}   |   Tel: {cli.Telefono}");
            }
            sb.AppendLine($"Reserva   : {r.Codigo}   |   {ObtenerHabitacionConTipo(r.HabitacionId)}");
            sb.AppendLine($"Estancia  : {r.FechaInicio:dd/MM/yyyy} al {r.FechaFin:dd/MM/yyyy} ({r.NochesHospedaje} noche/s)");
            if (r.FechaHoraCheckInReal.HasValue)
                sb.AppendLine($"Check-In  : {r.FechaHoraCheckInReal.Value:dd/MM/yyyy HH:mm}   (Llave: {r.CodigoLlaveMagnetica ?? "—"})");
            if (r.FechaHoraCheckOutReal.HasValue)
                sb.AppendLine($"Check-Out : {r.FechaHoraCheckOutReal.Value:dd/MM/yyyy HH:mm}");
            sb.AppendLine("------------------------------------------------------------");
            sb.AppendLine("DETALLE DE SERVICIOS Y CONSUMOS:");
            foreach (var d in _lineasVistaPrevia)
            {
                sb.AppendLine($"  [{d.CategoriaServicio}] {d.Descripcion}");
                sb.AppendLine($"      {d.Cantidad} x {d.PrecioUnitario:C2}  =  {d.Subtotal:C2}");
            }
            sb.AppendLine("------------------------------------------------------------");
            sb.AppendLine($"Subtotal Hospedaje     : {(fac?.SubtotalHospedaje ?? r.SubtotalHospedaje),12:C2}");
            sb.AppendLine($"Subtotal Restaurante   : {(fac?.SubtotalRestaurante ?? r.TotalConsumosRestaurante),12:C2}");
            sb.AppendLine($"Otros / Ajustes        : {(fac?.SubtotalConsumosAdicionales ?? (r.TotalConsumosMinibarOtros + r.AjustesAutorizados)),12:C2}");
            sb.AppendLine($"Descuento              : -{((fac?.DescuentoTotal ?? r.DescuentoCliente)),11:C2}");
            sb.AppendLine($"IVA ({(fac?.PorcentajeIva ?? r.PorcentajeIva):0.##}%)             : {(fac?.MontoIva ?? r.MontoIva),12:C2}");
            sb.AppendLine("============================================================");
            sb.AppendLine($"TOTAL FACTURA          : {(fac?.TotalFactura ?? r.CostoTotal),12:C2}");
            sb.AppendLine($"Total Pagado           : {r.TotalPagado,12:C2}");
            sb.AppendLine($"Saldo Pendiente        : {r.SaldoPendiente,12:C2}");
            if (_pagosReserva.Count > 0)
            {
                sb.AppendLine("------------------------------------------------------------");
                sb.AppendLine("PAGOS REGISTRADOS:");
                foreach (var p in _pagosReserva)
                    sb.AppendLine($"  {p.FechaPago:dd/MM HH:mm} | {p.NumeroComprobante} | {p.MetodoPago} | {p.Monto:C2}");
            }
            sb.AppendLine("============================================================");

            using var dlg = new Form
            {
                Text = fac != null ? $"Comprobante {fac.NumeroFactura}" : $"Vista Previa — {r.Codigo}",
                Size = new Size(580, 560),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.White,
                MinimizeBox = false
            };

            var txt = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9.5F),
                Text = sb.ToString(),
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.None
            };

            var pnlBot = new Panel { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(10) };
            var btnCopiar = new Button
            {
                Text = "Copiar al Portapapeles",
                Size = new Size(180, 32),
                Location = new Point(12, 10),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCopiar.FlatAppearance.BorderSize = 0;
            btnCopiar.Click += (_, _) =>
            {
                try
                {
                    Clipboard.SetText(txt.Text);
                    MessageBox.Show("Comprobante copiado al portapapeles.", "Copiado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"No se pudo copiar al portapapeles: {ex.Message}", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            var btnCerrar = new Button
            {
                Text = "Cerrar",
                DialogResult = DialogResult.OK,
                Size = new Size(100, 32),
                Location = new Point(450, 10),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCerrar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);

            pnlBot.Controls.AddRange(new Control[] { btnCopiar, btnCerrar });
            dlg.Controls.Add(txt);
            dlg.Controls.Add(pnlBot);
            dlg.AcceptButton = btnCerrar;
            dlg.ShowDialog(this);
        }
    }
}
