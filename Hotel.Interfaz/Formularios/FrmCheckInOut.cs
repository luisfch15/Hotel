using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    public partial class FrmCheckInOut : Form
    {
        private readonly ReservacionControlador _resCtrl;
        private readonly PagoFacturaControlador _pagoCtrl;
        private readonly SesionActual _sesion;

        private List<ETReservacione> _reservas = new();
        private ETReservacione? _seleccionada;

        public FrmCheckInOut(
            ReservacionControlador resCtrl,
            PagoFacturaControlador pagoCtrl,
            SesionActual sesion)
        {
            InitializeComponent();
            _resCtrl = resCtrl;
            _pagoCtrl = pagoCtrl;
            _sesion = sesion;
            cboMetodoPago.SelectedIndex = 0;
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

        private async void FrmCheckInOut_Load(object? sender, EventArgs e) => await CargarReservasAsync();
        private async void btnRefrescar_Click(object? sender, EventArgs e) => await CargarReservasAsync();
        private void txtBuscar_TextChanged(object? sender, EventArgs e) => FiltrarTabla();
        private void dgvReservas_CellClick(object? sender, DataGridViewCellEventArgs e) => SeleccionarFila(e.RowIndex);
        private async void btnRegistrarPago_Click(object? sender, EventArgs e) => await RegistrarPagoAsync();
        private async void btnCheckIn_Click(object? sender, EventArgs e) => await EjecutarCheckInAsync();
        private async void btnCheckOut_Click(object? sender, EventArgs e) => await EjecutarCheckOutAsync();

        private async Task CargarReservasAsync()
        {
            try
            {
                MostrarCarga("Cargando reservaciones y saldos...");
                var resp = await _resCtrl.ListarAsync();
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                _reservas = resp.Data?.OrderByDescending(r => r.FechaRegistro).ToList() ?? new();
                FiltrarTabla();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private List<ETReservacione> ObtenerFiltradas()
        {
            var f = txtBuscar.Text.Trim();
            if (string.IsNullOrEmpty(f)) return _reservas;
            return _reservas.Where(r =>
                r.Codigo.Contains(f, StringComparison.OrdinalIgnoreCase) ||
                r.Estado.Contains(f, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        private void FiltrarTabla()
        {
            var lista = ObtenerFiltradas();
            dgvReservas.DataSource = lista.Select(r => new
            {
                r.Id,
                r.Codigo,
                r.Estado,
                Entrada = r.FechaInicio.ToString("dd/MM/yyyy"),
                Salida = r.FechaFin.ToString("dd/MM/yyyy"),
                Total = r.CostoTotal.ToString("C2"),
                Pagado = r.TotalPagado.ToString("C2"),
                Saldo = r.SaldoPendiente.ToString("C2")
            }).ToList();
        }

        private void SeleccionarFila(int rowIndex)
        {
            var lista = ObtenerFiltradas();
            if (rowIndex < 0 || rowIndex >= lista.Count) return;

            _seleccionada = lista[rowIndex];
            lblSeleccion.Text = $"{_seleccionada.Codigo} · {_seleccionada.Estado} · Saldo: {_seleccionada.SaldoPendiente:C2}";
            if (_seleccionada.SaldoPendiente >= 1)
                numMonto.Value = Math.Clamp(_seleccionada.SaldoPendiente, 1, 1000000);
        }

        private async Task RegistrarPagoAsync()
        {
            if (_seleccionada == null)
            {
                MessageBox.Show("Selecciona una reservación primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var pago = new ETPago
            {
                ReservacionId = _seleccionada.Id,
                UsuarioRegistroId = _sesion.Usuario?.Id > 0 ? _sesion.Usuario.Id : null,
                Monto = numMonto.Value,
                MetodoPago = cboMetodoPago.SelectedItem?.ToString() ?? "Efectivo",
                ReferenciaTransaccion = txtReferencia.Text.Trim(),
                EstadoPago = "Confirmado",
                TipoComprobante = "Recibo"
            };

            try
            {
                MostrarCarga("Procesando pago transaccional...");
                var resp = await _pagoCtrl.RegistrarPagoAsync(pago);
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "Validación de Pago", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show($"Pago registrado ({resp.Data?.NumeroComprobante}). Saldo actualizado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtReferencia.Clear();
                await CargarReservasAsync();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task EjecutarCheckInAsync()
        {
            if (_seleccionada == null)
            {
                MessageBox.Show("Selecciona una reservación confirmada.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                MostrarCarga("Registrando Check-In...");
                var resp = await _resCtrl.RegistrarCheckInAsync(_seleccionada.Id, txtLlave.Text.Trim());
                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "No se pudo hacer Check-In", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show($"Check-In realizado. Llave: {resp.Data?.CodigoLlaveMagnetica}.\nLa habitación pasó a estado 'Ocupada'.", "Check-In Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtLlave.Clear();
                await CargarReservasAsync();
            }
            finally
            {
                OcultarCarga();
            }
        }

        private async Task EjecutarCheckOutAsync()
        {
            if (_seleccionada == null)
            {
                MessageBox.Show("Selecciona una reservación en curso.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                MostrarCarga("Procesando Check-Out...");
                var resp = await _resCtrl.RegistrarCheckOutAsync(
                    _seleccionada.Id,
                    chkInspeccion.Checked,
                    numAjustes.Value,
                    txtObsOut.Text.Trim());

                if (!resp.Success)
                {
                    MessageBox.Show(resp.Error, "No se pudo hacer Check-Out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Check-Out completado. La habitación pasó a estado 'En Limpieza'.", "Check-Out Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                numAjustes.Value = 0;
                txtObsOut.Clear();
                await CargarReservasAsync();
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
