using System.Diagnostics;
using Hotel.Dominio.DTO;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Componentes;
using Hotel.Interfaz.Controlador;

namespace Hotel.Interfaz.Formularios
{
    /// <summary>
    /// Módulo de reportes de ocupación, ingresos, platillos más solicitados, reservaciones y pedidos con exportación.
    /// Utilizado exclusivamente por el rol Administrador.
    /// </summary>
    public partial class FrmReportesOcupacion : Form
    {
        private readonly ReservacionControlador _resCtrl;
        private readonly PagoFacturaControlador _pagoCtrl;
        private readonly RestauranteControlador _restCtrl;
        private readonly ClienteControlador _cliCtrl;
        private readonly HabitacionControlador _habCtrl;

        private List<ETReservacione> _reservas = new();
        private List<ETPedidosRestaurante> _pedidos = new();
        private Dictionary<int, ETCliente> _clientesPorId = new();
        private Dictionary<int, ETHabitacione> _habitacionesPorId = new();
        private Dictionary<int, ETReservacione> _reservasPorId = new();
        private bool _ocupado;

        public FrmReportesOcupacion(
            ReservacionControlador resCtrl,
            PagoFacturaControlador pagoCtrl,
            RestauranteControlador restCtrl,
            ClienteControlador cliCtrl,
            HabitacionControlador habCtrl)
        {
            InitializeComponent();
            _resCtrl = resCtrl;
            _pagoCtrl = pagoCtrl;
            _restCtrl = restCtrl;
            _cliCtrl = cliCtrl;
            _habCtrl = habCtrl;

            dtpDesdeRes.Value = DateTime.Today.AddMonths(-1);
            dtpHastaRes.Value = DateTime.Today.AddMonths(3);
            cboEstadoRes.SelectedIndex = 0;

            dtpDesdePed.Value = DateTime.Today.AddMonths(-1);
            dtpHastaPed.Value = DateTime.Today.AddDays(1);
            cboEstadoPed.SelectedIndex = 0;
        }

        private void MostrarCarga(string mensaje = "Procesando...")
        {
            _ocupado = true;
            btnGenerar.Enabled = false;
            btnExportar.Enabled = false;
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
            btnGenerar.Enabled = true;
            btnExportar.Enabled = true;
            Cursor = Cursors.Default;
        }

        private async void FrmReportesOcupacion_Load(object? sender, EventArgs e) => await GenerarReportesAsync();
        private async void btnGenerar_Click(object? sender, EventArgs e) => await GenerarReportesAsync();
        private void btnExportar_Click(object? sender, EventArgs e) => ExportarTablaActualCsv();
        private void FiltroReservas_Changed(object? sender, EventArgs e) => RefrescarReporteReservas();
        private void FiltroPedidos_Changed(object? sender, EventArgs e) => RefrescarReportePedidos();

