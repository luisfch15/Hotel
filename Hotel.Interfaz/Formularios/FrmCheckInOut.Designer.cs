namespace Hotel.Interfaz.Formularios
{
    partial class FrmCheckInOut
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
            pnlSplit = new TableLayoutPanel();
            pnlLeft = new Panel();
            dgvReservas = new DataGridView();
            pnlBuscar = new Panel();
            btnRefrescar = new Button();
            txtBuscar = new TextBox();
            pnlRight = new Panel();
            cardOut = new Panel();
            btnCheckOut = new Button();
            txtObsOut = new TextBox();
            lblObsOut = new Label();
            numAjustes = new NumericUpDown();
            lblAjustes = new Label();
            chkInspeccion = new CheckBox();
            lblTitOut = new Label();
            cardIn = new Panel();
            btnCheckIn = new Button();
            txtLlave = new TextBox();
            lblLlave = new Label();
            lblTitIn = new Label();
            cardPago = new Panel();
            btnRegistrarPago = new Button();
            txtReferencia = new TextBox();
            lblReferencia = new Label();
            cboMetodoPago = new ComboBox();
            lblMetodo = new Label();
            numMonto = new NumericUpDown();
            lblMonto = new Label();
            lblTitPago = new Label();
            lblSeleccion = new Label();
            pnlLoading = new Panel();
            pbLoading = new ProgressBar();
            lblLoading = new Label();
            pnlSplit.SuspendLayout();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            pnlBuscar.SuspendLayout();
            pnlRight.SuspendLayout();
            cardOut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAjustes).BeginInit();
            cardIn.SuspendLayout();
            cardPago.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMonto).BeginInit();
            pnlLoading.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSplit
            // 
            pnlSplit.ColumnCount = 2;
            pnlSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            pnlSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            pnlSplit.Controls.Add(pnlLeft, 0, 0);
            pnlSplit.Controls.Add(pnlRight, 1, 0);
            pnlSplit.Dock = DockStyle.Fill;
            pnlSplit.Location = new Point(0, 0);
            pnlSplit.Name = "pnlSplit";
            pnlSplit.RowCount = 1;
            pnlSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlSplit.Size = new Size(960, 620);
            pnlSplit.TabIndex = 0;
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.White;
            pnlLeft.BorderStyle = BorderStyle.FixedSingle;
            pnlLeft.Controls.Add(dgvReservas);
            pnlLeft.Controls.Add(pnlBuscar);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Margin = new Padding(0, 0, 10, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(14);
            pnlLeft.Size = new Size(527, 620);
            pnlLeft.TabIndex = 0;
            // 
            // pnlBuscar
            // 
            pnlBuscar.Controls.Add(btnRefrescar);
            pnlBuscar.Controls.Add(txtBuscar);
            pnlBuscar.Dock = DockStyle.Top;
            pnlBuscar.Location = new Point(14, 14);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Size = new Size(497, 44);
            pnlBuscar.TabIndex = 0;
            // 
            // txtBuscar
            // 
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Location = new Point(0, 8);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Filtrar por código o estado...";
            txtBuscar.Size = new Size(340, 23);
            txtBuscar.TabIndex = 0;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // btnRefrescar
            // 
            btnRefrescar.BackColor = Color.White;
            btnRefrescar.Cursor = Cursors.Hand;
            btnRefrescar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefrescar.FlatStyle = FlatStyle.Flat;
            btnRefrescar.Location = new Point(350, 4);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(110, 32);
            btnRefrescar.TabIndex = 1;
            btnRefrescar.Text = "↻ Actualizar";
            btnRefrescar.UseVisualStyleBackColor = false;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // dgvReservas
            // 
            dgvReservas.AllowUserToAddRows = false;
            dgvReservas.AllowUserToDeleteRows = false;
            dgvReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservas.BackgroundColor = Color.White;
            dgvReservas.BorderStyle = BorderStyle.None;
            dgvReservas.Dock = DockStyle.Fill;
            dgvReservas.Location = new Point(14, 58);
            dgvReservas.Name = "dgvReservas";
            dgvReservas.ReadOnly = true;
            dgvReservas.RowHeadersVisible = false;
            dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservas.Size = new Size(497, 546);
            dgvReservas.TabIndex = 1;
            dgvReservas.CellClick += dgvReservas_CellClick;
            // 
            // pnlRight
            // 
            pnlRight.AutoScroll = true;
            pnlRight.Controls.Add(cardOut);
            pnlRight.Controls.Add(cardIn);
            pnlRight.Controls.Add(cardPago);
            pnlRight.Controls.Add(lblSeleccion);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(537, 0);
            pnlRight.Margin = new Padding(0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(423, 620);
            pnlRight.TabIndex = 1;
            // 
            // lblSeleccion
            // 
            lblSeleccion.AutoSize = false;
            lblSeleccion.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSeleccion.ForeColor = Color.FromArgb(37, 99, 235);
            lblSeleccion.Location = new Point(4, 6);
            lblSeleccion.Name = "lblSeleccion";
            lblSeleccion.Size = new Size(390, 28);
            lblSeleccion.TabIndex = 0;
            lblSeleccion.Text = "Selecciona una reservación para operar";
            // 
            // cardPago
            // 
            cardPago.BackColor = Color.White;
            cardPago.BorderStyle = BorderStyle.FixedSingle;
            cardPago.Controls.Add(btnRegistrarPago);
            cardPago.Controls.Add(txtReferencia);
            cardPago.Controls.Add(lblReferencia);
            cardPago.Controls.Add(cboMetodoPago);
            cardPago.Controls.Add(lblMetodo);
            cardPago.Controls.Add(numMonto);
            cardPago.Controls.Add(lblMonto);
            cardPago.Controls.Add(lblTitPago);
            cardPago.Location = new Point(4, 38);
            cardPago.Name = "cardPago";
            cardPago.Size = new Size(392, 192);
            cardPago.TabIndex = 1;
            // 
            // lblTitPago
            // 
            lblTitPago.AutoSize = true;
            lblTitPago.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitPago.Location = new Point(14, 12);
            lblTitPago.Name = "lblTitPago";
            lblTitPago.Size = new Size(205, 19);
            lblTitPago.TabIndex = 0;
            lblTitPago.Text = "1. Registrar Pago / Anticipo";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblMonto.Location = new Point(14, 40);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(64, 15);
            lblMonto.TabIndex = 1;
            lblMonto.Text = "Monto ($)";
            // 
            // numMonto
            // 
            numMonto.DecimalPlaces = 2;
            numMonto.Location = new Point(14, 58);
            numMonto.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numMonto.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMonto.Name = "numMonto";
            numMonto.Size = new Size(150, 23);
            numMonto.TabIndex = 2;
            numMonto.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // lblMetodo
            // 
            lblMetodo.AutoSize = true;
            lblMetodo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblMetodo.Location = new Point(176, 40);
            lblMetodo.Name = "lblMetodo";
            lblMetodo.Size = new Size(102, 15);
            lblMetodo.TabIndex = 3;
            lblMetodo.Text = "Método de pago";
            // 
            // cboMetodoPago
            // 
            cboMetodoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMetodoPago.Items.AddRange(new object[] { "Tarjeta de Crédito/Débito", "Efectivo", "Transferencia Bancaria", "SINPE Móvil" });
            cboMetodoPago.Location = new Point(176, 58);
            cboMetodoPago.Name = "cboMetodoPago";
            cboMetodoPago.Size = new Size(198, 23);
            cboMetodoPago.TabIndex = 4;
            // 
            // lblReferencia
            // 
            lblReferencia.AutoSize = true;
            lblReferencia.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblReferencia.Location = new Point(14, 90);
            lblReferencia.Name = "lblReferencia";
            lblReferencia.Size = new Size(165, 15);
            lblReferencia.TabIndex = 5;
            lblReferencia.Text = "Referencia / Comprobante";
            // 
            // txtReferencia
            // 
            txtReferencia.BorderStyle = BorderStyle.FixedSingle;
            txtReferencia.Location = new Point(14, 108);
            txtReferencia.Name = "txtReferencia";
            txtReferencia.PlaceholderText = "Ej. AUT-984312";
            txtReferencia.Size = new Size(360, 23);
            txtReferencia.TabIndex = 6;
            // 
            // btnRegistrarPago
            // 
            btnRegistrarPago.BackColor = Color.FromArgb(37, 99, 235);
            btnRegistrarPago.Cursor = Cursors.Hand;
            btnRegistrarPago.FlatAppearance.BorderSize = 0;
            btnRegistrarPago.FlatStyle = FlatStyle.Flat;
            btnRegistrarPago.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRegistrarPago.ForeColor = Color.White;
            btnRegistrarPago.Location = new Point(14, 142);
            btnRegistrarPago.Name = "btnRegistrarPago";
            btnRegistrarPago.Size = new Size(360, 36);
            btnRegistrarPago.TabIndex = 7;
            btnRegistrarPago.Text = "Registrar Pago";
            btnRegistrarPago.UseVisualStyleBackColor = false;
            btnRegistrarPago.Click += btnRegistrarPago_Click;
            // 
            // cardIn
            // 
            cardIn.BackColor = Color.White;
            cardIn.BorderStyle = BorderStyle.FixedSingle;
            cardIn.Controls.Add(btnCheckIn);
            cardIn.Controls.Add(txtLlave);
            cardIn.Controls.Add(lblLlave);
            cardIn.Controls.Add(lblTitIn);
            cardIn.Location = new Point(4, 240);
            cardIn.Name = "cardIn";
            cardIn.Size = new Size(392, 138);
            cardIn.TabIndex = 2;
            // 
            // lblTitIn
            // 
            lblTitIn.AutoSize = true;
            lblTitIn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitIn.Location = new Point(14, 12);
            lblTitIn.Name = "lblTitIn";
            lblTitIn.Size = new Size(220, 19);
            lblTitIn.TabIndex = 0;
            lblTitIn.Text = "2. Check-In (Ingreso de Huésped)";
            // 
            // lblLlave
            // 
            lblLlave.AutoSize = true;
            lblLlave.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLlave.Location = new Point(14, 40);
            lblLlave.Name = "lblLlave";
            lblLlave.Size = new Size(210, 15);
            lblLlave.TabIndex = 1;
            lblLlave.Text = "Código de llave magnética (opcional)";
            // 
            // txtLlave
            // 
            txtLlave.BorderStyle = BorderStyle.FixedSingle;
            txtLlave.Location = new Point(14, 58);
            txtLlave.Name = "txtLlave";
            txtLlave.PlaceholderText = "Se genera automáticamente si queda vacío";
            txtLlave.Size = new Size(360, 23);
            txtLlave.TabIndex = 2;
            // 
            // btnCheckIn
            // 
            btnCheckIn.BackColor = Color.FromArgb(22, 163, 74);
            btnCheckIn.Cursor = Cursors.Hand;
            btnCheckIn.FlatAppearance.BorderSize = 0;
            btnCheckIn.FlatStyle = FlatStyle.Flat;
            btnCheckIn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCheckIn.ForeColor = Color.White;
            btnCheckIn.Location = new Point(14, 90);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Size = new Size(360, 36);
            btnCheckIn.TabIndex = 3;
            btnCheckIn.Text = "Confirmar Check-In";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Click += btnCheckIn_Click;
            // 
            // cardOut
            // 
            cardOut.BackColor = Color.White;
            cardOut.BorderStyle = BorderStyle.FixedSingle;
            cardOut.Controls.Add(btnCheckOut);
            cardOut.Controls.Add(txtObsOut);
            cardOut.Controls.Add(lblObsOut);
            cardOut.Controls.Add(numAjustes);
            cardOut.Controls.Add(lblAjustes);
            cardOut.Controls.Add(chkInspeccion);
            cardOut.Controls.Add(lblTitOut);
            cardOut.Location = new Point(4, 388);
            cardOut.Name = "cardOut";
            cardOut.Size = new Size(392, 198);
            cardOut.TabIndex = 3;
            // 
            // lblTitOut
            // 
            lblTitOut.AutoSize = true;
            lblTitOut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitOut.Location = new Point(14, 12);
            lblTitOut.Name = "lblTitOut";
            lblTitOut.Size = new Size(210, 19);
            lblTitOut.TabIndex = 0;
            lblTitOut.Text = "3. Check-Out (Salida y Cierre)";
            // 
            // chkInspeccion
            // 
            chkInspeccion.AutoSize = true;
            chkInspeccion.Checked = true;
            chkInspeccion.CheckState = CheckState.Checked;
            chkInspeccion.Location = new Point(14, 42);
            chkInspeccion.Name = "chkInspeccion";
            chkInspeccion.Size = new Size(235, 19);
            chkInspeccion.TabIndex = 1;
            chkInspeccion.Text = "Inspección de habitación conforme";
            // 
            // lblAjustes
            // 
            lblAjustes.AutoSize = true;
            lblAjustes.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblAjustes.Location = new Point(14, 70);
            lblAjustes.Name = "lblAjustes";
            lblAjustes.Size = new Size(135, 15);
            lblAjustes.TabIndex = 2;
            lblAjustes.Text = "Ajustes autorizados ($)";
            // 
            // numAjustes
            // 
            numAjustes.DecimalPlaces = 2;
            numAjustes.Location = new Point(14, 88);
            numAjustes.Maximum = new decimal(new int[] { 50000, 0, 0, 0 });
            numAjustes.Minimum = new decimal(new int[] { 10000, 0, 0, -2147483648 });
            numAjustes.Name = "numAjustes";
            numAjustes.Size = new Size(150, 23);
            numAjustes.TabIndex = 3;
            // 
            // lblObsOut
            // 
            lblObsOut.AutoSize = true;
            lblObsOut.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblObsOut.Location = new Point(176, 70);
            lblObsOut.Name = "lblObsOut";
            lblObsOut.Size = new Size(140, 15);
            lblObsOut.TabIndex = 4;
            lblObsOut.Text = "Observaciones de salida";
            // 
            // txtObsOut
            // 
            txtObsOut.BorderStyle = BorderStyle.FixedSingle;
            txtObsOut.Location = new Point(176, 88);
            txtObsOut.Name = "txtObsOut";
            txtObsOut.Size = new Size(198, 23);
            txtObsOut.TabIndex = 5;
            // 
            // btnCheckOut
            // 
            btnCheckOut.BackColor = Color.FromArgb(217, 119, 6);
            btnCheckOut.Cursor = Cursors.Hand;
            btnCheckOut.FlatAppearance.BorderSize = 0;
            btnCheckOut.FlatStyle = FlatStyle.Flat;
            btnCheckOut.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCheckOut.ForeColor = Color.White;
            btnCheckOut.Location = new Point(14, 134);
            btnCheckOut.Name = "btnCheckOut";
            btnCheckOut.Size = new Size(360, 38);
            btnCheckOut.TabIndex = 6;
            btnCheckOut.Text = "Confirmar Check-Out";
            btnCheckOut.UseVisualStyleBackColor = false;
            btnCheckOut.Click += btnCheckOut_Click;
            // 
            // pnlLoading
            // 
            pnlLoading.BackColor = Color.FromArgb(241, 245, 249);
            pnlLoading.Controls.Add(pbLoading);
            pnlLoading.Controls.Add(lblLoading);
            pnlLoading.Dock = DockStyle.Fill;
            pnlLoading.Location = new Point(0, 0);
            pnlLoading.Name = "pnlLoading";
            pnlLoading.Size = new Size(960, 620);
            pnlLoading.TabIndex = 1;
            pnlLoading.Visible = false;
            // 
            // lblLoading
            // 
            lblLoading.Anchor = AnchorStyles.None;
            lblLoading.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLoading.ForeColor = Color.FromArgb(15, 23, 42);
            lblLoading.Location = new Point(280, 260);
            lblLoading.Name = "lblLoading";
            lblLoading.Size = new Size(400, 26);
            lblLoading.TabIndex = 0;
            lblLoading.Text = "Procesando operación...";
            lblLoading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pbLoading
            // 
            pbLoading.Anchor = AnchorStyles.None;
            pbLoading.Location = new Point(280, 296);
            pbLoading.MarqueeAnimationSpeed = 30;
            pbLoading.Name = "pbLoading";
            pbLoading.Size = new Size(400, 24);
            pbLoading.Style = ProgressBarStyle.Marquee;
            pbLoading.TabIndex = 1;
            // 
            // FrmCheckInOut
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(960, 620);
            Controls.Add(pnlSplit);
            Controls.Add(pnlLoading);
            Name = "FrmCheckInOut";
            Text = "Check-In, Check-Out y Pagos";
            Load += FrmCheckInOut_Load;
            pnlSplit.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            pnlRight.ResumeLayout(false);
            cardOut.ResumeLayout(false);
            cardOut.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAjustes).EndInit();
            cardIn.ResumeLayout(false);
            cardIn.PerformLayout();
            cardPago.ResumeLayout(false);
            cardPago.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMonto).EndInit();
            pnlLoading.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel pnlSplit = null!;
        private Panel pnlLeft = null!;
        private Panel pnlBuscar = null!;
        private TextBox txtBuscar = null!;
        private Button btnRefrescar = null!;
        private DataGridView dgvReservas = null!;
        private Panel pnlRight = null!;
        private Label lblSeleccion = null!;
        private Panel cardPago = null!;
        private Label lblTitPago = null!;
        private Label lblMonto = null!;
        private NumericUpDown numMonto = null!;
        private Label lblMetodo = null!;
        private ComboBox cboMetodoPago = null!;
        private Label lblReferencia = null!;
        private TextBox txtReferencia = null!;
        private Button btnRegistrarPago = null!;
        private Panel cardIn = null!;
        private Label lblTitIn = null!;
        private Label lblLlave = null!;
        private TextBox txtLlave = null!;
        private Button btnCheckIn = null!;
        private Panel cardOut = null!;
        private Label lblTitOut = null!;
        private CheckBox chkInspeccion = null!;
        private Label lblAjustes = null!;
        private NumericUpDown numAjustes = null!;
        private Label lblObsOut = null!;
        private TextBox txtObsOut = null!;
        private Button btnCheckOut = null!;
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
    }
}
