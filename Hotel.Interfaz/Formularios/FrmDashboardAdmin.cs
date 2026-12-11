using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    public partial class FrmDashboardAdmin : Form
    {
        private readonly HabitacionControlador _habCtrl;
        private readonly ReservacionControlador _resCtrl;
        private readonly PagoFacturaControlador _pagoCtrl;
        private readonly SesionActual _sesion;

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

            btnNuevaReserva.Visible = _sesion.PuedeVerReservaciones;
            btnCheckInOut.Visible = _sesion.PuedeHacerCheckInOut;
            btnMapaHab.Visible = _sesion.PuedeVerHabitaciones;
            btnReportes.Visible = _sesion.PuedeVerReportes;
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

        private async Task CargarDashboardAsync()
        {
            try
            {
                MostrarCarga("Cargando indicadores y reservaciones...");

                var tHab = _habCtrl.ListarAsync();
                var tRes = _resCtrl.ListarAsync();
                var tPag = _pagoCtrl.ListarPagosAsync();
                await Task.WhenAll(tHab, tRes, tPag);

                var habitaciones = tHab.Result.Data?.Where(h => h.Activo).ToList() ?? new();
                var reservaciones = tRes.Result.Data?.ToList() ?? new();
                var pagos = tPag.Result.Data?.Where(p => p.EstadoPago == "Confirmado").ToList() ?? new();

                lblDisponibles.Text = habitaciones.Count(h => h.EstadoOperativo == "Disponible").ToString();
                lblOcupadas.Text = habitaciones.Count(h => h.EstadoOperativo == "Ocupada").ToString();
                lblLimpieza.Text = habitaciones.Count(h => h.EstadoOperativo.Contains("Limpieza", StringComparison.OrdinalIgnoreCase)).ToString();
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
            finally
            {
                OcultarCarga();
            }
        }
    }
}