        /// <summary>
        /// Consulta en paralelo los endpoints de analítica y listados operativos para poblar todas las pestañas.
        /// </summary>
        private async Task GenerarReportesAsync()
        {
            if (_ocupado) return;
            try
            {
                MostrarCarga("Generando reportes...");

                int? anio = numAnio.Value > 0 ? (int)numAnio.Value : null;
                int top = (int)numTop.Value;
                DateTime? ingDesde = anio.HasValue ? new DateTime(anio.Value, 1, 1) : null;
                DateTime? ingHasta = anio.HasValue ? new DateTime(anio.Value, 12, 31, 23, 59, 59) : null;

                var tOcu = _resCtrl.ResumenOcupacionAsync(anio);
                var tIng = _pagoCtrl.IngresosPorPeriodoAsync(ingDesde, ingHasta);
                var tPla = _restCtrl.MasSolicitadosAsync(top);
                var tRes = _resCtrl.ListarAsync();
                var tPed = _restCtrl.ListarPedidosAsync();
                var tCli = _cliCtrl.ListarAsync();
                var tHab = _habCtrl.ListarAsync();
                await Task.WhenAll(tOcu, tIng, tPla, tRes, tPed, tCli, tHab);
                if (IsDisposed) return;

                if (!tOcu.Result.Success || !tIng.Result.Success || !tPla.Result.Success || !tRes.Result.Success || !tPed.Result.Success)
                {
                    MessageBox.Show("Algunas consultas de reportes no pudieron completarse. Verifica la conexión con la API.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                dgvOcupacion.DataSource = (tOcu.Result.Data ?? Enumerable.Empty<ResumenOcupacionMesDTO>())
                    .Select(x => new
                    {
                        Año = x.Anio,
                        x.Mes,
                        Reservaciones = x.TotalReservaciones,
                        Noches = x.TotalNoches,
                        IngresoEstimado = x.IngresoEstimado.ToString("C2")
                    }).ToList();

                dgvIngresos.DataSource = (tIng.Result.Data ?? Enumerable.Empty<IngresoPeriodoDTO>())
                    .Select(x => new
                    {
                        Año = x.Anio,
                        x.Mes,
                        x.MetodoPago,
                        Pagos = x.CantidadPagos,
                        Total = x.TotalIngresos.ToString("C2")
                    }).ToList();

                dgvPlatillos.DataSource = (tPla.Result.Data ?? Enumerable.Empty<PlatilloMasSolicitadoDTO>())
                    .Select(x => new
                    {
                        x.PlatilloId,
                        Platillo = x.NombrePlatillo,
                        UnidadesSolicitadas = x.CantidadTotalSolicitada,
                        MontoGenerado = x.MontoTotalGenerado.ToString("C2")
                    }).ToList();

                _reservas = (tRes.Result.Data ?? Enumerable.Empty<ETReservacione>()).OrderByDescending(r => r.FechaInicio).ToList();
                _pedidos = (tPed.Result.Data ?? Enumerable.Empty<ETPedidosRestaurante>()).OrderByDescending(p => p.FechaPedido).ToList();
                _clientesPorId = (tCli.Result.Data ?? Enumerable.Empty<ETCliente>()).ToDictionary(c => c.Id);
                _habitacionesPorId = (tHab.Result.Data ?? Enumerable.Empty<ETHabitacione>()).ToDictionary(h => h.Id);
                _reservasPorId = _reservas.ToDictionary(r => r.Id);

                RefrescarReporteReservas();
                RefrescarReportePedidos();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"Error al generar reportes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }

        // Aplica los filtros locales de rango de fechas y estado sobre el reporte de reservaciones
        private void RefrescarReporteReservas()
        {
            if (dtpDesdeRes.Value.Date > dtpHastaRes.Value.Date)
            {
                dtpHastaRes.ValueChanged -= FiltroReservas_Changed;
                dtpHastaRes.Value = dtpDesdeRes.Value.Date;
                dtpHastaRes.ValueChanged += FiltroReservas_Changed;
            }

            var desde = dtpDesdeRes.Value.Date;
            var hasta = dtpHastaRes.Value.Date;
            var estado = cboEstadoRes.SelectedItem?.ToString() ?? "Todos";

            var lista = _reservas.Where(r =>
                r.FechaInicio.Date >= desde &&
                r.FechaInicio.Date <= hasta &&
                (estado == "Todos" || string.Equals(r.Estado, estado, StringComparison.OrdinalIgnoreCase)));

            dgvReporteReservas.DataSource = lista.Select(r => new
            {
                r.Codigo,
                Huésped = _clientesPorId.TryGetValue(r.ClienteId, out var c) ? $"{c.Nombres} {c.Apellidos}".Trim() : $"Cliente #{r.ClienteId}",
                Habitación = _habitacionesPorId.TryGetValue(r.HabitacionId, out var h) ? $"#{h.Numero}" : $"#{r.HabitacionId}",
                Entrada = r.FechaInicio.ToString("dd/MM/yyyy"),
                Salida = r.FechaFin.ToString("dd/MM/yyyy"),
                r.Estado,
                Total = r.CostoTotal.ToString("C2"),
                Pagado = r.TotalPagado.ToString("C2"),
                Saldo = r.SaldoPendiente.ToString("C2")
            }).ToList();
        }

        // Aplica los filtros locales de rango de fechas y estado sobre el reporte de pedidos de restaurante
        private void RefrescarReportePedidos()
        {
            if (dtpDesdePed.Value.Date > dtpHastaPed.Value.Date)
            {
                dtpHastaPed.ValueChanged -= FiltroPedidos_Changed;
                dtpHastaPed.Value = dtpDesdePed.Value.Date;
                dtpHastaPed.ValueChanged += FiltroPedidos_Changed;
            }

            var desde = dtpDesdePed.Value.Date;
            var hasta = dtpHastaPed.Value.Date.AddDays(1).AddSeconds(-1);
            var estado = cboEstadoPed.SelectedItem?.ToString() ?? "Todos";

            var lista = _pedidos.Where(p =>
                p.FechaPedido >= desde &&
                p.FechaPedido <= hasta &&
                (estado == "Todos" || string.Equals(p.EstadoPedido, estado, StringComparison.OrdinalIgnoreCase)));

            dgvReportePedidos.DataSource = lista.Select(p => new
            {
                Código = p.CodigoPedido,
                Fecha = p.FechaPedido.ToString("dd/MM/yyyy HH:mm"),
                Reservación = _reservasPorId.TryGetValue(p.ReservacionId, out var r) ? r.Codigo : $"#{p.ReservacionId}",
                Modalidad = p.ModalidadPedido,
                Estado = p.EstadoPedido,
                Platillos = (p.DetallePedidos ?? Enumerable.Empty<ETDetallePedido>()).Sum(d => d.Cantidad),
                Total = p.Total.ToString("C2"),
                Folio = p.CargadoAfolio ? "Sí" : "No"
            }).ToList();
        }

        /// <summary>
        /// Exporta la tabla de la pestaña activa a Excel (.xlsx con totales y formato) o CSV compatible.
        /// </summary>
        private void ExportarTablaActualCsv()
        {
            string filtroAnio = numAnio.Value > 0 ? numAnio.Value.ToString() : "Todos";

            var (dgv, prefijo, titulo, subtitulo, hoja, sumables, centradas) = tabControl.SelectedIndex switch
            {
                0 => (
                    dgvOcupacion,
                    "Ocupacion",
                    "HOTEL SUITE — REPORTE DE OCUPACIÓN POR MES",
                    $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}   |   Año: {filtroAnio}   |   Registros: {dgvOcupacion.Rows.Count}",
                    "Ocupación por Mes",
                    new[] { "Reservaciones", "Noches", "IngresoEstimado" },
                    new[] { "Año", "Mes" }
                ),
                1 => (
                    dgvIngresos,
                    "Ingresos",
                    "HOTEL SUITE — REPORTE DE INGRESOS POR PERÍODO",
                    $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}   |   Año: {filtroAnio}   |   Registros: {dgvIngresos.Rows.Count}",
                    "Ingresos por Período",
                    new[] { "Pagos", "Total" },
                    new[] { "Año", "Mes" }
                ),
                2 => (
                    dgvPlatillos,
                    "Platillos_Top",
                    "HOTEL SUITE — PLATILLOS MÁS SOLICITADOS",
                    $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}   |   Top configurado: {(int)numTop.Value}   |   Registros: {dgvPlatillos.Rows.Count}",
                    "Platillos Populares",
                    new[] { "UnidadesSolicitadas", "MontoGenerado" },
                    new[] { "PlatilloId" }
                ),
                3 => (
                    dgvReporteReservas,
                    "Reservaciones",
                    "HOTEL SUITE — REPORTE DE RESERVACIONES",
                    $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}   |   Del {dtpDesdeRes.Value:dd/MM/yyyy} al {dtpHastaRes.Value:dd/MM/yyyy}   |   Estado: {cboEstadoRes.SelectedItem}   |   Registros: {dgvReporteReservas.Rows.Count}",
                    "Reservaciones",
                    new[] { "Total", "Pagado", "Saldo" },
                    new[] { "Codigo", "Habitación", "Entrada", "Salida", "Estado" }
                ),
                _ => (
                    dgvReportePedidos,
                    "Pedidos_Restaurante",
                    "HOTEL SUITE — REPORTE DE PEDIDOS DE RESTAURANTE",
                    $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}   |   Del {dtpDesdePed.Value:dd/MM/yyyy} al {dtpHastaPed.Value:dd/MM/yyyy}   |   Estado: {cboEstadoPed.SelectedItem}   |   Registros: {dgvReportePedidos.Rows.Count}",
                    "Pedidos Restaurante",
                    new[] { "Platillos", "Total" },
                    new[] { "Código", "Fecha", "Reservación", "Modalidad", "Estado", "Folio" }
                )
            };

            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("No hay filas para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Libro de Excel (*.xlsx)|*.xlsx|Archivo CSV (*.csv)|*.csv",
                DefaultExt = "xlsx",
                FileName = $"Reporte_{prefijo}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                if (sfd.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                {
                    ExportadorExcel.ExportarCsvCompatible(sfd.FileName, dgv);
                }
                else
                {
                    ExportadorExcel.ExportarXlsx(
                        sfd.FileName,
                        titulo,
                        subtitulo,
                        hoja,
                        dgv,
                        sumables,
                        centradas);
                }

                var abrir = MessageBox.Show(
                    $"Reporte exportado correctamente:\n{Path.GetFileName(sfd.FileName)}\n\n¿Deseas abrir el archivo ahora?",
                    "Exportación Exitosa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (abrir == DialogResult.Yes)
                {
                    Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo guardar el reporte (verifica que el archivo no esté abierto en Excel):\n{ex.Message}", "Error al exportar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
