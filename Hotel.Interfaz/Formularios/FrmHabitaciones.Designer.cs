namespace Hotel.Interfaz.Formularios
{
    partial class FrmHabitaciones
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
            pnlTop = new Panel();
            lblLeyenda = new Label();
            btnRefrescar = new Button();
            btnOrdenar = new Button();
            cboFiltroEstado = new ComboBox();
            lblFiltro = new Label();
            pnlSplit = new TableLayoutPanel();
            pnlMapaContenedor = new Panel();
            flowMapa = new FlowLayoutPanel();
            lblMapaTit = new Label();
            pnlForm = new Panel();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            btnActualizar = new Button();
            btnGuardar = new Button();
            txtObservaciones = new TextBox();
            lblObs = new Label();
            chkActivo = new CheckBox();
            chkFrigobar = new CheckBox();
            chkWifi6 = new CheckBox();
            chkVistaMar = new CheckBox();
            chkJacuzzi = new CheckBox();
            cboEstado = new ComboBox();
            lblEstado = new Label();
            cboTipo = new ComboBox();
            lblTipo = new Label();
            numPiso = new NumericUpDown();
            lblPiso = new Label();
            txtNumero = new TextBox();
            lblNumero = new Label();
            lblFormTit = new Label();
            pnlLoading = new Panel();
            pbLoading = new ProgressBar();
            lblLoading = new Label();
            pnlTop.SuspendLayout();
            pnlSplit.SuspendLayout();
            pnlMapaContenedor.SuspendLayout();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPiso).BeginInit();
            pnlLoading.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.BorderStyle = BorderStyle.FixedSingle;
            pnlTop.Controls.Add(lblLeyenda);
            pnlTop.Controls.Add(btnRefrescar);
            pnlTop.Controls.Add(btnOrdenar);
            pnlTop.Controls.Add(cboFiltroEstado);
            pnlTop.Controls.Add(lblFiltro);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(960, 52);
            pnlTop.TabIndex = 0;
            // 
            // lblFiltro
            // 
            lblFiltro.AutoSize = true;
            lblFiltro.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFiltro.Location = new Point(14, 16);
            lblFiltro.Name = "lblFiltro";
            lblFiltro.Size = new Size(54, 17);
            lblFiltro.TabIndex = 0;
            lblFiltro.Text = "Estado:";
            // 
            // cboFiltroEstado
            // 
            cboFiltroEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroEstado.Items.AddRange(new object[] { "Todos", "Disponible", "Reservada", "Ocupada", "En Limpieza", "En Mantenimiento", "Bloqueada" });
            cboFiltroEstado.Location = new Point(74, 13);
            cboFiltroEstado.Name = "cboFiltroEstado";
            cboFiltroEstado.Size = new Size(155, 23);
            cboFiltroEstado.TabIndex = 1;
            cboFiltroEstado.SelectedIndexChanged += cboFiltroEstado_SelectedIndexChanged;
            // 
            // btnOrdenar
            // 
            btnOrdenar.BackColor = Color.White;
            btnOrdenar.Cursor = Cursors.Hand;
            btnOrdenar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnOrdenar.FlatStyle = FlatStyle.Flat;
            btnOrdenar.Location = new Point(242, 9);
            btnOrdenar.Name = "btnOrdenar";
            btnOrdenar.Size = new Size(155, 32);
            btnOrdenar.TabIndex = 2;
            btnOrdenar.Text = "↕ Tarifa y Capacidad";
            btnOrdenar.UseVisualStyleBackColor = false;
            btnOrdenar.Click += btnOrdenar_Click;
            // 
            // btnRefrescar
            // 
            btnRefrescar.BackColor = Color.White;
            btnRefrescar.Cursor = Cursors.Hand;
            btnRefrescar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefrescar.FlatStyle = FlatStyle.Flat;
            btnRefrescar.Location = new Point(406, 9);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(106, 32);
            btnRefrescar.TabIndex = 3;
            btnRefrescar.Text = "↻ Actualizar";
            btnRefrescar.UseVisualStyleBackColor = false;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // lblLeyenda
            // 
            lblLeyenda.AutoSize = true;
            lblLeyenda.Font = new Font("Segoe UI", 8.5F);
            lblLeyenda.ForeColor = Color.FromArgb(100, 116, 139);
            lblLeyenda.Location = new Point(526, 17);
            lblLeyenda.Name = "lblLeyenda";
            lblLeyenda.Size = new Size(410, 15);
            lblLeyenda.TabIndex = 4;
            lblLeyenda.Text = "Verde: Disponible · Rojo: Ocupada · Ámbar: Limpieza · Azul: Reservada · Gris: Mant.";
            // 
            // pnlSplit
            // 
            pnlSplit.ColumnCount = 2;
            pnlSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            pnlSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            pnlSplit.Controls.Add(pnlMapaContenedor, 0, 0);
            pnlSplit.Controls.Add(pnlForm, 1, 0);
            pnlSplit.Dock = DockStyle.Fill;
            pnlSplit.Location = new Point(0, 52);
            pnlSplit.Name = "pnlSplit";
            pnlSplit.Padding = new Padding(0, 10, 0, 0);
            pnlSplit.RowCount = 1;
            pnlSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlSplit.Size = new Size(960, 548);
            pnlSplit.TabIndex = 1;
            // 
            // pnlMapaContenedor
            // 
            pnlMapaContenedor.BackColor = Color.White;
            pnlMapaContenedor.BorderStyle = BorderStyle.FixedSingle;
            pnlMapaContenedor.Controls.Add(flowMapa);
            pnlMapaContenedor.Controls.Add(lblMapaTit);
            pnlMapaContenedor.Dock = DockStyle.Fill;
            pnlMapaContenedor.Location = new Point(0, 10);
            pnlMapaContenedor.Margin = new Padding(0, 0, 10, 0);
            pnlMapaContenedor.Name = "pnlMapaContenedor";
            pnlMapaContenedor.Padding = new Padding(12);
            pnlMapaContenedor.Size = new Size(623, 538);
            pnlMapaContenedor.TabIndex = 0;
            // 
            // lblMapaTit
            // 
            lblMapaTit.Dock = DockStyle.Top;
            lblMapaTit.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblMapaTit.Location = new Point(12, 12);
            lblMapaTit.Name = "lblMapaTit";
            lblMapaTit.Size = new Size(597, 28);
            lblMapaTit.TabIndex = 0;
            lblMapaTit.Text = "Mapa Visual de Habitaciones (clic en una tarjeta para editar)";
            // 
            // flowMapa
            // 
            flowMapa.AutoScroll = true;
            flowMapa.BackColor = Color.White;
            flowMapa.Dock = DockStyle.Fill;
            flowMapa.Location = new Point(12, 40);
            flowMapa.Name = "flowMapa";
            flowMapa.Size = new Size(597, 484);
            flowMapa.TabIndex = 1;
            // 
            // pnlForm
            // 
            pnlForm.AutoScroll = true;
            pnlForm.BackColor = Color.White;
            pnlForm.BorderStyle = BorderStyle.FixedSingle;
            pnlForm.Controls.Add(btnEliminar);
            pnlForm.Controls.Add(btnLimpiar);
            pnlForm.Controls.Add(btnActualizar);
            pnlForm.Controls.Add(btnGuardar);
            pnlForm.Controls.Add(txtObservaciones);
            pnlForm.Controls.Add(lblObs);
            pnlForm.Controls.Add(chkActivo);
            pnlForm.Controls.Add(chkFrigobar);
            pnlForm.Controls.Add(chkWifi6);
            pnlForm.Controls.Add(chkVistaMar);
            pnlForm.Controls.Add(chkJacuzzi);
            pnlForm.Controls.Add(cboEstado);
            pnlForm.Controls.Add(lblEstado);
            pnlForm.Controls.Add(cboTipo);
            pnlForm.Controls.Add(lblTipo);
            pnlForm.Controls.Add(numPiso);
            pnlForm.Controls.Add(lblPiso);
            pnlForm.Controls.Add(txtNumero);
            pnlForm.Controls.Add(lblNumero);
            pnlForm.Controls.Add(lblFormTit);
            pnlForm.Dock = DockStyle.Fill;
            pnlForm.Location = new Point(633, 10);
            pnlForm.Margin = new Padding(0);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(327, 538);
            pnlForm.TabIndex = 1;
            // 
            // lblFormTit
            // 
            lblFormTit.AutoSize = true;
            lblFormTit.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormTit.Location = new Point(18, 16);
            lblFormTit.Name = "lblFormTit";
            lblFormTit.Size = new Size(165, 20);
            lblFormTit.TabIndex = 0;
            lblFormTit.Text = "Detalle de Habitación";
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNumero.Location = new Point(18, 48);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(140, 15);
            lblNumero.TabIndex = 1;
            lblNumero.Text = "Número de habitación";
            // 
            // txtNumero
            // 
            txtNumero.BorderStyle = BorderStyle.FixedSingle;
            txtNumero.Location = new Point(18, 68);
            txtNumero.MaxLength = 15;
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(276, 23);
            txtNumero.TabIndex = 2;
            // 
            // lblPiso
            // 
            lblPiso.AutoSize = true;
            lblPiso.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPiso.Location = new Point(18, 100);
            lblPiso.Name = "lblPiso";
            lblPiso.Size = new Size(34, 15);
            lblPiso.TabIndex = 3;
            lblPiso.Text = "Piso";
            // 
            // numPiso
            // 
            numPiso.Location = new Point(18, 120);
            numPiso.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numPiso.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPiso.Name = "numPiso";
            numPiso.Size = new Size(276, 23);
            numPiso.TabIndex = 4;
            numPiso.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTipo.Location = new Point(18, 152);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(120, 15);
            lblTipo.TabIndex = 5;
            lblTipo.Text = "Tipo de habitación";
            // 
            // cboTipo
            // 
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.Location = new Point(18, 172);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(276, 23);
            cboTipo.TabIndex = 6;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEstado.Location = new Point(18, 206);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(110, 15);
            lblEstado.TabIndex = 7;
            lblEstado.Text = "Estado operativo";
            // 
            // cboEstado
            // 
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.Items.AddRange(new object[] { "Disponible", "Reservada", "Ocupada", "En Limpieza", "En Mantenimiento", "Bloqueada" });
            cboEstado.Location = new Point(18, 226);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(276, 23);
            cboEstado.TabIndex = 8;
            // 
            // chkJacuzzi
            // 
            chkJacuzzi.AutoSize = true;
            chkJacuzzi.Location = new Point(18, 260);
            chkJacuzzi.Name = "chkJacuzzi";
            chkJacuzzi.Size = new Size(64, 19);
            chkJacuzzi.TabIndex = 9;
            chkJacuzzi.Text = "Jacuzzi";
            // 
            // chkVistaMar
            // 
            chkVistaMar.AutoSize = true;
            chkVistaMar.Location = new Point(150, 260);
            chkVistaMar.Name = "chkVistaMar";
            chkVistaMar.Size = new Size(92, 19);
            chkVistaMar.TabIndex = 10;
            chkVistaMar.Text = "Vista al mar";
            // 
            // chkWifi6
            // 
            chkWifi6.AutoSize = true;
            chkWifi6.Checked = true;
            chkWifi6.CheckState = CheckState.Checked;
            chkWifi6.Location = new Point(18, 286);
            chkWifi6.Name = "chkWifi6";
            chkWifi6.Size = new Size(64, 19);
            chkWifi6.TabIndex = 11;
            chkWifi6.Text = "Wi-Fi 6";
            // 
            // chkFrigobar
            // 
            chkFrigobar.AutoSize = true;
            chkFrigobar.Location = new Point(150, 286);
            chkFrigobar.Name = "chkFrigobar";
            chkFrigobar.Size = new Size(74, 19);
            chkFrigobar.TabIndex = 12;
            chkFrigobar.Text = "Frigobar";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Location = new Point(18, 312);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(124, 19);
            chkActivo.TabIndex = 13;
            chkActivo.Text = "Habitación activa";
            // 
            // lblObs
            // 
            lblObs.AutoSize = true;
            lblObs.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblObs.Location = new Point(18, 342);
            lblObs.Name = "lblObs";
            lblObs.Size = new Size(96, 15);
            lblObs.TabIndex = 14;
            lblObs.Text = "Observaciones";
            // 
            // txtObservaciones
            // 
            txtObservaciones.BorderStyle = BorderStyle.FixedSingle;
            txtObservaciones.Location = new Point(18, 362);
            txtObservaciones.MaxLength = 250;
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(276, 52);
            txtObservaciones.TabIndex = 15;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(37, 99, 235);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(18, 428);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(134, 36);
            btnGuardar.TabIndex = 16;
            btnGuardar.Text = "Guardar Nuevo";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(2, 132, 199);
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(160, 428);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(134, 36);
            btnActualizar.TabIndex = 17;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.White;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Location = new Point(18, 472);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(134, 34);
            btnLimpiar.TabIndex = 18;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(220, 38, 38);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(160, 472);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(134, 34);
            btnEliminar.TabIndex = 19;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // pnlLoading
            // 
            pnlLoading.BackColor = Color.FromArgb(241, 245, 249);
            pnlLoading.Controls.Add(pbLoading);
            pnlLoading.Controls.Add(lblLoading);
            pnlLoading.Dock = DockStyle.Fill;
            pnlLoading.Location = new Point(0, 0);
            pnlLoading.Name = "pnlLoading";
            pnlLoading.Size = new Size(960, 600);
            pnlLoading.TabIndex = 2;
            pnlLoading.Visible = false;
            // 
            // lblLoading
            // 
            lblLoading.Anchor = AnchorStyles.None;
            lblLoading.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLoading.ForeColor = Color.FromArgb(15, 23, 42);
            lblLoading.Location = new Point(280, 250);
            lblLoading.Name = "lblLoading";
            lblLoading.Size = new Size(400, 26);
            lblLoading.TabIndex = 0;
            lblLoading.Text = "Cargando mapa de habitaciones...";
            lblLoading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pbLoading
            // 
            pbLoading.Anchor = AnchorStyles.None;
            pbLoading.Location = new Point(280, 286);
            pbLoading.MarqueeAnimationSpeed = 30;
            pbLoading.Name = "pbLoading";
            pbLoading.Size = new Size(400, 24);
            pbLoading.Style = ProgressBarStyle.Marquee;
            pbLoading.TabIndex = 1;
            // 
            // FrmHabitaciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(960, 600);
            Controls.Add(pnlSplit);
            Controls.Add(pnlTop);
            Controls.Add(pnlLoading);
            Name = "FrmHabitaciones";
            Text = "Gestión de Habitaciones";
            Load += FrmHabitaciones_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlSplit.ResumeLayout(false);
            pnlMapaContenedor.ResumeLayout(false);
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPiso).EndInit();
            pnlLoading.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop = null!;
        private Label lblFiltro = null!;
        private ComboBox cboFiltroEstado = null!;
        private Button btnOrdenar = null!;
        private Button btnRefrescar = null!;
        private Label lblLeyenda = null!;
        private TableLayoutPanel pnlSplit = null!;
        private Panel pnlMapaContenedor = null!;
        private Label lblMapaTit = null!;
        private FlowLayoutPanel flowMapa = null!;
        private Panel pnlForm = null!;
        private Label lblFormTit = null!;
        private Label lblNumero = null!;
        private TextBox txtNumero = null!;
        private Label lblPiso = null!;
        private NumericUpDown numPiso = null!;
        private Label lblTipo = null!;
        private ComboBox cboTipo = null!;
        private Label lblEstado = null!;
        private ComboBox cboEstado = null!;
        private CheckBox chkJacuzzi = null!;
        private CheckBox chkVistaMar = null!;
        private CheckBox chkWifi6 = null!;
        private CheckBox chkFrigobar = null!;
        private CheckBox chkActivo = null!;
        private Label lblObs = null!;
        private TextBox txtObservaciones = null!;
        private Button btnGuardar = null!;
        private Button btnActualizar = null!;
        private Button btnLimpiar = null!;
        private Button btnEliminar = null!;
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
    }
}
