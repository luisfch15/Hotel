using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Componentes;
using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    /// <summary>
    /// Pantalla principal del portal del huésped con resumen de su estadía activa, reservas y pedidos.
    /// Utilizada por el rol Cliente (Huésped).
    /// </summary>
    public partial class FrmMiEstadiaUsuario : Form
    {
        private readonly ReservacionControlador _resCtrl;
        private readonly RestauranteControlador _restCtrl;
        private readonly SesionActual _sesion;
        private bool _cargando;

        public Action<string>? NavegarA { get; set; }

        public FrmMiEstadiaUsuario(
            ReservacionControlador resCtrl,
            RestauranteControlador restCtrl,
            SesionActual sesion)
        {
            InitializeComponent();
            _resCtrl = resCtrl;
            _restCtrl = restCtrl;
            _sesion = sesion;
            lblSaludo.Text = $"Hola, {_sesion.NombreCompleto}";
        }

        private void MostrarCarga(string mensaje = "Procesando...")
        {
            _cargando = true;
            lblLoading.Text = mensaje;
            pnlLoading.Visible = true;
            pnlLoading.BringToFront();
            Cursor = Cursors.WaitCursor;
        }

        private void OcultarCarga()
        {
            _cargando = false;
            if (IsDisposed) return;
            pnlLoading.Visible = false;
            Cursor = Cursors.Default;
        }

        private async void FrmMiEstadiaUsuario_Load(object? sender, EventArgs e) => await CargarMiEstadiaAsync();
        private async void btnActualizar_Click(object? sender, EventArgs e) => await CargarMiEstadiaAsync();
        private void btnReservar_Click(object? sender, EventArgs e) => NavegarA?.Invoke("Reservaciones");
        private void btnPedirRestaurante_Click(object? sender, EventArgs e) => NavegarA?.Invoke("RestauranteUsuario");

        /// <summary>
        /// Carga las reservaciones del huésped autenticado, destaca la estadía activa y lista sus pedidos asociados.
        /// </summary>
        private async Task CargarMiEstadiaAsync()
        {
            if (_cargando) return;
            try
            {
                MostrarCarga("Cargando tu estadía y pedidos...");

                var resResp = await _resCtrl.ListarAsync();
                var pedResp = await _restCtrl.ListarPedidosAsync();
                if (IsDisposed) return;

                if (!resResp.Success || !pedResp.Success)
                {
                    var msg = !resResp.Success ? resResp.Error : pedResp.Error;
                    MessageBox.Show(
                        string.IsNullOrWhiteSpace(msg) ? "No se pudo consultar la información de tu estadía." : msg,
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                var todasReservas = resResp.Data?.ToList() ?? new();
                var clienteId = _sesion.Cliente?.Id ?? _sesion.Usuario?.ClienteId ?? 0;

                // Un huésped jamás debe ver reservaciones ajenas aunque clienteId == 0
                List<ETReservacione> misReservas;
                if (clienteId > 0)
                {
                    misReservas = todasReservas.Where(r => r.ClienteId == clienteId).OrderByDescending(r => r.FechaInicio).ToList();
                }
                else if (_sesion.PuedeGestionarTodasReservaciones)
                {
                    misReservas = todasReservas.OrderByDescending(r => r.FechaInicio).ToList();
                }
                else
                {
                    misReservas = new List<ETReservacione>();
                }

                var activa = misReservas.FirstOrDefault(r => r.Estado != "Cancelada" && r.Estado != "Completada")
                    ?? misReservas.FirstOrDefault();

                if (activa != null)
                {
                    lblEstadoReserva.Text = $"Reservación {activa.Codigo} · Estado: {activa.Estado}";
                    lblDetalleEstadia.Text = $"Check-in: {activa.FechaInicio:dd/MM/yyyy}   |   Check-out: {activa.FechaFin:dd/MM/yyyy}   |   {activa.NochesHospedaje} noche(s)   |   Total: {activa.CostoTotal:C2}";
                    lblSaldo.Text = $"Saldo pendiente: {activa.SaldoPendiente:C2}";
                    lblSaldo.ForeColor = activa.SaldoPendiente > 0 ? TemaMinimalista.Advertencia : TemaMinimalista.Exito;
                }
                else
                {
                    lblEstadoReserva.Text = "Aún no tienes reservaciones activas";
                    lblDetalleEstadia.Text = "Usa '+ Reservar Habitación' para buscar disponibilidad en tiempo real.";
                    lblSaldo.Text = "Saldo pendiente: ₡0.00";
                }

                dgvMisReservas.DataSource = misReservas.Select(r => new
                {
                    r.Codigo,
                    Entrada = r.FechaInicio.ToString("dd/MM/yyyy"),
                    Salida = r.FechaFin.ToString("dd/MM/yyyy"),
                    r.Estado,
                    Total = r.CostoTotal.ToString("C2"),
                    Saldo = r.SaldoPendiente.ToString("C2")
                }).ToList();

                var idsReservas = misReservas.Select(r => r.Id).ToHashSet();
                dgvMisPedidos.DataSource = (pedResp.Data ?? Enumerable.Empty<ETPedidosRestaurante>())
                    .Where(p => idsReservas.Contains(p.ReservacionId))
                    .OrderByDescending(p => p.FechaPedido)
                    .Select(p => new
                    {
                        Codigo = p.CodigoPedido,
                        Fecha = p.FechaPedido.ToString("dd/MM HH:mm"),
                        Modalidad = p.ModalidadPedido,
                        Estado = p.EstadoPedido,
                        Total = p.Total.ToString("C2")
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show($"No se pudo cargar tu estadía: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
