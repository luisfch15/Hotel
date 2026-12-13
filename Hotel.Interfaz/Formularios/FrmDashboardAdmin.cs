using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    /// <summary>
    /// Panel resumen con indicadores de habitaciones, ingresos confirmados, accesos rápidos y reservas recientes.
    /// Utilizado por los roles Administrador y Recepción.
    /// </summary>
    public partial class FrmDashboardAdmin : Form
    {
        private readonly HabitacionControlador _habCtrl;
        private readonly ReservacionControlador _resCtrl;
        private readonly PagoFacturaControlador _pagoCtrl;
        private readonly SesionActual _sesion;
        private bool _ocupado;

        public Action<string>? NavegarA { get; set; }

        public FrmDashboardAdmin(
            HabitacionControlador habCtrl,
            ReservacionControlador resCtrl,
            PagoFacturaControlador pagoCtrl,
            SesionActual sesion)
        {
            InitializeComponent();
            _habCtrl = habCtrl;
            _resCtrl = resCtrl;
            _pagoCtrl = pagoCtrl;
            _sesion = sesion;

            // Oculta accesos directos a módulos que el rol actual no tiene permitidos
            btnNuevaReserva.Visible = _sesion.PuedeVerReservaciones;
            btnCheckInOut.Visible = _sesion.PuedeHacerCheckInOut;
            btnMapaHab.Visible = _sesion.PuedeVerHabitaciones;
            btnReportes.Visible = _sesion.PuedeVerReportes;
        }

        private void MostrarCarga(string mensaje = "Procesando...")
        {
            _ocupado = true;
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
            Cursor = Cursors.Default;
        }

        private async void FrmDashboardAdmin_Load(object? sender, EventArgs e)
        {
            await CargarDashboardAsync();
        }

        private async void btnRefrescar_Click(object? sender, EventArgs e)
        {
            await CargarDashboardAsync();
        }

        private void btnNuevaReserva_Click(object? sender, EventArgs e) => NavegarA?.Invoke("Reservaciones");
        private void btnCheckInOut_Click(object? sender, EventArgs e) => NavegarA?.Invoke("CheckInOut");
        private void btnMapaHab_Click(object? sender, EventArgs e) => NavegarA?.Invoke("Habitaciones");
        private void btnReportes_Click(object? sender, EventArgs e) => NavegarA?.Invoke("Reportes");

        /// <summary>
        /// Consulta en paralelo habitaciones, reservaciones y pagos confirmados para calcular los KPIs del panel.
        /// </summary>
        private async Task CargarDashboardAsync()
        {
            if (_ocupado) return;
            try
            {
                MostrarCarga("Cargando indicadores y reservaciones...");

                var tHab = _habCtrl.ListarAsync();
                var tRes = _resCtrl.ListarAsync();
                var tPag = _pagoCtrl.ListarPagosAsync();
                await Task.WhenAll(tHab, tRes, tPag);
                if (IsDisposed) return;

                if (!tHab.Result.Success || !tRes.Result.Success || !tPag.Result.Success)
                {
                    var err = !tHab.Result.Success ? tHab.Result.Error : (!tRes.Result.Success ? tRes.Result.Error : tPag.Result.Error);
                    MessageBox.Show(string.IsNullOrWhiteSpace(err) ? "No se pudieron consultar los indicadores desde la API." : err, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                var habitaciones = tHab.Result.Data?.Where(h => h.Activo).ToList() ?? new();
                var reservaciones = tRes.Result.Data?.ToList() ?? new();
                var pagos = tPag.Result.Data?.Where(p => p.EstadoPago == "Confirmado").ToList() ?? new();

                lblDisponibles.Text = habitaciones.Count(h => string.Equals(h.EstadoOperativo, "Disponible", StringComparison.OrdinalIgnoreCase)).ToString();
                lblOcupadas.Text = habitaciones.Count(h => string.Equals(h.EstadoOperativo, "Ocupada", StringComparison.OrdinalIgnoreCase)).ToString();
                lblLimpieza.Text = habitaciones.Count(h => (h.EstadoOperativo ?? string.Empty).Contains("Limpieza", StringComparison.OrdinalIgnoreCase)).ToString();
                lblIngresos.Text = pagos.Sum(p => p.Monto).ToString("C2");

                dgvRecientes.DataSource = reservaciones
                    .OrderByDescending(r => r.FechaRegistro)
                    .Take(15)
                    .Select(r => new
                    {
                        r.Id,
                        r.Codigo,
                        Entrada = r.FechaInicio.ToString("dd/MM/yyyy"),
                        Salida = r.FechaFin.ToString("dd/MM/yyyy"),
                        Huespedes = r.CantidadHuespedes,
                        r.Estado,
                        Total = r.CostoTotal.ToString("C2"),
                        Saldo = r.SaldoPendiente.ToString("C2")
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al cargar el panel principal: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
