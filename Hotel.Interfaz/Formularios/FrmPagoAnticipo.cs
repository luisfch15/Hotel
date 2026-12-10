using System.Globalization;
using System.Text.RegularExpressions;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    public partial class FrmPagoAnticipo : Form
    {
        private readonly PagoFacturaControlador _pagoCtrl;
        private readonly SesionActual _sesion;
        private readonly ETReservacione _reserva;
        private readonly decimal _montoAnticipo;

        public string? NumeroComprobante { get; private set; }

        public FrmPagoAnticipo(
            PagoFacturaControlador pagoCtrl,
            SesionActual sesion,
            ETReservacione reserva)
        {
            InitializeComponent();
            _pagoCtrl = pagoCtrl;
            _sesion = sesion;
            _reserva = reserva;
            _montoAnticipo = CalcularAnticipoPendiente(reserva);

            lblResumen.Text =
                $"Reservación: {_reserva.Codigo}\n" +
                $"Estadía: {_reserva.FechaInicio:dd/MM/yyyy} al {_reserva.FechaFin:dd/MM/yyyy}\n" +
                $"Total de la reservación: {_reserva.CostoTotal:C2}\n" +
                $"Pagado hasta hoy: {_reserva.TotalPagado:C2}\n" +
                $"ANTICIPO A PAGAR: {_montoAnticipo:C2}";

            btnPagar.Text = $"Pagar {_montoAnticipo:C2}";
            cboMetodo.SelectedIndex = 0;
        }

        /// <summary>
        /// Monto del anticipo que aún falta cubrir (anticipo requerido - pagado),
        /// sin exceder el saldo pendiente de la reservación.
        /// </summary>
        public static decimal CalcularAnticipoPendiente(ETReservacione r)
        {
            var restante = r.MontoAnticipoRequerido - r.TotalPagado;
            if (r.SaldoPendiente > 0 && restante > r.SaldoPendiente)
                restante = r.SaldoPendiente;
            return Math.Max(0m, Math.Round(restante, 2));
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

        private bool EsPagoConTarjeta => cboMetodo.SelectedIndex == 0;

        private void cboMetodo_SelectedIndexChanged(object? sender, EventArgs e)
        {
            lblError.Text = string.Empty;
            pnlTarjeta.Visible = EsPagoConTarjeta;
            pnlTransferencia.Visible = !EsPagoConTarjeta;

            var metodo = cboMetodo.SelectedItem?.ToString() ?? string.Empty;
            lblInfoTransferencia.Text =
                $"Realiza el pago por {_montoAnticipo:C2} mediante {metodo} y escribe el número de comprobante que te entregó tu banco.";
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private async void btnPagar_Click(object? sender, EventArgs e)
        {
            await PagarAsync();
        }

        private string? ValidarYObtenerReferencia()
        {
            if (EsPagoConTarjeta)
            {
                var titular = txtTitular.Text.Trim();
                var numero = Regex.Replace(txtNumTarjeta.Text, @"[\s-]", string.Empty);
                var vence = txtVence.Text.Trim();
                var cvv = txtCvv.Text.Trim();

                if (string.IsNullOrWhiteSpace(titular))
                {
                    lblError.Text = "Escribe el nombre del titular de la tarjeta.";
                    return null;
                }
                if (!Regex.IsMatch(numero, @"^\d{13,19}$"))
                {
                    lblError.Text = "El número de tarjeta no es válido.";
                    return null;
                }
                if (!Regex.IsMatch(vence, @"^(0[1-9]|1[0-2])/\d{2}$") ||
                    !DateTime.TryParseExact(vence, "MM/yy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fechaVence) ||
                    fechaVence.AddMonths(1) <= DateTime.Today)
                {
                    lblError.Text = "La fecha de vencimiento no es válida o la tarjeta está vencida.";
                    return null;
                }
                if (!Regex.IsMatch(cvv, @"^\d{3,4}$"))
                {
                    lblError.Text = "El código de seguridad debe tener 3 o 4 dígitos.";
                    return null;
                }

                // Solo se guardan los últimos 4 dígitos; nunca el número completo ni el código.
                var referencia = $"Tarjeta terminación {numero[^4..]} - {titular}";
                return referencia.Length > 100 ? referencia[..100] : referencia;
            }

            var comprobante = txtComprobante.Text.Trim();
            if (string.IsNullOrWhiteSpace(comprobante))
            {
                lblError.Text = "Escribe el número de comprobante del pago.";
                return null;
            }
            return comprobante;
        }

        private async Task PagarAsync()
        {
            lblError.Text = string.Empty;

            if (_montoAnticipo <= 0)
            {
                lblError.Text = "Esta reservación no tiene anticipo pendiente.";
                return;
            }

            var referencia = ValidarYObtenerReferencia();
            if (referencia == null) return;

            var pago = new ETPago
            {
                ReservacionId = _reserva.Id,
                UsuarioRegistroId = _sesion.Usuario?.Id > 0 ? _sesion.Usuario.Id : null,
                Monto = _montoAnticipo,
                MetodoPago = cboMetodo.SelectedItem?.ToString() ?? "Tarjeta de Crédito/Débito",
                ReferenciaTransaccion = referencia,
                EstadoPago = "Confirmado",
                TipoComprobante = "Recibo",
                Observaciones = "Pago de anticipo realizado por el cliente."
            };

            try
            {
                MostrarCarga("Procesando pago del anticipo...");
                var resp = await _pagoCtrl.RegistrarPagoAsync(pago);
                if (!resp.Success)
                {
                    lblError.Text = string.IsNullOrWhiteSpace(resp.Error)
                        ? "No se pudo procesar el pago. Inténtalo de nuevo."
                        : resp.Error;
                    return;
                }

                NumeroComprobante = resp.Data?.NumeroComprobante;
                MessageBox.Show(
                    $"¡Pago realizado con éxito!\n\nComprobante: {NumeroComprobante}\nMonto: {_montoAnticipo:C2}\n\nTu reservación {_reserva.Codigo} quedó confirmada.",
                    "Anticipo pagado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
