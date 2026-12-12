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
            cboEstadoFiltro = new ComboBox();
            lblTitLista = new Label();
            pnlRight = new Panel();
            tabOperaciones = new TabControl();
            tabPagos = new TabPage();
            dgvPagosReserva = new DataGridView();
            lblTitHistPagos = new Label();
            pnlFormPago = new Panel();
            btnRegistrarPago = new Button();
            txtReferencia = new TextBox();
            lblReferencia = new Label();
            cboMetodoPago = new ComboBox();
            lblMetodo = new Label();
            btnMontoSaldo = new Button();
            btnMontoAnticipo = new Button();
            numMonto = new NumericUpDown();
            lblMonto = new Label();
            tabCheckIn = new TabPage();
            pnlFormIn = new Panel();
            btnCheckIn = new Button();
            txtLlave = new TextBox();
            lblLlave = new Label();
            lblEstadoIn = new Label();
            lblTitIn = new Label();
            tabCheckOut = new TabPage();
            pnlFormOut = new Panel();
            btnCheckOut = new Button();
            txtObsOut = new TextBox();
            lblObsOut = new Label();
            numAjustes = new NumericUpDown();
            lblAjustes = new Label();
            chkInspeccion = new CheckBox();
            lblEstadoOut = new Label();
            lblTitOut = new Label();
            tabFactura = new TabPage();
            dgvDetalleFactura = new DataGridView();
            pnlFooterFactura = new Panel();
            btnVerComprobante = new Button();
            btnEmitirFactura = new Button();
            lblFacturaTotales = new Label();
            lblFacturaHeader = new Label();
            pnlResumenSel = new Panel();
            lblSiguientePaso = new Label();
            lblInfoHuesped = new Label();
            pnlPasos = new TableLayoutPanel();
            lblPaso1 = new Label();
            lblPaso2 = new Label();
            lblPaso3 = new Label();
            lblPaso4 = new Label();
            lblSeleccion = new Label();
            pnlLoading = new Panel();
            pbLoading = new ProgressBar();
            lblLoading = new Label();
            pnlSplit.SuspendLayout();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            pnlBuscar.SuspendLayout();
            pnlRight.SuspendLayout();
            tabOperaciones.SuspendLayout();
            tabPagos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPagosReserva).BeginInit();
            pnlFormPago.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMonto).BeginInit();
            tabCheckIn.SuspendLayout();
            pnlFormIn.SuspendLayout();
            tabCheckOut.SuspendLayout();
            pnlFormOut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAjustes).BeginInit();
            tabFactura.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleFactura).BeginInit();
            pnlFooterFactura.SuspendLayout();
            pnlResumenSel.SuspendLayout();
            pnlPasos.SuspendLayout();
            pnlLoading.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSplit
            // 
            pnlSplit.ColumnCount = 2;
            pnlSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            pnlSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            pnlSplit.Controls.Add(pnlLeft, 0, 0);
            pnlSplit.Controls.Add(pnlRight, 1, 0);
            pnlSplit.Dock = DockStyle.Fill;
            pnlSplit.Location = new Point(0, 0);
            pnlSplit.Name = "pnlSplit";
            pnlSplit.RowCount = 1;
            pnlSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlSplit.Size = new Size(980, 620);
            pnlSplit.TabIndex = 0;
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.White;
            pnlLeft.BorderStyle = BorderStyle.FixedSingle;
            pnlLeft.Controls.Add(dgvReservas);
            pnlLeft.Controls.Add(pnlBuscar);
            pnlLeft.Controls.Add(lblTitLista);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Margin = new Padding(0, 0, 10, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(12);
            pnlLeft.Size = new Size(460, 620);
            pnlLeft.TabIndex = 0;
            // 
            // lblTitLista
            // 
            lblTitLista.Dock = DockStyle.Top;
            lblTitLista.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTitLista.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitLista.Location = new Point(12, 12);
            lblTitLista.Name = "lblTitLista";
            lblTitLista.Size = new Size(434, 26);
            lblTitLista.TabIndex = 0;
            lblTitLista.Text = "Reservaciones (selecciona una para operar)";
            // 
            // pnlBuscar
            // 
            pnlBuscar.Controls.Add(btnRefrescar);
            pnlBuscar.Controls.Add(txtBuscar);
            pnlBuscar.Controls.Add(cboEstadoFiltro);
            pnlBuscar.Dock = DockStyle.Top;
            pnlBuscar.Location = new Point(12, 38);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Size = new Size(434, 72);
            pnlBuscar.TabIndex = 1;
            // 
            // cboEstadoFiltro
            // 
            cboEstadoFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstadoFiltro.Items.AddRange(new object[] { "Activas (Operación)", "Todas", "Pendiente Pago", "Confirmada", "EnCurso", "Completada", "Cancelada" });
            cboEstadoFiltro.Location = new Point(0, 6);
            cboEstadoFiltro.Name = "cboEstadoFiltro";
            cboEstadoFiltro.Size = new Size(210, 23);
            cboEstadoFiltro.TabIndex = 0;
            cboEstadoFiltro.SelectedIndexChanged += cboEstadoFiltro_SelectedIndexChanged;
            // 
            // btnRefrescar
            // 
            btnRefrescar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefrescar.BackColor = Color.White;
            btnRefrescar.Cursor = Cursors.Hand;
            btnRefrescar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefrescar.FlatStyle = FlatStyle.Flat;
            btnRefrescar.Location = new Point(324, 3);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(110, 30);
            btnRefrescar.TabIndex = 1;
            btnRefrescar.Text = "↻ Actualizar";
            btnRefrescar.UseVisualStyleBackColor = false;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // txtBuscar
            // 
            txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Location = new Point(0, 38);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Buscar por código, huésped, habitación o estado...";
            txtBuscar.Size = new Size(434, 23);
            txtBuscar.TabIndex = 2;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // dgvReservas
            // 
            dgvReservas.AllowUserToAddRows = false;
            dgvReservas.AllowUserToDeleteRows = false;
            dgvReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservas.BackgroundColor = Color.White;
            dgvReservas.BorderStyle = BorderStyle.None;
            dgvReservas.Dock = DockStyle.Fill;
            dgvReservas.Location = new Point(12, 110);
            dgvReservas.MultiSelect = false;
            dgvReservas.Name = "dgvReservas";
            dgvReservas.ReadOnly = true;
            dgvReservas.RowHeadersVisible = false;
            dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservas.Size = new Size(434, 496);
            dgvReservas.TabIndex = 2;
            dgvReservas.CellFormatting += dgvReservas_CellFormatting;
            dgvReservas.SelectionChanged += dgvReservas_SelectionChanged;
            // 
            // pnlRight
            // 
            pnlRight.Controls.Add(tabOperaciones);
            pnlRight.Controls.Add(pnlResumenSel);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(470, 0);
            pnlRight.Margin = new Padding(0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(510, 620);
            pnlRight.TabIndex = 1;
            // 
            // pnlResumenSel
            // 
            pnlResumenSel.BackColor = Color.White;
            pnlResumenSel.BorderStyle = BorderStyle.FixedSingle;
            pnlResumenSel.Controls.Add(lblSiguientePaso);
            pnlResumenSel.Controls.Add(lblInfoHuesped);
            pnlResumenSel.Controls.Add(pnlPasos);
            pnlResumenSel.Controls.Add(lblSeleccion);
            pnlResumenSel.Dock = DockStyle.Top;
            pnlResumenSel.Location = new Point(0, 0);
            pnlResumenSel.Name = "pnlResumenSel";
            pnlResumenSel.Padding = new Padding(12);
            pnlResumenSel.Size = new Size(510, 174);
            pnlResumenSel.TabIndex = 0;
            // 
            // lblSeleccion
            // 
            lblSeleccion.Dock = DockStyle.Top;
            lblSeleccion.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSeleccion.ForeColor = Color.FromArgb(15, 23, 42);
            lblSeleccion.Location = new Point(12, 12);
            lblSeleccion.Name = "lblSeleccion";
            lblSeleccion.Size = new Size(484, 24);
            lblSeleccion.TabIndex = 0;
            lblSeleccion.Text = "Selecciona una reservación para operar";
            // 
            // pnlPasos
            // 
            pnlPasos.ColumnCount = 4;
            pnlPasos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlPasos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlPasos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlPasos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlPasos.Controls.Add(lblPaso1, 0, 0);
            pnlPasos.Controls.Add(lblPaso2, 1, 0);
            pnlPasos.Controls.Add(lblPaso3, 2, 0);
            pnlPasos.Controls.Add(lblPaso4, 3, 0);
            pnlPasos.Dock = DockStyle.Top;
            pnlPasos.Location = new Point(12, 36);
            pnlPasos.Name = "pnlPasos";
            pnlPasos.Padding = new Padding(0, 4, 0, 4);
            pnlPasos.RowCount = 1;
            pnlPasos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlPasos.Size = new Size(484, 34);
            pnlPasos.TabIndex = 1;
            // 
            // lblPaso1
            // 
            lblPaso1.BackColor = Color.FromArgb(241, 245, 249);
            lblPaso1.Dock = DockStyle.Fill;
            lblPaso1.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPaso1.ForeColor = Color.FromArgb(148, 163, 184);
            lblPaso1.Location = new Point(2, 6);
            lblPaso1.Margin = new Padding(2);
            lblPaso1.Name = "lblPaso1";
            lblPaso1.Size = new Size(117, 22);
            lblPaso1.TabIndex = 0;
            lblPaso1.Text = "1. Pendiente Pago";
            lblPaso1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPaso2
            // 
            lblPaso2.BackColor = Color.FromArgb(241, 245, 249);
            lblPaso2.Dock = DockStyle.Fill;
            lblPaso2.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPaso2.ForeColor = Color.FromArgb(148, 163, 184);
            lblPaso2.Location = new Point(123, 6);
            lblPaso2.Margin = new Padding(2);
            lblPaso2.Name = "lblPaso2";
            lblPaso2.Size = new Size(117, 22);
            lblPaso2.TabIndex = 1;
            lblPaso2.Text = "2. Confirmada";
            lblPaso2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPaso3
            // 
            lblPaso3.BackColor = Color.FromArgb(241, 245, 249);
            lblPaso3.Dock = DockStyle.Fill;
            lblPaso3.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPaso3.ForeColor = Color.FromArgb(148, 163, 184);
            lblPaso3.Location = new Point(244, 6);
            lblPaso3.Margin = new Padding(2);
            lblPaso3.Name = "lblPaso3";
            lblPaso3.Size = new Size(117, 22);
            lblPaso3.TabIndex = 2;
            lblPaso3.Text = "3. En Curso";
            lblPaso3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPaso4
            // 
            lblPaso4.BackColor = Color.FromArgb(241, 245, 249);
            lblPaso4.Dock = DockStyle.Fill;
            lblPaso4.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPaso4.ForeColor = Color.FromArgb(148, 163, 184);
            lblPaso4.Location = new Point(365, 6);
            lblPaso4.Margin = new Padding(2);
            lblPaso4.Name = "lblPaso4";
            lblPaso4.Size = new Size(117, 22);
            lblPaso4.TabIndex = 3;
            lblPaso4.Text = "4. Completada";
            lblPaso4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblInfoHuesped
            // 
            lblInfoHuesped.Dock = DockStyle.Top;
            lblInfoHuesped.Font = new Font("Segoe UI", 9F);
            lblInfoHuesped.ForeColor = Color.FromArgb(51, 65, 85);
            lblInfoHuesped.Location = new Point(12, 70);
            lblInfoHuesped.Name = "lblInfoHuesped";
            lblInfoHuesped.Padding = new Padding(0, 4, 0, 2);
            lblInfoHuesped.Size = new Size(484, 52);
            lblInfoHuesped.TabIndex = 2;
            lblInfoHuesped.Text = "Haz clic en una fila de la izquierda para ver los detalles de estadía, pagos y facturación.";
            // 
            // lblSiguientePaso
            // 
            lblSiguientePaso.BackColor = Color.FromArgb(239, 246, 255);
            lblSiguientePaso.Dock = DockStyle.Fill;
            lblSiguientePaso.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSiguientePaso.ForeColor = Color.FromArgb(29, 78, 216);
            lblSiguientePaso.Location = new Point(12, 122);
            lblSiguientePaso.Name = "lblSiguientePaso";
            lblSiguientePaso.Padding = new Padding(8, 0, 8, 0);
            lblSiguientePaso.Size = new Size(484, 38);
            lblSiguientePaso.TabIndex = 3;
            lblSiguientePaso.Text = "Guía: Selecciona una reservación para ver el siguiente paso recomendado.";
            lblSiguientePaso.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabOperaciones
            // 
            tabOperaciones.Controls.Add(tabPagos);
            tabOperaciones.Controls.Add(tabCheckIn);
            tabOperaciones.Controls.Add(tabCheckOut);
            tabOperaciones.Controls.Add(tabFactura);
            tabOperaciones.Dock = DockStyle.Fill;
            tabOperaciones.Font = new Font("Segoe UI", 9.5F);
            tabOperaciones.Location = new Point(0, 174);
            tabOperaciones.Name = "tabOperaciones";
            tabOperaciones.Padding = new Point(10, 4);
            tabOperaciones.SelectedIndex = 0;
            tabOperaciones.Size = new Size(510, 446);
            tabOperaciones.TabIndex = 1;
            // 
            // tabPagos
            // 
            tabPagos.BackColor = Color.White;
            tabPagos.Controls.Add(dgvPagosReserva);
            tabPagos.Controls.Add(lblTitHistPagos);
            tabPagos.Controls.Add(pnlFormPago);
            tabPagos.Location = new Point(4, 26);
            tabPagos.Name = "tabPagos";
            tabPagos.Padding = new Padding(12);
            tabPagos.Size = new Size(502, 416);
            tabPagos.TabIndex = 0;
            tabPagos.Text = "1. Pagos";
            // 
            // pnlFormPago
            // 
            pnlFormPago.Controls.Add(btnRegistrarPago);
            pnlFormPago.Controls.Add(txtReferencia);
            pnlFormPago.Controls.Add(lblReferencia);
            pnlFormPago.Controls.Add(cboMetodoPago);
            pnlFormPago.Controls.Add(lblMetodo);
            pnlFormPago.Controls.Add(btnMontoSaldo);
            pnlFormPago.Controls.Add(btnMontoAnticipo);
            pnlFormPago.Controls.Add(numMonto);
            pnlFormPago.Controls.Add(lblMonto);
            pnlFormPago.Dock = DockStyle.Top;
            pnlFormPago.Location = new Point(12, 12);
            pnlFormPago.Name = "pnlFormPago";
            pnlFormPago.Size = new Size(478, 198);
            pnlFormPago.TabIndex = 0;
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblMonto.Location = new Point(0, 4);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(64, 15);
            lblMonto.TabIndex = 0;
            lblMonto.Text = "Monto (₡)";
            // 
            // numMonto
            // 
            numMonto.DecimalPlaces = 2;
            numMonto.Location = new Point(0, 22);
            numMonto.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numMonto.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            numMonto.Name = "numMonto";
            numMonto.Size = new Size(140, 24);
            numMonto.TabIndex = 1;
            numMonto.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // btnMontoAnticipo
            // 
            btnMontoAnticipo.BackColor = Color.FromArgb(248, 250, 252);
            btnMontoAnticipo.Cursor = Cursors.Hand;
            btnMontoAnticipo.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnMontoAnticipo.FlatStyle = FlatStyle.Flat;
            btnMontoAnticipo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnMontoAnticipo.ForeColor = Color.FromArgb(30, 41, 59);
            btnMontoAnticipo.Location = new Point(148, 21);
            btnMontoAnticipo.Name = "btnMontoAnticipo";
            btnMontoAnticipo.Size = new Size(116, 26);
            btnMontoAnticipo.TabIndex = 2;
            btnMontoAnticipo.Text = "Usar Anticipo";
            btnMontoAnticipo.UseVisualStyleBackColor = false;
            btnMontoAnticipo.Click += btnMontoAnticipo_Click;
            // 
            // btnMontoSaldo
            // 
            btnMontoSaldo.BackColor = Color.FromArgb(239, 246, 255);
            btnMontoSaldo.Cursor = Cursors.Hand;
            btnMontoSaldo.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnMontoSaldo.FlatStyle = FlatStyle.Flat;
            btnMontoSaldo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnMontoSaldo.ForeColor = Color.FromArgb(29, 78, 216);
            btnMontoSaldo.Location = new Point(270, 21);
            btnMontoSaldo.Name = "btnMontoSaldo";
            btnMontoSaldo.Size = new Size(124, 26);
            btnMontoSaldo.TabIndex = 3;
            btnMontoSaldo.Text = "Usar Saldo Total";
            btnMontoSaldo.UseVisualStyleBackColor = false;
            btnMontoSaldo.Click += btnMontoSaldo_Click;
            // 
            // lblMetodo
            // 
            lblMetodo.AutoSize = true;
            lblMetodo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblMetodo.Location = new Point(0, 56);
            lblMetodo.Name = "lblMetodo";
            lblMetodo.Size = new Size(102, 15);
            lblMetodo.TabIndex = 4;
            lblMetodo.Text = "Método de pago";
            // 
            // cboMetodoPago
            // 
            cboMetodoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMetodoPago.Items.AddRange(new object[] { "Tarjeta de Crédito/Débito", "Efectivo", "Transferencia Bancaria", "SINPE Móvil" });
            cboMetodoPago.Location = new Point(0, 74);
            cboMetodoPago.Name = "cboMetodoPago";
            cboMetodoPago.Size = new Size(210, 24);
            cboMetodoPago.TabIndex = 5;
            // 
            // lblReferencia
            // 
            lblReferencia.AutoSize = true;
            lblReferencia.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblReferencia.Location = new Point(222, 56);
            lblReferencia.Name = "lblReferencia";
            lblReferencia.Size = new Size(154, 15);
            lblReferencia.TabIndex = 6;
            lblReferencia.Text = "Referencia (opcional)";
            // 
            // txtReferencia
            // 
            txtReferencia.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtReferencia.BorderStyle = BorderStyle.FixedSingle;
            txtReferencia.Location = new Point(222, 74);
            txtReferencia.MaxLength = 100;
            txtReferencia.Name = "txtReferencia";
            txtReferencia.PlaceholderText = "Ej. Aut. 784512 o recibo";
            txtReferencia.Size = new Size(254, 24);
            txtReferencia.TabIndex = 7;
            // 
            // btnRegistrarPago
            // 
            btnRegistrarPago.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnRegistrarPago.BackColor = Color.FromArgb(37, 99, 235);
            btnRegistrarPago.Cursor = Cursors.Hand;
            btnRegistrarPago.FlatAppearance.BorderSize = 0;
            btnRegistrarPago.FlatStyle = FlatStyle.Flat;
            btnRegistrarPago.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRegistrarPago.ForeColor = Color.White;
            btnRegistrarPago.Location = new Point(0, 114);
            btnRegistrarPago.Name = "btnRegistrarPago";
            btnRegistrarPago.Size = new Size(476, 38);
            btnRegistrarPago.TabIndex = 8;
            btnRegistrarPago.Text = "Registrar Pago";
            btnRegistrarPago.UseVisualStyleBackColor = false;
            btnRegistrarPago.Click += btnRegistrarPago_Click;
            // 
            // lblTitHistPagos
            // 
            lblTitHistPagos.Dock = DockStyle.Top;
            lblTitHistPagos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitHistPagos.ForeColor = Color.FromArgb(51, 65, 85);
            lblTitHistPagos.Location = new Point(12, 210);
            lblTitHistPagos.Name = "lblTitHistPagos";
            lblTitHistPagos.Size = new Size(478, 24);
            lblTitHistPagos.TabIndex = 1;
            lblTitHistPagos.Text = "Pagos registrados en esta reservación";
            // 
            // dgvPagosReserva
            // 
            dgvPagosReserva.AllowUserToAddRows = false;
            dgvPagosReserva.AllowUserToDeleteRows = false;
            dgvPagosReserva.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPagosReserva.BackgroundColor = Color.White;
            dgvPagosReserva.BorderStyle = BorderStyle.FixedSingle;
            dgvPagosReserva.Dock = DockStyle.Fill;
            dgvPagosReserva.Location = new Point(12, 234);
            dgvPagosReserva.Name = "dgvPagosReserva";
            dgvPagosReserva.ReadOnly = true;
            dgvPagosReserva.RowHeadersVisible = false;
            dgvPagosReserva.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPagosReserva.Size = new Size(478, 170);
            dgvPagosReserva.TabIndex = 2;
            // 
            // tabCheckIn
            // 
            tabCheckIn.BackColor = Color.White;
            tabCheckIn.Controls.Add(pnlFormIn);
            tabCheckIn.Location = new Point(4, 26);
            tabCheckIn.Name = "tabCheckIn";
            tabCheckIn.Padding = new Padding(16);
            tabCheckIn.Size = new Size(502, 416);
            tabCheckIn.TabIndex = 1;
            tabCheckIn.Text = "2. Check-In";
            // 
            // pnlFormIn
            // 
            pnlFormIn.Controls.Add(btnCheckIn);
            pnlFormIn.Controls.Add(txtLlave);
            pnlFormIn.Controls.Add(lblLlave);
            pnlFormIn.Controls.Add(lblEstadoIn);
            pnlFormIn.Controls.Add(lblTitIn);
            pnlFormIn.Dock = DockStyle.Fill;
            pnlFormIn.Location = new Point(16, 16);
            pnlFormIn.Name = "pnlFormIn";
            pnlFormIn.Size = new Size(470, 384);
            pnlFormIn.TabIndex = 0;
            // 
            // lblTitIn
            // 
            lblTitIn.AutoSize = true;
            lblTitIn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitIn.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitIn.Location = new Point(0, 4);
            lblTitIn.Name = "lblTitIn";
            lblTitIn.Size = new Size(216, 20);
            lblTitIn.TabIndex = 0;
            lblTitIn.Text = "Ingreso del Huésped (Check-In)";
            // 
            // lblEstadoIn
            // 
            lblEstadoIn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblEstadoIn.BackColor = Color.FromArgb(248, 250, 252);
            lblEstadoIn.BorderStyle = BorderStyle.FixedSingle;
            lblEstadoIn.Font = new Font("Segoe UI", 9F);
            lblEstadoIn.ForeColor = Color.FromArgb(51, 65, 85);
            lblEstadoIn.Location = new Point(0, 36);
            lblEstadoIn.Name = "lblEstadoIn";
            lblEstadoIn.Padding = new Padding(10);
            lblEstadoIn.Size = new Size(470, 68);
            lblEstadoIn.TabIndex = 1;
            lblEstadoIn.Text = "Selecciona una reservación confirmada para registrar el ingreso del huésped y entregar la llave.";
            // 
            // lblLlave
            // 
            lblLlave.AutoSize = true;
            lblLlave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLlave.Location = new Point(0, 122);
            lblLlave.Name = "lblLlave";
            lblLlave.Size = new Size(232, 15);
            lblLlave.TabIndex = 2;
            lblLlave.Text = "Código de llave magnética (opcional)";
            // 
            // txtLlave
            // 
            txtLlave.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtLlave.BorderStyle = BorderStyle.FixedSingle;
            txtLlave.Location = new Point(0, 144);
            txtLlave.MaxLength = 50;
            txtLlave.Name = "txtLlave";
            txtLlave.PlaceholderText = "Si queda vacío, el sistema genera el código automáticamente";
            txtLlave.Size = new Size(470, 24);
            txtLlave.TabIndex = 3;
            // 
            // btnCheckIn
            // 
            btnCheckIn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnCheckIn.BackColor = Color.FromArgb(22, 163, 74);
            btnCheckIn.Cursor = Cursors.Hand;
            btnCheckIn.FlatAppearance.BorderSize = 0;
            btnCheckIn.FlatStyle = FlatStyle.Flat;
            btnCheckIn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCheckIn.ForeColor = Color.White;
            btnCheckIn.Location = new Point(0, 186);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Size = new Size(470, 42);
            btnCheckIn.TabIndex = 4;
            btnCheckIn.Text = "✓ Confirmar Check-In";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Click += btnCheckIn_Click;
            // 
            // tabCheckOut
            // 
            tabCheckOut.BackColor = Color.White;
            tabCheckOut.Controls.Add(pnlFormOut);
            tabCheckOut.Location = new Point(4, 26);
            tabCheckOut.Name = "tabCheckOut";
            tabCheckOut.Padding = new Padding(16);
            tabCheckOut.Size = new Size(502, 416);
            tabCheckOut.TabIndex = 2;
            tabCheckOut.Text = "3. Check-Out";
            // 
            // pnlFormOut
            // 
            pnlFormOut.Controls.Add(btnCheckOut);
            pnlFormOut.Controls.Add(txtObsOut);
            pnlFormOut.Controls.Add(lblObsOut);
            pnlFormOut.Controls.Add(numAjustes);
            pnlFormOut.Controls.Add(lblAjustes);
            pnlFormOut.Controls.Add(chkInspeccion);
            pnlFormOut.Controls.Add(lblEstadoOut);
            pnlFormOut.Controls.Add(lblTitOut);
            pnlFormOut.Dock = DockStyle.Fill;
            pnlFormOut.Location = new Point(16, 16);
            pnlFormOut.Name = "pnlFormOut";
            pnlFormOut.Size = new Size(470, 384);
            pnlFormOut.TabIndex = 0;
            // 
            // lblTitOut
            // 
            lblTitOut.AutoSize = true;
            lblTitOut.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitOut.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitOut.Location = new Point(0, 4);
            lblTitOut.Name = "lblTitOut";
            lblTitOut.Size = new Size(236, 20);
            lblTitOut.TabIndex = 0;
            lblTitOut.Text = "Salida y Cierre de Estadía (Check-Out)";
            // 
            // lblEstadoOut
            // 
            lblEstadoOut.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblEstadoOut.BackColor = Color.FromArgb(248, 250, 252);
            lblEstadoOut.BorderStyle = BorderStyle.FixedSingle;
            lblEstadoOut.Font = new Font("Segoe UI", 9F);
            lblEstadoOut.ForeColor = Color.FromArgb(51, 65, 85);
            lblEstadoOut.Location = new Point(0, 34);
            lblEstadoOut.Name = "lblEstadoOut";
            lblEstadoOut.Padding = new Padding(10);
            lblEstadoOut.Size = new Size(470, 68);
            lblEstadoOut.TabIndex = 1;
            lblEstadoOut.Text = "Selecciona una reservación en curso para registrar la inspección y cerrar la estadía.";
            // 
            // chkInspeccion
            // 
            chkInspeccion.AutoSize = true;
            chkInspeccion.Checked = true;
            chkInspeccion.CheckState = CheckState.Checked;
            chkInspeccion.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkInspeccion.Location = new Point(0, 116);
            chkInspeccion.Name = "chkInspeccion";
            chkInspeccion.Size = new Size(254, 21);
            chkInspeccion.TabIndex = 2;
            chkInspeccion.Text = "Inspección de habitación conforme";
            // 
            // lblAjustes
            // 
            lblAjustes.AutoSize = true;
            lblAjustes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAjustes.Location = new Point(0, 148);
            lblAjustes.Name = "lblAjustes";
            lblAjustes.Size = new Size(218, 15);
            lblAjustes.TabIndex = 3;
            lblAjustes.Text = "Ajustes / cargos extra autorizados (₡)";
            // 
            // numAjustes
            // 
            numAjustes.DecimalPlaces = 2;
            numAjustes.Location = new Point(0, 168);
            numAjustes.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numAjustes.Minimum = new decimal(new int[] { 10000000, 0, 0, -2147483648 });
            numAjustes.Name = "numAjustes";
            numAjustes.Size = new Size(170, 24);
            numAjustes.TabIndex = 4;
            // 
            // lblObsOut
            // 
            lblObsOut.AutoSize = true;
            lblObsOut.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblObsOut.Location = new Point(0, 204);
            lblObsOut.Name = "lblObsOut";
            lblObsOut.Size = new Size(156, 15);
            lblObsOut.TabIndex = 5;
            lblObsOut.Text = "Observaciones de salida";
            // 
            // txtObsOut
            // 
            txtObsOut.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtObsOut.BorderStyle = BorderStyle.FixedSingle;
            txtObsOut.Location = new Point(0, 224);
            txtObsOut.MaxLength = 300;
            txtObsOut.Multiline = true;
            txtObsOut.Name = "txtObsOut";
            txtObsOut.Size = new Size(470, 52);
            txtObsOut.TabIndex = 6;
            // 
            // btnCheckOut
            // 
            btnCheckOut.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnCheckOut.BackColor = Color.FromArgb(217, 119, 6);
            btnCheckOut.Cursor = Cursors.Hand;
            btnCheckOut.FlatAppearance.BorderSize = 0;
            btnCheckOut.FlatStyle = FlatStyle.Flat;
            btnCheckOut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCheckOut.ForeColor = Color.White;
            btnCheckOut.Location = new Point(0, 290);
            btnCheckOut.Name = "btnCheckOut";
            btnCheckOut.Size = new Size(470, 42);
            btnCheckOut.TabIndex = 7;
            btnCheckOut.Text = "✓ Confirmar Check-Out y Enviar a Limpieza";
            btnCheckOut.UseVisualStyleBackColor = false;
            btnCheckOut.Click += btnCheckOut_Click;
            // 
            // tabFactura
            // 
            tabFactura.BackColor = Color.White;
            tabFactura.Controls.Add(dgvDetalleFactura);
            tabFactura.Controls.Add(pnlFooterFactura);
            tabFactura.Controls.Add(lblFacturaHeader);
            tabFactura.Location = new Point(4, 26);
            tabFactura.Name = "tabFactura";
            tabFactura.Padding = new Padding(12);
            tabFactura.Size = new Size(502, 416);
            tabFactura.TabIndex = 3;
            tabFactura.Text = "4. Facturación";
            // 
            // lblFacturaHeader
            // 
            lblFacturaHeader.BackColor = Color.FromArgb(248, 250, 252);
            lblFacturaHeader.BorderStyle = BorderStyle.FixedSingle;
            lblFacturaHeader.Dock = DockStyle.Top;
            lblFacturaHeader.Font = new Font("Segoe UI", 8.5F);
            lblFacturaHeader.ForeColor = Color.FromArgb(30, 41, 59);
            lblFacturaHeader.Location = new Point(12, 12);
            lblFacturaHeader.Name = "lblFacturaHeader";
            lblFacturaHeader.Padding = new Padding(10, 6, 10, 6);
            lblFacturaHeader.Size = new Size(478, 76);
            lblFacturaHeader.TabIndex = 0;
            lblFacturaHeader.Text = "Selecciona una reservación para ver o emitir la factura detallada.";
            // 
            // pnlFooterFactura
            // 
            pnlFooterFactura.BackColor = Color.FromArgb(248, 250, 252);
            pnlFooterFactura.BorderStyle = BorderStyle.FixedSingle;
            pnlFooterFactura.Controls.Add(btnVerComprobante);
            pnlFooterFactura.Controls.Add(btnEmitirFactura);
            pnlFooterFactura.Controls.Add(lblFacturaTotales);
            pnlFooterFactura.Dock = DockStyle.Bottom;
            pnlFooterFactura.Location = new Point(12, 286);
            pnlFooterFactura.Name = "pnlFooterFactura";
            pnlFooterFactura.Padding = new Padding(10, 8, 10, 8);
            pnlFooterFactura.Size = new Size(478, 118);
            pnlFooterFactura.TabIndex = 2;
            // 
            // lblFacturaTotales
            // 
            lblFacturaTotales.Dock = DockStyle.Top;
            lblFacturaTotales.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblFacturaTotales.ForeColor = Color.FromArgb(15, 23, 42);
            lblFacturaTotales.Location = new Point(10, 8);
            lblFacturaTotales.Name = "lblFacturaTotales";
            lblFacturaTotales.Size = new Size(456, 56);
            lblFacturaTotales.TabIndex = 0;
            lblFacturaTotales.Text = "Total: ₡0.00";
            // 
            // btnEmitirFactura
            // 
            btnEmitirFactura.BackColor = Color.FromArgb(22, 163, 74);
            btnEmitirFactura.Cursor = Cursors.Hand;
            btnEmitirFactura.FlatAppearance.BorderSize = 0;
            btnEmitirFactura.FlatStyle = FlatStyle.Flat;
            btnEmitirFactura.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEmitirFactura.ForeColor = Color.White;
            btnEmitirFactura.Location = new Point(10, 72);
            btnEmitirFactura.Name = "btnEmitirFactura";
            btnEmitirFactura.Size = new Size(220, 34);
            btnEmitirFactura.TabIndex = 1;
            btnEmitirFactura.Text = "✓ Emitir Factura Detallada";
            btnEmitirFactura.UseVisualStyleBackColor = false;
            btnEmitirFactura.Click += btnEmitirFactura_Click;
            // 
            // btnVerComprobante
            // 
            btnVerComprobante.BackColor = Color.White;
            btnVerComprobante.Cursor = Cursors.Hand;
            btnVerComprobante.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnVerComprobante.FlatStyle = FlatStyle.Flat;
            btnVerComprobante.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVerComprobante.ForeColor = Color.FromArgb(30, 41, 59);
            btnVerComprobante.Location = new Point(240, 72);
            btnVerComprobante.Name = "btnVerComprobante";
            btnVerComprobante.Size = new Size(224, 34);
            btnVerComprobante.TabIndex = 2;
            btnVerComprobante.Text = "Ver / Copiar Comprobante";
            btnVerComprobante.UseVisualStyleBackColor = false;
            btnVerComprobante.Click += btnVerComprobante_Click;
            // 
            // dgvDetalleFactura
            // 
            dgvDetalleFactura.AllowUserToAddRows = false;
            dgvDetalleFactura.AllowUserToDeleteRows = false;
            dgvDetalleFactura.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalleFactura.BackgroundColor = Color.White;
            dgvDetalleFactura.BorderStyle = BorderStyle.FixedSingle;
            dgvDetalleFactura.Dock = DockStyle.Fill;
            dgvDetalleFactura.Location = new Point(12, 88);
            dgvDetalleFactura.Name = "dgvDetalleFactura";
            dgvDetalleFactura.ReadOnly = true;
            dgvDetalleFactura.RowHeadersVisible = false;
            dgvDetalleFactura.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalleFactura.Size = new Size(478, 198);
            dgvDetalleFactura.TabIndex = 1;
            // 
            // pnlLoading
            // 
            pnlLoading.BackColor = Color.FromArgb(241, 245, 249);
            pnlLoading.Controls.Add(pbLoading);
            pnlLoading.Controls.Add(lblLoading);
            pnlLoading.Dock = DockStyle.Fill;
            pnlLoading.Location = new Point(0, 0);
            pnlLoading.Name = "pnlLoading";
            pnlLoading.Size = new Size(980, 620);
            pnlLoading.TabIndex = 1;
            pnlLoading.Visible = false;
            // 
            // lblLoading
            // 
            lblLoading.Anchor = AnchorStyles.None;
            lblLoading.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLoading.ForeColor = Color.FromArgb(15, 23, 42);
            lblLoading.Location = new Point(290, 260);
            lblLoading.Name = "lblLoading";
            lblLoading.Size = new Size(400, 26);
            lblLoading.TabIndex = 0;
            lblLoading.Text = "Procesando operación...";
            lblLoading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pbLoading
            // 
            pbLoading.Anchor = AnchorStyles.None;
            pbLoading.Location = new Point(290, 296);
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
            ClientSize = new Size(980, 620);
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
            tabOperaciones.ResumeLayout(false);
            tabPagos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPagosReserva).EndInit();
            pnlFormPago.ResumeLayout(false);
            pnlFormPago.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMonto).EndInit();
            tabCheckIn.ResumeLayout(false);
            pnlFormIn.ResumeLayout(false);
            pnlFormIn.PerformLayout();
            tabCheckOut.ResumeLayout(false);
            pnlFormOut.ResumeLayout(false);
            pnlFormOut.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAjustes).EndInit();
            tabFactura.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDetalleFactura).EndInit();
            pnlFooterFactura.ResumeLayout(false);
            pnlResumenSel.ResumeLayout(false);
            pnlPasos.ResumeLayout(false);
            pnlLoading.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel pnlSplit = null!;
        private Panel pnlLeft = null!;
        private Label lblTitLista = null!;
        private Panel pnlBuscar = null!;
        private ComboBox cboEstadoFiltro = null!;
        private Button btnRefrescar = null!;
        private TextBox txtBuscar = null!;
        private DataGridView dgvReservas = null!;
        private Panel pnlRight = null!;
        private Panel pnlResumenSel = null!;
        private Label lblSeleccion = null!;
        private TableLayoutPanel pnlPasos = null!;
        private Label lblPaso1 = null!;
        private Label lblPaso2 = null!;
        private Label lblPaso3 = null!;
        private Label lblPaso4 = null!;
        private Label lblInfoHuesped = null!;
        private Label lblSiguientePaso = null!;
        private TabControl tabOperaciones = null!;
        private TabPage tabPagos = null!;
        private Panel pnlFormPago = null!;
        private Label lblMonto = null!;
        private NumericUpDown numMonto = null!;
        private Button btnMontoAnticipo = null!;
        private Button btnMontoSaldo = null!;
        private Label lblMetodo = null!;
        private ComboBox cboMetodoPago = null!;
        private Label lblReferencia = null!;
        private TextBox txtReferencia = null!;
        private Button btnRegistrarPago = null!;
        private Label lblTitHistPagos = null!;
        private DataGridView dgvPagosReserva = null!;
        private TabPage tabCheckIn = null!;
        private Panel pnlFormIn = null!;
        private Label lblTitIn = null!;
        private Label lblEstadoIn = null!;
        private Label lblLlave = null!;
        private TextBox txtLlave = null!;
        private Button btnCheckIn = null!;
        private TabPage tabCheckOut = null!;
        private Panel pnlFormOut = null!;
        private Label lblTitOut = null!;
        private Label lblEstadoOut = null!;
        private CheckBox chkInspeccion = null!;
        private Label lblAjustes = null!;
        private NumericUpDown numAjustes = null!;
        private Label lblObsOut = null!;
        private TextBox txtObsOut = null!;
        private Button btnCheckOut = null!;
        private TabPage tabFactura = null!;
        private Label lblFacturaHeader = null!;
        private DataGridView dgvDetalleFactura = null!;
        private Panel pnlFooterFactura = null!;
        private Label lblFacturaTotales = null!;
        private Button btnEmitirFactura = null!;
        private Button btnVerComprobante = null!;
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
    }
}
