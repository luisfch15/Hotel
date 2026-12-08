using System.Text;
using Hotel.Dominio.DTO;
using Hotel.Interfaz.Controlador;

namespace Hotel.Interfaz.Formularios
{
    public partial class FrmReportesOcupacion : Form
    {
        private readonly ReservacionControlador _resCtrl;
        private readonly PagoFacturaControlador _pagoCtrl;
        private readonly RestauranteControlador _restCtrl;

        public FrmReportesOcupacion(
            ReservacionControlador resCtrl,
            PagoFacturaControlador pagoCtrl,
            RestauranteControlador restCtrl)
        {
            InitializeComponent();
            _resCtrl = resCtrl;
            _pagoCtrl = pagoCtrl;
            _restCtrl = restCtrl;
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

        private async void FrmReportesOcupacion_Load(object? sender, EventArgs e) => await GenerarReportesAsync();
        private async void btnGenerar_Click(object? sender, EventArgs e) => await GenerarReportesAsync();
        private void btnExportar_Click(object? sender, EventArgs e) => ExportarTablaActualCsv();

        private async Task GenerarReportesAsync()
        {
            try
            {
                MostrarCarga("Ejecutando consultas LINQ de reportes...");

                int? anio = numAnio.Value > 0 ? (int)numAnio.Value : null;
                int top = (int)numTop.Value;

                var tOcu = _resCtrl.ResumenOcupacionAsync(anio);
                var tIng = _pagoCtrl.IngresosPorPeriodoAsync();
                var tPla = _restCtrl.MasSolicitadosAsync(top);
                await Task.WhenAll(tOcu, tIng, tPla);

                dgvOcupacion.DataSource = (tOcu.Result.Data ?? Enumerable.Empty<ResumenOcupacionMesDTO>())
                    .Select(x => new
                    {
                        x.Anio,
                        x.Mes,
                        Reservaciones = x.TotalReservaciones,
                        Noches = x.TotalNoches,
                        IngresoEstimado = x.IngresoEstimado.ToString("C2")
                    }).ToList();

                dgvIngresos.DataSource = (tIng.Result.Data ?? Enumerable.Empty<IngresoPeriodoDTO>())
                    .Select(x => new
                    {
                        x.Anio,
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
            }
            finally
            {
                OcultarCarga();
            }
        }

        private void ExportarTablaActualCsv()
        {
            var dgv = tabControl.SelectedIndex switch
            {
                0 => dgvOcupacion,
                1 => dgvIngresos,
                _ => dgvPlatillos
            };

            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("No hay filas para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Archivo CSV (Excel)|*.csv",
                FileName = $"Reporte_Hotel_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            var sb = new StringBuilder();
            var headers = dgv.Columns.Cast<DataGridViewColumn>().Select(c => $"\"{c.HeaderText}\"");
            sb.AppendLine(string.Join(",", headers));

            foreach (DataGridViewRow row in dgv.Rows)
            {
                var vals = row.Cells.Cast<DataGridViewCell>().Select(c => $"\"{(c.Value?.ToString() ?? "").Replace("\"", "\"\"")}\"");
                sb.AppendLine(string.Join(",", vals));
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Reporte exportado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
