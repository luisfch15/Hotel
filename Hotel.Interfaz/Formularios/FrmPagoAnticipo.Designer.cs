namespace Hotel.Interfaz.Formularios
{
    partial class FrmPagoAnticipo
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblResumen = new Label();
            lblMonto = new Label();
            numMontoPagar = new NumericUpDown();
            btnUsarAnticipo = new Button();
            btnUsarSaldo = new Button();
            lblMetodo = new Label();
            cboMetodo = new ComboBox();
            pnlTarjeta = new Panel();
            txtCvv = new TextBox();
            lblCvv = new Label();
            txtVence = new TextBox();
            lblVence = new Label();
            txtNumTarjeta = new TextBox();
            lblNumTarjeta = new Label();
            txtTitular = new TextBox();
            lblTitular = new Label();
            pnlTransferencia = new Panel();
            lblInfoTransferencia = new Label();
            txtComprobante = new TextBox();
            lblComprobante = new Label();
            lblError = new Label();
            btnCancelar = new Button();
            btnPagar = new Button();
            pnlLoading = new Panel();
            pbLoading = new ProgressBar();
            lblLoading = new Label();
            ((System.ComponentModel.ISupportInitialize)numMontoPagar).BeginInit();
            pnlTarjeta.SuspendLayout();
            pnlTransferencia.SuspendLayout();
            pnlLoading.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitulo.Location = new Point(20, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(440, 26);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Pagar o Abonar Reservación";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.Font = new Font("Segoe UI", 9F);
            lblSubtitulo.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitulo.Location = new Point(20, 42);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(440, 20);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Elige si deseas pagar el anticipo mínimo, un abono o el saldo total.";
            // 
            // lblResumen
            // 
            lblResumen.BackColor = Color.FromArgb(248, 250, 252);
            lblResumen.BorderStyle = BorderStyle.FixedSingle;
            lblResumen.Font = new Font("Segoe UI", 9F);
            lblResumen.ForeColor = Color.FromArgb(15, 23, 42);
            lblResumen.Location = new Point(20, 68);
            lblResumen.Name = "lblResumen";
            lblResumen.Padding = new Padding(10);
            lblResumen.Size = new Size(440, 108);
            lblResumen.TabIndex = 2;
            lblResumen.Text = "Resumen de la reservación";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMonto.Location = new Point(20, 186);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(124, 15);
            lblMonto.TabIndex = 3;
            lblMonto.Text = "Monto a pagar (₡)";
            // 
            // numMontoPagar
            // 
            numMontoPagar.DecimalPlaces = 2;
            numMontoPagar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            numMontoPagar.Location = new Point(20, 206);
            numMontoPagar.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numMontoPagar.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            numMontoPagar.Name = "numMontoPagar";
            numMontoPagar.Size = new Size(162, 24);
            numMontoPagar.TabIndex = 4;
            numMontoPagar.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            numMontoPagar.ValueChanged += numMontoPagar_ValueChanged;
            // 
            // btnUsarAnticipo
            // 
            btnUsarAnticipo.BackColor = Color.FromArgb(248, 250, 252);
            btnUsarAnticipo.Cursor = Cursors.Hand;
            btnUsarAnticipo.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnUsarAnticipo.FlatStyle = FlatStyle.Flat;
            btnUsarAnticipo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnUsarAnticipo.ForeColor = Color.FromArgb(30, 41, 59);
            btnUsarAnticipo.Location = new Point(190, 204);
            btnUsarAnticipo.Name = "btnUsarAnticipo";
            btnUsarAnticipo.Size = new Size(130, 28);
            btnUsarAnticipo.TabIndex = 5;
            btnUsarAnticipo.Text = "Anticipo 30%";
            btnUsarAnticipo.UseVisualStyleBackColor = false;
            btnUsarAnticipo.Click += btnUsarAnticipo_Click;
            // 
            // btnUsarSaldo
            // 
            btnUsarSaldo.BackColor = Color.FromArgb(239, 246, 255);
            btnUsarSaldo.Cursor = Cursors.Hand;
            btnUsarSaldo.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnUsarSaldo.FlatStyle = FlatStyle.Flat;
            btnUsarSaldo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnUsarSaldo.ForeColor = Color.FromArgb(29, 78, 216);
            btnUsarSaldo.Location = new Point(328, 204);
            btnUsarSaldo.Name = "btnUsarSaldo";
            btnUsarSaldo.Size = new Size(132, 28);
            btnUsarSaldo.TabIndex = 6;
            btnUsarSaldo.Text = "Saldo Total";
            btnUsarSaldo.UseVisualStyleBackColor = false;
            btnUsarSaldo.Click += btnUsarSaldo_Click;
            // 
            // lblMetodo
            // 
            lblMetodo.AutoSize = true;
            lblMetodo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMetodo.Location = new Point(20, 242);
            lblMetodo.Name = "lblMetodo";
            lblMetodo.Size = new Size(103, 15);
            lblMetodo.TabIndex = 7;
            lblMetodo.Text = "Método de pago";
            // 
            // cboMetodo
            // 
            cboMetodo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMetodo.Font = new Font("Segoe UI", 9.5F);
            cboMetodo.Items.AddRange(new object[] { "Tarjeta de Crédito/Débito", "Transferencia Bancaria", "SINPE Móvil" });
            cboMetodo.Location = new Point(20, 262);
            cboMetodo.Name = "cboMetodo";
            cboMetodo.Size = new Size(440, 25);
            cboMetodo.TabIndex = 8;
            cboMetodo.SelectedIndexChanged += cboMetodo_SelectedIndexChanged;
            // 
            // pnlTarjeta
            // 
            pnlTarjeta.Controls.Add(txtCvv);
            pnlTarjeta.Controls.Add(lblCvv);
            pnlTarjeta.Controls.Add(txtVence);
            pnlTarjeta.Controls.Add(lblVence);
            pnlTarjeta.Controls.Add(txtNumTarjeta);
            pnlTarjeta.Controls.Add(lblNumTarjeta);
            pnlTarjeta.Controls.Add(txtTitular);
            pnlTarjeta.Controls.Add(lblTitular);
            pnlTarjeta.Location = new Point(20, 298);
            pnlTarjeta.Name = "pnlTarjeta";
            pnlTarjeta.Size = new Size(440, 154);
            pnlTarjeta.TabIndex = 9;
            // 
            // lblTitular
            // 
            lblTitular.AutoSize = true;
            lblTitular.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitular.Location = new Point(0, 0);
            lblTitular.Name = "lblTitular";
            lblTitular.Size = new Size(157, 15);
            lblTitular.TabIndex = 0;
            lblTitular.Text = "Nombre del titular (tarjeta)";
            // 
            // txtTitular
            // 
            txtTitular.BorderStyle = BorderStyle.FixedSingle;
            txtTitular.Font = new Font("Segoe UI", 9.5F);
            txtTitular.Location = new Point(0, 20);
            txtTitular.MaxLength = 60;
            txtTitular.Name = "txtTitular";
            txtTitular.Size = new Size(440, 24);
            txtTitular.TabIndex = 1;
            // 
            // lblNumTarjeta
            // 
            lblNumTarjeta.AutoSize = true;
            lblNumTarjeta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNumTarjeta.Location = new Point(0, 52);
            lblNumTarjeta.Name = "lblNumTarjeta";
            lblNumTarjeta.Size = new Size(110, 15);
            lblNumTarjeta.TabIndex = 2;
            lblNumTarjeta.Text = "Número de tarjeta";
            // 
            // txtNumTarjeta
            // 
            txtNumTarjeta.BorderStyle = BorderStyle.FixedSingle;
            txtNumTarjeta.Font = new Font("Segoe UI", 9.5F);
            txtNumTarjeta.Location = new Point(0, 72);
            txtNumTarjeta.MaxLength = 23;
            txtNumTarjeta.Name = "txtNumTarjeta";
            txtNumTarjeta.Size = new Size(440, 24);
            txtNumTarjeta.TabIndex = 3;
            // 
            // lblVence
            // 
            lblVence.AutoSize = true;
            lblVence.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVence.Location = new Point(0, 104);
            lblVence.Name = "lblVence";
            lblVence.Size = new Size(122, 15);
            lblVence.TabIndex = 4;
            lblVence.Text = "Vencimiento (MM/AA)";
            // 
            // txtVence
            // 
            txtVence.BorderStyle = BorderStyle.FixedSingle;
            txtVence.Font = new Font("Segoe UI", 9.5F);
            txtVence.Location = new Point(0, 124);
            txtVence.MaxLength = 5;
            txtVence.Name = "txtVence";
            txtVence.Size = new Size(130, 24);
            txtVence.TabIndex = 5;
            // 
            // lblCvv
            // 
            lblCvv.AutoSize = true;
            lblCvv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCvv.Location = new Point(150, 104);
            lblCvv.Name = "lblCvv";
            lblCvv.Size = new Size(118, 15);
            lblCvv.TabIndex = 6;
            lblCvv.Text = "Código de seguridad";
            // 
            // txtCvv
            // 
            txtCvv.BorderStyle = BorderStyle.FixedSingle;
            txtCvv.Font = new Font("Segoe UI", 9.5F);
            txtCvv.Location = new Point(150, 124);
            txtCvv.MaxLength = 4;
            txtCvv.Name = "txtCvv";
            txtCvv.Size = new Size(90, 24);
            txtCvv.TabIndex = 7;
            txtCvv.UseSystemPasswordChar = true;
            // 
            // pnlTransferencia
            // 
            pnlTransferencia.Controls.Add(lblInfoTransferencia);
            pnlTransferencia.Controls.Add(txtComprobante);
            pnlTransferencia.Controls.Add(lblComprobante);
            pnlTransferencia.Location = new Point(20, 298);
            pnlTransferencia.Name = "pnlTransferencia";
            pnlTransferencia.Size = new Size(440, 154);
            pnlTransferencia.TabIndex = 10;
            pnlTransferencia.Visible = false;
            // 
            // lblComprobante
            // 
            lblComprobante.AutoSize = true;
            lblComprobante.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblComprobante.Location = new Point(0, 0);
            lblComprobante.Name = "lblComprobante";
            lblComprobante.Size = new Size(145, 15);
            lblComprobante.TabIndex = 0;
            lblComprobante.Text = "Número de comprobante";
            // 
            // txtComprobante
            // 
            txtComprobante.BorderStyle = BorderStyle.FixedSingle;
            txtComprobante.Font = new Font("Segoe UI", 9.5F);
            txtComprobante.Location = new Point(0, 20);
            txtComprobante.MaxLength = 60;
            txtComprobante.Name = "txtComprobante";
            txtComprobante.Size = new Size(440, 24);
            txtComprobante.TabIndex = 1;
            // 
            // lblInfoTransferencia
            // 
            lblInfoTransferencia.Font = new Font("Segoe UI", 9F);
            lblInfoTransferencia.ForeColor = Color.FromArgb(100, 116, 139);
            lblInfoTransferencia.Location = new Point(0, 56);
            lblInfoTransferencia.Name = "lblInfoTransferencia";
            lblInfoTransferencia.Size = new Size(440, 60);
            lblInfoTransferencia.TabIndex = 2;
            lblInfoTransferencia.Text = "Realiza el pago por el monto indicado y escribe el número de comprobante que te entregó tu banco.";
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.FromArgb(220, 38, 38);
            lblError.Location = new Point(20, 458);
            lblError.Name = "lblError";
            lblError.Size = new Size(440, 34);
            lblError.TabIndex = 11;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.White;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9.5F);
            btnCancelar.Location = new Point(20, 498);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(200, 40);
            btnCancelar.TabIndex = 13;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnPagar
            // 
            btnPagar.BackColor = Color.FromArgb(22, 163, 74);
            btnPagar.Cursor = Cursors.Hand;
            btnPagar.FlatAppearance.BorderSize = 0;
            btnPagar.FlatStyle = FlatStyle.Flat;
            btnPagar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPagar.ForeColor = Color.White;
            btnPagar.Location = new Point(236, 498);
            btnPagar.Name = "btnPagar";
            btnPagar.Size = new Size(224, 40);
            btnPagar.TabIndex = 12;
            btnPagar.Text = "Confirmar Pago";
            btnPagar.UseVisualStyleBackColor = false;
            btnPagar.Click += btnPagar_Click;
            // 
            // pnlLoading
            // 
            pnlLoading.BackColor = Color.FromArgb(241, 245, 249);
            pnlLoading.Controls.Add(pbLoading);
            pnlLoading.Controls.Add(lblLoading);
            pnlLoading.Dock = DockStyle.Fill;
            pnlLoading.Location = new Point(0, 0);
            pnlLoading.Name = "pnlLoading";
            pnlLoading.Size = new Size(480, 558);
            pnlLoading.TabIndex = 14;
            pnlLoading.Visible = false;
            // 
            // lblLoading
            // 
            lblLoading.Anchor = AnchorStyles.None;
            lblLoading.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLoading.ForeColor = Color.FromArgb(15, 23, 42);
            lblLoading.Location = new Point(40, 242);
            lblLoading.Name = "lblLoading";
            lblLoading.Size = new Size(400, 26);
            lblLoading.TabIndex = 0;
            lblLoading.Text = "Procesando pago...";
            lblLoading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pbLoading
            // 
            pbLoading.Anchor = AnchorStyles.None;
            pbLoading.Location = new Point(40, 278);
            pbLoading.MarqueeAnimationSpeed = 30;
            pbLoading.Name = "pbLoading";
            pbLoading.Size = new Size(400, 24);
            pbLoading.Style = ProgressBarStyle.Marquee;
            pbLoading.TabIndex = 1;
            // 
            // FrmPagoAnticipo
            // 
            AcceptButton = btnPagar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancelar;
            ClientSize = new Size(480, 558);
            Controls.Add(lblTitulo);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblResumen);
            Controls.Add(lblMonto);
            Controls.Add(numMontoPagar);
            Controls.Add(btnUsarAnticipo);
            Controls.Add(btnUsarSaldo);
            Controls.Add(lblMetodo);
            Controls.Add(cboMetodo);
            Controls.Add(pnlTarjeta);
            Controls.Add(pnlTransferencia);
            Controls.Add(lblError);
            Controls.Add(btnPagar);
            Controls.Add(btnCancelar);
            Controls.Add(pnlLoading);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmPagoAnticipo";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Pagar o Abonar Reservación";
            ((System.ComponentModel.ISupportInitialize)numMontoPagar).EndInit();
            pnlTarjeta.ResumeLayout(false);
            pnlTarjeta.PerformLayout();
            pnlTransferencia.ResumeLayout(false);
            pnlTransferencia.PerformLayout();
            pnlLoading.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo = null!;
        private Label lblSubtitulo = null!;
        private Label lblResumen = null!;
        private Label lblMonto = null!;
        private NumericUpDown numMontoPagar = null!;
        private Button btnUsarAnticipo = null!;
        private Button btnUsarSaldo = null!;
        private Label lblMetodo = null!;
        private ComboBox cboMetodo = null!;
        private Panel pnlTarjeta = null!;
        private Label lblTitular = null!;
        private TextBox txtTitular = null!;
        private Label lblNumTarjeta = null!;
        private TextBox txtNumTarjeta = null!;
        private Label lblVence = null!;
        private TextBox txtVence = null!;
        private Label lblCvv = null!;
        private TextBox txtCvv = null!;
        private Panel pnlTransferencia = null!;
        private Label lblComprobante = null!;
        private TextBox txtComprobante = null!;
        private Label lblInfoTransferencia = null!;
        private Label lblError = null!;
        private Button btnCancelar = null!;
        private Button btnPagar = null!;
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
    }
}
