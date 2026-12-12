namespace Hotel.Interfaz.Formularios
{
    partial class FrmNuevaReservacion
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
            tabControl = new TabControl();
            tabNueva = new TabPage();
            pnlSplitNueva = new TableLayoutPanel();
            pnlDisp = new Panel();
            flowDisponibles = new FlowLayoutPanel();
            lblPaso1 = new Label();
            pnlCotizacion = new Panel();
            btnConfirmar = new Button();
            lblResumenCotizacion = new Label();
            txtObservaciones = new TextBox();
            lblObs = new Label();
            lblAmenidadesSel = new Label();
            cboCliente = new ComboBox();
            lblCliente = new Label();
            lblPaso2 = new Label();
            pnlFiltros = new Panel();
            chkSoloJacuzzi = new CheckBox();
            chkSoloVistaMar = new CheckBox();
            btnBuscarDisp = new Button();
            cboTipoFiltro = new ComboBox();
            lblTipoFiltro = new Label();
            numNinos = new NumericUpDown();
            lblNinos = new Label();
            numAdultos = new NumericUpDown();
            lblAdultos = new Label();
            dtpSalida = new DateTimePicker();
            lblSalida = new Label();
            dtpEntrada = new DateTimePicker();
            lblEntrada = new Label();
            tabLista = new TabPage();
            pnlLista = new Panel();
            dgvReservas = new DataGridView();
            lblDetalleReservaSel = new Label();
            pnlTopLista = new Panel();
            btnPagarAnticipo = new Button();
            btnCancelarReserva = new Button();
            btnRefrescarLista = new Button();
            pnlLoading = new Panel();
            pbLoading = new ProgressBar();
            lblLoading = new Label();
            tabControl.SuspendLayout();
            tabNueva.SuspendLayout();
            pnlSplitNueva.SuspendLayout();
            pnlDisp.SuspendLayout();
            pnlCotizacion.SuspendLayout();
            pnlFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numNinos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos).BeginInit();
            tabLista.SuspendLayout();
            pnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            pnlTopLista.SuspendLayout();
            pnlLoading.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabNueva);
            tabControl.Controls.Add(tabLista);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Segoe UI", 9.5F);
            tabControl.Location = new Point(0, 0);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(960, 620);
            tabControl.TabIndex = 0;
            // 
            // tabNueva
            // 
            tabNueva.BackColor = Color.FromArgb(248, 250, 252);
            tabNueva.Controls.Add(pnlSplitNueva);
            tabNueva.Controls.Add(pnlFiltros);
            tabNueva.Location = new Point(4, 26);
            tabNueva.Name = "tabNueva";
            tabNueva.Padding = new Padding(10);
            tabNueva.Size = new Size(952, 590);
            tabNueva.TabIndex = 0;
            tabNueva.Text = "Nueva Reservación";
            // 
            // pnlFiltros
            // 
            pnlFiltros.BackColor = Color.White;
            pnlFiltros.BorderStyle = BorderStyle.FixedSingle;
            pnlFiltros.Controls.Add(chkSoloJacuzzi);
            pnlFiltros.Controls.Add(chkSoloVistaMar);
            pnlFiltros.Controls.Add(btnBuscarDisp);
            pnlFiltros.Controls.Add(cboTipoFiltro);
            pnlFiltros.Controls.Add(lblTipoFiltro);
            pnlFiltros.Controls.Add(numNinos);
            pnlFiltros.Controls.Add(lblNinos);
            pnlFiltros.Controls.Add(numAdultos);
            pnlFiltros.Controls.Add(lblAdultos);
            pnlFiltros.Controls.Add(dtpSalida);
            pnlFiltros.Controls.Add(lblSalida);
            pnlFiltros.Controls.Add(dtpEntrada);
            pnlFiltros.Controls.Add(lblEntrada);
            pnlFiltros.Dock = DockStyle.Top;
            pnlFiltros.Location = new Point(10, 10);
            pnlFiltros.Name = "pnlFiltros";
            pnlFiltros.Size = new Size(932, 92);
            pnlFiltros.TabIndex = 0;
            // 
            // lblEntrada
            // 
            lblEntrada.AutoSize = true;
            lblEntrada.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblEntrada.Location = new Point(14, 10);
            lblEntrada.Name = "lblEntrada";
            lblEntrada.Size = new Size(52, 15);
            lblEntrada.TabIndex = 0;
            lblEntrada.Text = "Entrada";
            // 
            // dtpEntrada
            // 
            dtpEntrada.Format = DateTimePickerFormat.Short;
            dtpEntrada.Location = new Point(14, 28);
            dtpEntrada.Name = "dtpEntrada";
            dtpEntrada.Size = new Size(118, 24);
            dtpEntrada.TabIndex = 1;
            dtpEntrada.ValueChanged += Fechas_ValueChanged;
            // 
            // lblSalida
            // 
            lblSalida.AutoSize = true;
            lblSalida.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSalida.Location = new Point(144, 10);
            lblSalida.Name = "lblSalida";
            lblSalida.Size = new Size(42, 15);
            lblSalida.TabIndex = 2;
            lblSalida.Text = "Salida";
            // 
            // dtpSalida
            // 
            dtpSalida.Format = DateTimePickerFormat.Short;
            dtpSalida.Location = new Point(144, 28);
            dtpSalida.Name = "dtpSalida";
            dtpSalida.Size = new Size(118, 24);
            dtpSalida.TabIndex = 3;
            dtpSalida.ValueChanged += Fechas_ValueChanged;
            // 
            // lblAdultos
            // 
            lblAdultos.AutoSize = true;
            lblAdultos.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblAdultos.Location = new Point(276, 10);
            lblAdultos.Name = "lblAdultos";
            lblAdultos.Size = new Size(52, 15);
            lblAdultos.TabIndex = 4;
            lblAdultos.Text = "Adultos";
            // 
            // numAdultos
            // 
            numAdultos.Location = new Point(276, 28);
            numAdultos.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numAdultos.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numAdultos.Name = "numAdultos";
            numAdultos.Size = new Size(64, 24);
            numAdultos.TabIndex = 5;
            numAdultos.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // lblNinos
            // 
            lblNinos.AutoSize = true;
            lblNinos.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblNinos.Location = new Point(354, 10);
            lblNinos.Name = "lblNinos";
            lblNinos.Size = new Size(42, 15);
            lblNinos.TabIndex = 6;
            lblNinos.Text = "Niños";
            // 
            // numNinos
            // 
            numNinos.Location = new Point(354, 28);
            numNinos.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numNinos.Name = "numNinos";
            numNinos.Size = new Size(64, 24);
            numNinos.TabIndex = 7;
            // 
            // lblTipoFiltro
            // 
            lblTipoFiltro.AutoSize = true;
            lblTipoFiltro.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTipoFiltro.Location = new Point(432, 10);
            lblTipoFiltro.Name = "lblTipoFiltro";
            lblTipoFiltro.Size = new Size(112, 15);
            lblTipoFiltro.TabIndex = 8;
            lblTipoFiltro.Text = "Tipo de habitación";
            // 
            // cboTipoFiltro
            // 
            cboTipoFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoFiltro.Location = new Point(432, 28);
            cboTipoFiltro.Name = "cboTipoFiltro";
            cboTipoFiltro.Size = new Size(185, 24);
            cboTipoFiltro.TabIndex = 9;
            // 
            // btnBuscarDisp
            // 
            btnBuscarDisp.BackColor = Color.FromArgb(37, 99, 235);
            btnBuscarDisp.Cursor = Cursors.Hand;
            btnBuscarDisp.FlatAppearance.BorderSize = 0;
            btnBuscarDisp.FlatStyle = FlatStyle.Flat;
            btnBuscarDisp.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBuscarDisp.ForeColor = Color.White;
            btnBuscarDisp.Location = new Point(632, 18);
            btnBuscarDisp.Name = "btnBuscarDisp";
            btnBuscarDisp.Size = new Size(178, 36);
            btnBuscarDisp.TabIndex = 10;
            btnBuscarDisp.Text = "Buscar Disponibles";
            btnBuscarDisp.UseVisualStyleBackColor = false;
            btnBuscarDisp.Click += btnBuscarDisp_Click;
            // 
            // chkSoloVistaMar
            // 
            chkSoloVistaMar.AutoSize = true;
            chkSoloVistaMar.Font = new Font("Segoe UI", 8.5F);
            chkSoloVistaMar.Location = new Point(14, 62);
            chkSoloVistaMar.Name = "chkSoloVistaMar";
            chkSoloVistaMar.Size = new Size(126, 19);
            chkSoloVistaMar.TabIndex = 11;
            chkSoloVistaMar.Text = "Solo con vista al mar";
            chkSoloVistaMar.CheckedChanged += FiltrosAmenidades_CheckedChanged;
            // 
            // chkSoloJacuzzi
            // 
            chkSoloJacuzzi.AutoSize = true;
            chkSoloJacuzzi.Font = new Font("Segoe UI", 8.5F);
            chkSoloJacuzzi.Location = new Point(164, 62);
            chkSoloJacuzzi.Name = "chkSoloJacuzzi";
            chkSoloJacuzzi.Size = new Size(112, 19);
            chkSoloJacuzzi.TabIndex = 12;
            chkSoloJacuzzi.Text = "Solo con jacuzzi";
            chkSoloJacuzzi.CheckedChanged += FiltrosAmenidades_CheckedChanged;
            // 
            // pnlSplitNueva
            // 
            pnlSplitNueva.ColumnCount = 2;
            pnlSplitNueva.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            pnlSplitNueva.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            pnlSplitNueva.Controls.Add(pnlDisp, 0, 0);
            pnlSplitNueva.Controls.Add(pnlCotizacion, 1, 0);
            pnlSplitNueva.Dock = DockStyle.Fill;
            pnlSplitNueva.Location = new Point(10, 102);
            pnlSplitNueva.Name = "pnlSplitNueva";
            pnlSplitNueva.Padding = new Padding(0, 10, 0, 0);
            pnlSplitNueva.RowCount = 1;
            pnlSplitNueva.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlSplitNueva.Size = new Size(932, 478);
            pnlSplitNueva.TabIndex = 1;
            // 
            // pnlDisp
            // 
            pnlDisp.BackColor = Color.White;
            pnlDisp.BorderStyle = BorderStyle.FixedSingle;
            pnlDisp.Controls.Add(flowDisponibles);
            pnlDisp.Controls.Add(lblPaso1);
            pnlDisp.Dock = DockStyle.Fill;
            pnlDisp.Location = new Point(0, 10);
            pnlDisp.Margin = new Padding(0, 0, 10, 0);
            pnlDisp.Name = "pnlDisp";
            pnlDisp.Padding = new Padding(12);
            pnlDisp.Size = new Size(530, 468);
            pnlDisp.TabIndex = 0;
            // 
            // lblPaso1
            // 
            lblPaso1.Dock = DockStyle.Top;
            lblPaso1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso1.Location = new Point(12, 12);
            lblPaso1.Name = "lblPaso1";
            lblPaso1.Size = new Size(504, 28);
            lblPaso1.TabIndex = 0;
            lblPaso1.Text = "1. Selecciona una habitación disponible";
            // 
            // flowDisponibles
            // 
            flowDisponibles.AutoScroll = true;
            flowDisponibles.BackColor = Color.White;
            flowDisponibles.Dock = DockStyle.Fill;
            flowDisponibles.Location = new Point(12, 40);
            flowDisponibles.Name = "flowDisponibles";
            flowDisponibles.Size = new Size(504, 414);
            flowDisponibles.TabIndex = 1;
            // 
            // pnlCotizacion
            // 
            pnlCotizacion.AutoScroll = true;
            pnlCotizacion.BackColor = Color.White;
            pnlCotizacion.BorderStyle = BorderStyle.FixedSingle;
            pnlCotizacion.Controls.Add(btnConfirmar);
            pnlCotizacion.Controls.Add(lblResumenCotizacion);
            pnlCotizacion.Controls.Add(txtObservaciones);
            pnlCotizacion.Controls.Add(lblObs);
            pnlCotizacion.Controls.Add(lblAmenidadesSel);
            pnlCotizacion.Controls.Add(cboCliente);
            pnlCotizacion.Controls.Add(lblCliente);
            pnlCotizacion.Controls.Add(lblPaso2);
            pnlCotizacion.Dock = DockStyle.Fill;
            pnlCotizacion.Location = new Point(540, 10);
            pnlCotizacion.Margin = new Padding(0);
            pnlCotizacion.Name = "pnlCotizacion";
            pnlCotizacion.Size = new Size(392, 468);
            pnlCotizacion.TabIndex = 1;
            // 
            // lblPaso2
            // 
            lblPaso2.AutoSize = true;
            lblPaso2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblPaso2.Location = new Point(18, 12);
            lblPaso2.Name = "lblPaso2";
            lblPaso2.Size = new Size(218, 19);
            lblPaso2.TabIndex = 0;
            lblPaso2.Text = "2. Confirmación y Cotización";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCliente.Location = new Point(18, 42);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(94, 15);
            lblCliente.TabIndex = 1;
            lblCliente.Text = "Cliente titular";
            // 
            // cboCliente
            // 
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.Location = new Point(18, 62);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(344, 24);
            cboCliente.TabIndex = 2;
            // 
            // lblAmenidadesSel
            // 
            lblAmenidadesSel.BackColor = Color.FromArgb(239, 246, 255);
            lblAmenidadesSel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblAmenidadesSel.ForeColor = Color.FromArgb(29, 78, 216);
            lblAmenidadesSel.Location = new Point(18, 94);
            lblAmenidadesSel.Name = "lblAmenidadesSel";
            lblAmenidadesSel.Padding = new Padding(8, 0, 8, 0);
            lblAmenidadesSel.Size = new Size(344, 30);
            lblAmenidadesSel.TabIndex = 3;
            lblAmenidadesSel.Text = "Selecciona una habitación disponible para ver sus amenidades.";
            lblAmenidadesSel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblObs
            // 
            lblObs.AutoSize = true;
            lblObs.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblObs.Location = new Point(18, 132);
            lblObs.Name = "lblObs";
            lblObs.Size = new Size(215, 15);
            lblObs.TabIndex = 4;
            lblObs.Text = "Observaciones / peticiones especiales";
            // 
            // txtObservaciones
            // 
            txtObservaciones.BorderStyle = BorderStyle.FixedSingle;
            txtObservaciones.Location = new Point(18, 152);
            txtObservaciones.MaxLength = 500;
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(344, 48);
            txtObservaciones.TabIndex = 5;
            // 
            // lblResumenCotizacion
            // 
            lblResumenCotizacion.BackColor = Color.FromArgb(248, 250, 252);
            lblResumenCotizacion.BorderStyle = BorderStyle.FixedSingle;
            lblResumenCotizacion.Location = new Point(18, 210);
            lblResumenCotizacion.Name = "lblResumenCotizacion";
            lblResumenCotizacion.Padding = new Padding(10);
            lblResumenCotizacion.Size = new Size(344, 150);
            lblResumenCotizacion.TabIndex = 6;
            lblResumenCotizacion.Text = "Selecciona fechas y una habitación disponible para ver la cotización.";
            // 
            // btnConfirmar
            // 
            btnConfirmar.BackColor = Color.FromArgb(22, 163, 74);
            btnConfirmar.Cursor = Cursors.Hand;
            btnConfirmar.FlatAppearance.BorderSize = 0;
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConfirmar.ForeColor = Color.White;
            btnConfirmar.Location = new Point(18, 372);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(344, 42);
            btnConfirmar.TabIndex = 7;
            btnConfirmar.Text = "✓ Confirmar Reservación";
            btnConfirmar.UseVisualStyleBackColor = false;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // tabLista
            // 
            tabLista.BackColor = Color.FromArgb(248, 250, 252);
            tabLista.Controls.Add(pnlLista);
            tabLista.Location = new Point(4, 26);
            tabLista.Name = "tabLista";
            tabLista.Padding = new Padding(10);
            tabLista.Size = new Size(952, 590);
            tabLista.TabIndex = 1;
            tabLista.Text = "Listado de Reservaciones";
            // 
            // pnlLista
            // 
            pnlLista.BackColor = Color.White;
            pnlLista.BorderStyle = BorderStyle.FixedSingle;
            pnlLista.Controls.Add(dgvReservas);
            pnlLista.Controls.Add(lblDetalleReservaSel);
            pnlLista.Controls.Add(pnlTopLista);
            pnlLista.Dock = DockStyle.Fill;
            pnlLista.Location = new Point(10, 10);
            pnlLista.Name = "pnlLista";
            pnlLista.Padding = new Padding(14);
            pnlLista.Size = new Size(932, 570);
            pnlLista.TabIndex = 0;
            // 
            // pnlTopLista
            // 
            pnlTopLista.Controls.Add(btnPagarAnticipo);
            pnlTopLista.Controls.Add(btnCancelarReserva);
            pnlTopLista.Controls.Add(btnRefrescarLista);
            pnlTopLista.Dock = DockStyle.Top;
            pnlTopLista.Location = new Point(14, 14);
            pnlTopLista.Name = "pnlTopLista";
            pnlTopLista.Size = new Size(902, 46);
            pnlTopLista.TabIndex = 0;
            // 
            // btnRefrescarLista
            // 
            btnRefrescarLista.BackColor = Color.White;
            btnRefrescarLista.Cursor = Cursors.Hand;
            btnRefrescarLista.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefrescarLista.FlatStyle = FlatStyle.Flat;
            btnRefrescarLista.Location = new Point(0, 4);
            btnRefrescarLista.Name = "btnRefrescarLista";
            btnRefrescarLista.Size = new Size(120, 34);
            btnRefrescarLista.TabIndex = 0;
            btnRefrescarLista.Text = "↻ Actualizar";
            btnRefrescarLista.UseVisualStyleBackColor = false;
            btnRefrescarLista.Click += btnRefrescarLista_Click;
            // 
            // btnCancelarReserva
            // 
            btnCancelarReserva.BackColor = Color.FromArgb(220, 38, 38);
            btnCancelarReserva.Cursor = Cursors.Hand;
            btnCancelarReserva.FlatAppearance.BorderSize = 0;
            btnCancelarReserva.FlatStyle = FlatStyle.Flat;
            btnCancelarReserva.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelarReserva.ForeColor = Color.White;
            btnCancelarReserva.Location = new Point(130, 4);
            btnCancelarReserva.Name = "btnCancelarReserva";
            btnCancelarReserva.Size = new Size(180, 34);
            btnCancelarReserva.TabIndex = 1;
            btnCancelarReserva.Text = "✕ Cancelar Reservación";
            btnCancelarReserva.UseVisualStyleBackColor = false;
            btnCancelarReserva.Click += btnCancelarReserva_Click;
            // 
            // btnPagarAnticipo
            // 
            btnPagarAnticipo.BackColor = Color.FromArgb(22, 163, 74);
            btnPagarAnticipo.Cursor = Cursors.Hand;
            btnPagarAnticipo.FlatAppearance.BorderSize = 0;
            btnPagarAnticipo.FlatStyle = FlatStyle.Flat;
            btnPagarAnticipo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPagarAnticipo.ForeColor = Color.White;
            btnPagarAnticipo.Location = new Point(320, 4);
            btnPagarAnticipo.Name = "btnPagarAnticipo";
            btnPagarAnticipo.Size = new Size(180, 34);
            btnPagarAnticipo.TabIndex = 2;
            btnPagarAnticipo.Text = "₡ Pagar / Abonar";
            btnPagarAnticipo.UseVisualStyleBackColor = false;
            btnPagarAnticipo.Click += btnPagarAnticipo_Click;
            // 
            // lblDetalleReservaSel
            // 
            lblDetalleReservaSel.BackColor = Color.FromArgb(248, 250, 252);
            lblDetalleReservaSel.BorderStyle = BorderStyle.FixedSingle;
            lblDetalleReservaSel.Dock = DockStyle.Top;
            lblDetalleReservaSel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetalleReservaSel.ForeColor = Color.FromArgb(30, 41, 59);
            lblDetalleReservaSel.Location = new Point(14, 60);
            lblDetalleReservaSel.Name = "lblDetalleReservaSel";
            lblDetalleReservaSel.Padding = new Padding(10, 0, 10, 0);
            lblDetalleReservaSel.Size = new Size(902, 36);
            lblDetalleReservaSel.TabIndex = 1;
            lblDetalleReservaSel.Text = "Selecciona una reservación para pagar, abonar o cancelar.";
            lblDetalleReservaSel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvReservas
            // 
            dgvReservas.AllowUserToAddRows = false;
            dgvReservas.AllowUserToDeleteRows = false;
            dgvReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservas.BackgroundColor = Color.White;
            dgvReservas.BorderStyle = BorderStyle.None;
            dgvReservas.Dock = DockStyle.Fill;
            dgvReservas.Location = new Point(14, 96);
            dgvReservas.MultiSelect = false;
            dgvReservas.Name = "dgvReservas";
            dgvReservas.ReadOnly = true;
            dgvReservas.RowHeadersVisible = false;
            dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservas.Size = new Size(902, 458);
            dgvReservas.TabIndex = 2;
            dgvReservas.CellFormatting += dgvReservas_CellFormatting;
            dgvReservas.SelectionChanged += dgvReservas_SelectionChanged;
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
            lblLoading.Text = "Consultando disponibilidad...";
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
            // FrmNuevaReservacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(960, 620);
            Controls.Add(tabControl);
            Controls.Add(pnlLoading);
            Name = "FrmNuevaReservacion";
            Text = "Gestión de Reservaciones";
            Load += FrmNuevaReservacion_Load;
            tabControl.ResumeLayout(false);
            tabNueva.ResumeLayout(false);
            pnlSplitNueva.ResumeLayout(false);
            pnlDisp.ResumeLayout(false);
            pnlCotizacion.ResumeLayout(false);
            pnlCotizacion.PerformLayout();
            pnlFiltros.ResumeLayout(false);
            pnlFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numNinos).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos).EndInit();
            tabLista.ResumeLayout(false);
            pnlLista.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            pnlTopLista.ResumeLayout(false);
            pnlLoading.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl = null!;
        private TabPage tabNueva = null!;
        private Panel pnlFiltros = null!;
        private Label lblEntrada = null!;
        private DateTimePicker dtpEntrada = null!;
        private Label lblSalida = null!;
        private DateTimePicker dtpSalida = null!;
        private Label lblAdultos = null!;
        private NumericUpDown numAdultos = null!;
        private Label lblNinos = null!;
        private NumericUpDown numNinos = null!;
        private Label lblTipoFiltro = null!;
        private ComboBox cboTipoFiltro = null!;
        private Button btnBuscarDisp = null!;
        private CheckBox chkSoloVistaMar = null!;
        private CheckBox chkSoloJacuzzi = null!;
        private TableLayoutPanel pnlSplitNueva = null!;
        private Panel pnlDisp = null!;
        private Label lblPaso1 = null!;
        private FlowLayoutPanel flowDisponibles = null!;
        private Panel pnlCotizacion = null!;
        private Label lblPaso2 = null!;
        private Label lblCliente = null!;
        private ComboBox cboCliente = null!;
        private Label lblAmenidadesSel = null!;
        private Label lblObs = null!;
        private TextBox txtObservaciones = null!;
        private Label lblResumenCotizacion = null!;
        private Button btnConfirmar = null!;
        private TabPage tabLista = null!;
        private Panel pnlLista = null!;
        private Panel pnlTopLista = null!;
        private Button btnRefrescarLista = null!;
        private Button btnCancelarReserva = null!;
        private Button btnPagarAnticipo = null!;
        private Label lblDetalleReservaSel = null!;
        private DataGridView dgvReservas = null!;
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
    }
}
