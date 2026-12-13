using System.Globalization;
using System.Text.RegularExpressions;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    /// <summary>
    /// Diálogo modal para que el huésped realice pagos de anticipo o abonos a una reservación pendiente.
    /// Utilizado por el rol Cliente (Huésped) desde el módulo de reservaciones.
    /// </summary>
    public partial class FrmPagoAnticipo : Form
    {
        private readonly PagoFacturaControlador _pagoCtrl;
        private readonly SesionActual _sesion;
        private readonly ETReservacione _reserva;
        private readonly decimal _anticipoPendiente;
        private readonly decimal _saldoPendiente;
        private bool _procesando;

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
            _saldoPendiente = Math.Max(0m, Math.Round(_reserva.SaldoPendiente, 2));
            _anticipoPendiente = CalcularAnticipoPendiente(_reserva);

            lblResumen.Text =
                $"Reservación: {_reserva.Codigo} ({_reserva.Estado})\n" +
                $"Estadía: {_reserva.FechaInicio:dd/MM/yyyy} al {_reserva.FechaFin:dd/MM/yyyy}\n" +
                $"Total: {_reserva.CostoTotal:C2}   |   Pagado: {_reserva.TotalPagado:C2}\n" +
                $"Saldo pendiente: {_saldoPendiente:C2}" +
                (_anticipoPendiente > 0 ? $"\nAnticipo mínimo pendiente (30%): {_anticipoPendiente:C2}" : "\nAnticipo mínimo cubierto (puedes abonar o cancelar el saldo).");

            numMontoPagar.Maximum = Math.Max(0.01m, _saldoPendiente);
            decimal sugerido = _anticipoPendiente > 0 ? _anticipoPendiente : _saldoPendiente;
            numMontoPagar.Value = Math.Clamp(sugerido, numMontoPagar.Minimum, numMontoPagar.Maximum);

            btnUsarAnticipo.Enabled = _anticipoPendiente > 0;
            btnUsarSaldo.Enabled = _saldoPendiente > 0;

            cboMetodo.SelectedIndex = 0;
            ActualizarEtiquetasMonto();
        }

        // Calcula el monto restante para cubrir el anticipo mínimo requerido (30%) sin exceder el saldo pendiente
        public static decimal CalcularAnticipoPendiente(ETReservacione r)
        {
            var restante = r.MontoAnticipoRequerido - r.TotalPagado;
            if (r.SaldoPendiente > 0 && restante > r.SaldoPendiente)
                restante = r.SaldoPendiente;
            return Math.Max(0m, Math.Round(restante, 2));
        }

        private void MostrarCarga(string mensaje = "Procesando...")
        {
            _procesando = true;
            AcceptButton = null;
            CancelButton = null;
            btnPagar.Enabled = false;
            btnCancelar.Enabled = false;
            lblLoading.Text = mensaje;
            pnlLoading.Visible = true;
            pnlLoading.BringToFront();
            Cursor = Cursors.WaitCursor;
        }

        private void OcultarCarga()
        {
            _procesando = false;
            if (IsDisposed) return;
            pnlLoading.Visible = false;
            btnPagar.Enabled = true;
            btnCancelar.Enabled = true;
            AcceptButton = btnPagar;
            CancelButton = btnCancelar;
            Cursor = Cursors.Default;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_procesando && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                return;
            }
            base.OnFormClosing(e);
        }

        private bool EsPagoConTarjeta => cboMetodo.SelectedIndex == 0;

        private void ActualizarEtiquetasMonto()
        {
            var monto = numMontoPagar.Value;
            btnPagar.Text = $"Pagar {monto:C2}";
            var metodo = cboMetodo.SelectedItem?.ToString() ?? string.Empty;
            lblInfoTransferencia.Text =
                $"Realiza el pago por {monto:C2} mediante {metodo} y escribe el número de comprobante que te entregó tu banco.";
        }

        private void numMontoPagar_ValueChanged(object? sender, EventArgs e) => ActualizarEtiquetasMonto();

        private void btnUsarAnticipo_Click(object? sender, EventArgs e)
        {
            if (_anticipoPendiente > 0m)
                numMontoPagar.Value = Math.Clamp(_anticipoPendiente, numMontoPagar.Minimum, numMontoPagar.Maximum);
        }

        private void btnUsarSaldo_Click(object? sender, EventArgs e)
        {
            if (_saldoPendiente > 0m)
                numMontoPagar.Value = Math.Clamp(_saldoPendiente, numMontoPagar.Minimum, numMontoPagar.Maximum);
        }

        private void cboMetodo_SelectedIndexChanged(object? sender, EventArgs e)
        {
            lblError.Text = string.Empty;
            pnlTarjeta.Visible = EsPagoConTarjeta;
            pnlTransferencia.Visible = !EsPagoConTarjeta;
            ActualizarEtiquetasMonto();
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            if (_procesando) return;
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private async void btnPagar_Click(object? sender, EventArgs e)
        {
            await PagarAsync();
        }

        /// <summary>
        /// Valida los datos de tarjeta o comprobante bancario y devuelve una referencia segura para almacenar.
        /// </summary>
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

        /// <summary>
        /// Valida el monto a abonar, registra el pago confirmado en la API e informa si la reserva quedó confirmada.
        /// </summary>
        private async Task PagarAsync()
        {
            if (_procesando) return;
            lblError.Text = string.Empty;

            if (_saldoPendiente <= 0)
            {
                lblError.Text = "Esta reservación ya se encuentra cancelada en su totalidad.";
                return;
            }

            var monto = Math.Round(numMontoPagar.Value, 2);
            if (monto <= 0 || monto > _saldoPendiente)
            {
                lblError.Text = $"El monto debe ser mayor que ₡0 y no puede exceder el saldo pendiente ({_saldoPendiente:C2}).";
                return;
            }

            var referencia = ValidarYObtenerReferencia();
            if (referencia == null) return;

            var pago = new ETPago
            {
                ReservacionId = _reserva.Id,
                UsuarioRegistroId = _sesion.Usuario?.Id > 0 ? _sesion.Usuario.Id : null,
                Monto = monto,
                MetodoPago = cboMetodo.SelectedItem?.ToString() ?? "Tarjeta de Crédito/Débito",
                ReferenciaTransaccion = referencia,
                EstadoPago = "Confirmado",
                TipoComprobante = "Recibo",
                Observaciones = monto >= _saldoPendiente
                    ? "Pago total realizado por el cliente."
                    : "Abono / anticipo realizado por el cliente."
            };

            try
            {
                MostrarCarga("Procesando pago...");
                var resp = await _pagoCtrl.RegistrarPagoAsync(pago);
                if (IsDisposed) return;
                if (!resp.Success)
                {
                    lblError.Text = string.IsNullOrWhiteSpace(resp.Error)
                        ? "No se pudo procesar el pago. Inténtalo de nuevo."
                        : resp.Error;
                    return;
                }

                NumeroComprobante = resp.Data?.NumeroComprobante;
                decimal nuevoPagado = _reserva.TotalPagado + monto;
                decimal nuevoSaldo = Math.Max(0m, _reserva.CostoTotal - nuevoPagado);
                string estadoMsg = nuevoPagado >= _reserva.MontoAnticipoRequerido
                    ? "Tu reservación quedó Confirmada."
                    : $"Te faltan {(_reserva.MontoAnticipoRequerido - nuevoPagado):C2} para completar el anticipo y confirmar.";

                MessageBox.Show(
                    $"¡Pago realizado con éxito!\n\nComprobante: {NumeroComprobante}\nMonto pagado: {monto:C2}\nSaldo restante: {nuevoSaldo:C2}\n\n{estadoMsg}",
                    "Pago registrado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                _procesando = false;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                if (!IsDisposed) lblError.Text = $"Ocurrió un error al procesar el pago: {ex.Message}";
            }
            finally
            {
                OcultarCarga();
            }
        }
    }
}
