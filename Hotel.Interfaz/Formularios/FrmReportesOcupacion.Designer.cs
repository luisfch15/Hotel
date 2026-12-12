namespace Hotel.Interfaz.Formularios
{
    partial class FrmReportesOcupacion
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
            btnExportar = new Button();
            btnGenerar = new Button();
            numTop = new NumericUpDown();
            lblTop = new Label();
            numAnio = new NumericUpDown();
            lblAnio = new Label();
            tabControl = new TabControl();
            tabOcupacion = new TabPage();
            dgvOcupacion = new DataGridView();
            tabIngresos = new TabPage();
            dgvIngresos = new DataGridView();
            tabPlatillos = new TabPage();
            dgvPlatillos = new DataGridView();
            tabReservaciones = new TabPage();
            dgvReporteReservas = new DataGridView();
            pnlFiltroRes = new Panel();
            cboEstadoRes = new ComboBox();
            lblEstadoRes = new Label();
            dtpHastaRes = new DateTimePicker();
            lblHastaRes = new Label();
            dtpDesdeRes = new DateTimePicker();
            lblDesdeRes = new Label();
            tabPedidos = new TabPage();
            dgvReportePedidos = new DataGridView();
            pnlFiltroPed = new Panel();
            cboEstadoPed = new ComboBox();
            lblEstadoPed = new Label();
            dtpHastaPed = new DateTimePicker();
            lblHastaPed = new Label();
            dtpDesdePed = new DateTimePicker();
            lblDesdePed = new Label();
            pnlLoading = new Panel();
            pbLoading = new ProgressBar();
            lblLoading = new Label();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTop).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAnio).BeginInit();
            tabControl.SuspendLayout();
            tabOcupacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOcupacion).BeginInit();
            tabIngresos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIngresos).BeginInit();
            tabPlatillos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPlatillos).BeginInit();
            tabReservaciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReporteReservas).BeginInit();
            pnlFiltroRes.SuspendLayout();
            tabPedidos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportePedidos).BeginInit();
            pnlFiltroPed.SuspendLayout();
            pnlLoading.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.BorderStyle = BorderStyle.FixedSingle;
            pnlTop.Controls.Add(btnExportar);
            pnlTop.Controls.Add(btnGenerar);
            pnlTop.Controls.Add(numTop);
            pnlTop.Controls.Add(lblTop);
            pnlTop.Controls.Add(numAnio);
            pnlTop.Controls.Add(lblAnio);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(940, 56);
            pnlTop.TabIndex = 0;
            // 
            // lblAnio
            // 
            lblAnio.AutoSize = true;
            lblAnio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAnio.Location = new Point(14, 18);
            lblAnio.Name = "lblAnio";
            lblAnio.Size = new Size(105, 15);
            lblAnio.TabIndex = 0;
            lblAnio.Text = "Año (0 = Todos):";
            // 
            // numAnio
            // 
            numAnio.Location = new Point(126, 15);
            numAnio.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numAnio.Name = "numAnio";
            numAnio.Size = new Size(80, 23);
            numAnio.TabIndex = 1;
            // 
            // lblTop
            // 
            lblTop.AutoSize = true;
            lblTop.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTop.Location = new Point(222, 18);
            lblTop.Name = "lblTop";
            lblTop.Size = new Size(88, 15);
            lblTop.TabIndex = 2;
            lblTop.Text = "Top platillos:";
            // 
            // numTop
            // 
            numTop.Location = new Point(316, 15);
            numTop.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numTop.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numTop.Name = "numTop";
            numTop.Size = new Size(68, 23);
            numTop.TabIndex = 3;
            numTop.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // btnGenerar
            // 
            btnGenerar.BackColor = Color.FromArgb(37, 99, 235);
            btnGenerar.Cursor = Cursors.Hand;
            btnGenerar.FlatAppearance.BorderSize = 0;
            btnGenerar.FlatStyle = FlatStyle.Flat;
            btnGenerar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGenerar.ForeColor = Color.White;
            btnGenerar.Location = new Point(402, 10);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(155, 34);
            btnGenerar.TabIndex = 4;
            btnGenerar.Text = "Generar Reportes";
            btnGenerar.UseVisualStyleBackColor = false;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // btnExportar
            // 
            btnExportar.BackColor = Color.FromArgb(22, 163, 74);
            btnExportar.Cursor = Cursors.Hand;
            btnExportar.FlatAppearance.BorderSize = 0;
            btnExportar.FlatStyle = FlatStyle.Flat;
            btnExportar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportar.ForeColor = Color.White;
            btnExportar.Location = new Point(568, 10);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(170, 34);
            btnExportar.TabIndex = 5;
            btnExportar.Text = "Exportar a Excel";
            btnExportar.UseVisualStyleBackColor = false;
            btnExportar.Click += btnExportar_Click;
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabOcupacion);
            tabControl.Controls.Add(tabIngresos);
            tabControl.Controls.Add(tabPlatillos);
            tabControl.Controls.Add(tabReservaciones);
            tabControl.Controls.Add(tabPedidos);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Segoe UI", 9.5F);
            tabControl.Location = new Point(0, 56);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(940, 524);
            tabControl.TabIndex = 1;
            // 
            // tabOcupacion
            // 
            tabOcupacion.BackColor = Color.White;
            tabOcupacion.Controls.Add(dgvOcupacion);
            tabOcupacion.Location = new Point(4, 26);
            tabOcupacion.Name = "tabOcupacion";
            tabOcupacion.Padding = new Padding(12);
            tabOcupacion.Size = new Size(932, 494);
            tabOcupacion.TabIndex = 0;
            tabOcupacion.Text = "Ocupación por Mes";
            // 
            // dgvOcupacion
            // 
            dgvOcupacion.AllowUserToAddRows = false;
            dgvOcupacion.AllowUserToDeleteRows = false;
            dgvOcupacion.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOcupacion.BackgroundColor = Color.White;
            dgvOcupacion.BorderStyle = BorderStyle.None;
            dgvOcupacion.Dock = DockStyle.Fill;
            dgvOcupacion.Location = new Point(12, 12);
            dgvOcupacion.Name = "dgvOcupacion";
            dgvOcupacion.ReadOnly = true;
            dgvOcupacion.RowHeadersVisible = false;
            dgvOcupacion.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOcupacion.Size = new Size(908, 470);
            dgvOcupacion.TabIndex = 0;
            // 
            // tabIngresos
            // 
            tabIngresos.BackColor = Color.White;
            tabIngresos.Controls.Add(dgvIngresos);
            tabIngresos.Location = new Point(4, 26);
            tabIngresos.Name = "tabIngresos";
            tabIngresos.Padding = new Padding(12);
            tabIngresos.Size = new Size(932, 494);
            tabIngresos.TabIndex = 1;
            tabIngresos.Text = "Ingresos por Período";
            // 
            // dgvIngresos
            // 
            dgvIngresos.AllowUserToAddRows = false;
            dgvIngresos.AllowUserToDeleteRows = false;
            dgvIngresos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIngresos.BackgroundColor = Color.White;
            dgvIngresos.BorderStyle = BorderStyle.None;
            dgvIngresos.Dock = DockStyle.Fill;
            dgvIngresos.Location = new Point(12, 12);
            dgvIngresos.Name = "dgvIngresos";
            dgvIngresos.ReadOnly = true;
            dgvIngresos.RowHeadersVisible = false;
            dgvIngresos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIngresos.Size = new Size(908, 470);
            dgvIngresos.TabIndex = 0;
            // 
            // tabPlatillos
            // 
            tabPlatillos.BackColor = Color.White;
            tabPlatillos.Controls.Add(dgvPlatillos);
            tabPlatillos.Location = new Point(4, 26);
            tabPlatillos.Name = "tabPlatillos";
            tabPlatillos.Padding = new Padding(12);
            tabPlatillos.Size = new Size(932, 494);
            tabPlatillos.TabIndex = 2;
            tabPlatillos.Text = "Platillos Más Solicitados";
            // 
            // dgvPlatillos
            // 
            dgvPlatillos.AllowUserToAddRows = false;
            dgvPlatillos.AllowUserToDeleteRows = false;
            dgvPlatillos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPlatillos.BackgroundColor = Color.White;
            dgvPlatillos.BorderStyle = BorderStyle.None;
            dgvPlatillos.Dock = DockStyle.Fill;
            dgvPlatillos.Location = new Point(12, 12);
            dgvPlatillos.Name = "dgvPlatillos";
            dgvPlatillos.ReadOnly = true;
            dgvPlatillos.RowHeadersVisible = false;
            dgvPlatillos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPlatillos.Size = new Size(908, 470);
            dgvPlatillos.TabIndex = 0;
            // 
            // tabReservaciones
            // 
            tabReservaciones.BackColor = Color.White;
            tabReservaciones.Controls.Add(dgvReporteReservas);
            tabReservaciones.Controls.Add(pnlFiltroRes);
            tabReservaciones.Location = new Point(4, 26);
            tabReservaciones.Name = "tabReservaciones";
            tabReservaciones.Padding = new Padding(12);
            tabReservaciones.Size = new Size(932, 494);
            tabReservaciones.TabIndex = 3;
            tabReservaciones.Text = "Reservaciones por Fecha y Estado";
            // 
            // pnlFiltroRes
            // 
            pnlFiltroRes.Controls.Add(cboEstadoRes);
            pnlFiltroRes.Controls.Add(lblEstadoRes);
            pnlFiltroRes.Controls.Add(dtpHastaRes);
            pnlFiltroRes.Controls.Add(lblHastaRes);
            pnlFiltroRes.Controls.Add(dtpDesdeRes);
            pnlFiltroRes.Controls.Add(lblDesdeRes);
            pnlFiltroRes.Dock = DockStyle.Top;
            pnlFiltroRes.Location = new Point(12, 12);
            pnlFiltroRes.Name = "pnlFiltroRes";
            pnlFiltroRes.Size = new Size(908, 44);
            pnlFiltroRes.TabIndex = 0;
            // 
            // lblDesdeRes
            // 
            lblDesdeRes.AutoSize = true;
            lblDesdeRes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDesdeRes.Location = new Point(0, 12);
            lblDesdeRes.Name = "lblDesdeRes";
            lblDesdeRes.Size = new Size(48, 15);
            lblDesdeRes.TabIndex = 0;
            lblDesdeRes.Text = "Desde:";
            // 
            // dtpDesdeRes
            // 
            dtpDesdeRes.Format = DateTimePickerFormat.Short;
            dtpDesdeRes.Location = new Point(54, 8);
            dtpDesdeRes.Name = "dtpDesdeRes";
            dtpDesdeRes.Size = new Size(124, 24);
            dtpDesdeRes.TabIndex = 1;
            dtpDesdeRes.ValueChanged += FiltroReservas_Changed;
            // 
            // lblHastaRes
            // 
            lblHastaRes.AutoSize = true;
            lblHastaRes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHastaRes.Location = new Point(194, 12);
            lblHastaRes.Name = "lblHastaRes";
            lblHastaRes.Size = new Size(46, 15);
            lblHastaRes.TabIndex = 2;
            lblHastaRes.Text = "Hasta:";
            // 
            // dtpHastaRes
            // 
            dtpHastaRes.Format = DateTimePickerFormat.Short;
            dtpHastaRes.Location = new Point(246, 8);
            dtpHastaRes.Name = "dtpHastaRes";
            dtpHastaRes.Size = new Size(124, 24);
            dtpHastaRes.TabIndex = 3;
            dtpHastaRes.ValueChanged += FiltroReservas_Changed;
            // 
            // lblEstadoRes
            // 
            lblEstadoRes.AutoSize = true;
            lblEstadoRes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEstadoRes.Location = new Point(388, 12);
            lblEstadoRes.Name = "lblEstadoRes";
            lblEstadoRes.Size = new Size(51, 15);
            lblEstadoRes.TabIndex = 4;
            lblEstadoRes.Text = "Estado:";
            // 
            // cboEstadoRes
            // 
            cboEstadoRes.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstadoRes.Items.AddRange(new object[] { "Todos", "Pendiente Pago", "Confirmada", "EnCurso", "Completada", "Cancelada" });
            cboEstadoRes.Location = new Point(445, 8);
            cboEstadoRes.Name = "cboEstadoRes";
            cboEstadoRes.Size = new Size(165, 24);
            cboEstadoRes.TabIndex = 5;
            cboEstadoRes.SelectedIndexChanged += FiltroReservas_Changed;
            // 
            // dgvReporteReservas
            // 
            dgvReporteReservas.AllowUserToAddRows = false;
            dgvReporteReservas.AllowUserToDeleteRows = false;
            dgvReporteReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporteReservas.BackgroundColor = Color.White;
            dgvReporteReservas.BorderStyle = BorderStyle.None;
            dgvReporteReservas.Dock = DockStyle.Fill;
            dgvReporteReservas.Location = new Point(12, 56);
            dgvReporteReservas.Name = "dgvReporteReservas";
            dgvReporteReservas.ReadOnly = true;
            dgvReporteReservas.RowHeadersVisible = false;
            dgvReporteReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReporteReservas.Size = new Size(908, 426);
            dgvReporteReservas.TabIndex = 1;
            // 
            // tabPedidos
            // 
            tabPedidos.BackColor = Color.White;
            tabPedidos.Controls.Add(dgvReportePedidos);
            tabPedidos.Controls.Add(pnlFiltroPed);
            tabPedidos.Location = new Point(4, 26);
            tabPedidos.Name = "tabPedidos";
            tabPedidos.Padding = new Padding(12);
            tabPedidos.Size = new Size(932, 494);
            tabPedidos.TabIndex = 4;
            tabPedidos.Text = "Pedidos por Fecha y Estado";
            // 
            // pnlFiltroPed
            // 
            pnlFiltroPed.Controls.Add(cboEstadoPed);
            pnlFiltroPed.Controls.Add(lblEstadoPed);
            pnlFiltroPed.Controls.Add(dtpHastaPed);
            pnlFiltroPed.Controls.Add(lblHastaPed);
            pnlFiltroPed.Controls.Add(dtpDesdePed);
            pnlFiltroPed.Controls.Add(lblDesdePed);
            pnlFiltroPed.Dock = DockStyle.Top;
            pnlFiltroPed.Location = new Point(12, 12);
            pnlFiltroPed.Name = "pnlFiltroPed";
            pnlFiltroPed.Size = new Size(908, 44);
            pnlFiltroPed.TabIndex = 0;
            // 
            // lblDesdePed
            // 
            lblDesdePed.AutoSize = true;
            lblDesdePed.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDesdePed.Location = new Point(0, 12);
            lblDesdePed.Name = "lblDesdePed";
            lblDesdePed.Size = new Size(48, 15);
            lblDesdePed.TabIndex = 0;
            lblDesdePed.Text = "Desde:";
            // 
            // dtpDesdePed
            // 
            dtpDesdePed.Format = DateTimePickerFormat.Short;
            dtpDesdePed.Location = new Point(54, 8);
            dtpDesdePed.Name = "dtpDesdePed";
            dtpDesdePed.Size = new Size(124, 24);
            dtpDesdePed.TabIndex = 1;
            dtpDesdePed.ValueChanged += FiltroPedidos_Changed;
            // 
            // lblHastaPed
            // 
            lblHastaPed.AutoSize = true;
            lblHastaPed.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHastaPed.Location = new Point(194, 12);
            lblHastaPed.Name = "lblHastaPed";
            lblHastaPed.Size = new Size(46, 15);
            lblHastaPed.TabIndex = 2;
            lblHastaPed.Text = "Hasta:";
            // 
            // dtpHastaPed
            // 
            dtpHastaPed.Format = DateTimePickerFormat.Short;
            dtpHastaPed.Location = new Point(246, 8);
            dtpHastaPed.Name = "dtpHastaPed";
            dtpHastaPed.Size = new Size(124, 24);
            dtpHastaPed.TabIndex = 3;
            dtpHastaPed.ValueChanged += FiltroPedidos_Changed;
            // 
            // lblEstadoPed
            // 
            lblEstadoPed.AutoSize = true;
            lblEstadoPed.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEstadoPed.Location = new Point(388, 12);
            lblEstadoPed.Name = "lblEstadoPed";
            lblEstadoPed.Size = new Size(51, 15);
            lblEstadoPed.TabIndex = 4;
            lblEstadoPed.Text = "Estado:";
            // 
            // cboEstadoPed
            // 
            cboEstadoPed.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstadoPed.Items.AddRange(new object[] { "Todos", "Recibido", "En Cocina", "En Camino", "Entregado", "Cancelado" });
            cboEstadoPed.Location = new Point(445, 8);
            cboEstadoPed.Name = "cboEstadoPed";
            cboEstadoPed.Size = new Size(165, 24);
            cboEstadoPed.TabIndex = 5;
            cboEstadoPed.SelectedIndexChanged += FiltroPedidos_Changed;
            // 
            // dgvReportePedidos
            // 
            dgvReportePedidos.AllowUserToAddRows = false;
            dgvReportePedidos.AllowUserToDeleteRows = false;
            dgvReportePedidos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReportePedidos.BackgroundColor = Color.White;
            dgvReportePedidos.BorderStyle = BorderStyle.None;
            dgvReportePedidos.Dock = DockStyle.Fill;
            dgvReportePedidos.Location = new Point(12, 56);
            dgvReportePedidos.Name = "dgvReportePedidos";
            dgvReportePedidos.ReadOnly = true;
            dgvReportePedidos.RowHeadersVisible = false;
            dgvReportePedidos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReportePedidos.Size = new Size(908, 426);
            dgvReportePedidos.TabIndex = 1;
            // 
            // pnlLoading
            // 
            pnlLoading.BackColor = Color.FromArgb(241, 245, 249);
            pnlLoading.Controls.Add(pbLoading);
            pnlLoading.Controls.Add(lblLoading);
            pnlLoading.Dock = DockStyle.Fill;
            pnlLoading.Location = new Point(0, 0);
            pnlLoading.Name = "pnlLoading";
            pnlLoading.Size = new Size(940, 580);
            pnlLoading.TabIndex = 2;
            pnlLoading.Visible = false;
            // 
            // lblLoading
            // 
            lblLoading.Anchor = AnchorStyles.None;
            lblLoading.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLoading.ForeColor = Color.FromArgb(15, 23, 42);
            lblLoading.Location = new Point(270, 240);
            lblLoading.Name = "lblLoading";
            lblLoading.Size = new Size(400, 26);
            lblLoading.TabIndex = 0;
            lblLoading.Text = "Generando reportes...";
            lblLoading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pbLoading
            // 
            pbLoading.Anchor = AnchorStyles.None;
            pbLoading.Location = new Point(270, 276);
            pbLoading.MarqueeAnimationSpeed = 30;
            pbLoading.Name = "pbLoading";
            pbLoading.Size = new Size(400, 24);
            pbLoading.Style = ProgressBarStyle.Marquee;
            pbLoading.TabIndex = 1;
            // 
            // FrmReportesOcupacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(940, 580);
            Controls.Add(tabControl);
            Controls.Add(pnlTop);
            Controls.Add(pnlLoading);
            Name = "FrmReportesOcupacion";
            Text = "Reportes";
            Load += FrmReportesOcupacion_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTop).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAnio).EndInit();
            tabControl.ResumeLayout(false);
            tabOcupacion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOcupacion).EndInit();
            tabIngresos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvIngresos).EndInit();
            tabPlatillos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPlatillos).EndInit();
            tabReservaciones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReporteReservas).EndInit();
            pnlFiltroRes.ResumeLayout(false);
            pnlFiltroRes.PerformLayout();
            tabPedidos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReportePedidos).EndInit();
            pnlFiltroPed.ResumeLayout(false);
            pnlFiltroPed.PerformLayout();
            pnlLoading.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop = null!;
        private Label lblAnio = null!;
        private NumericUpDown numAnio = null!;
        private Label lblTop = null!;
        private NumericUpDown numTop = null!;
        private Button btnGenerar = null!;
        private Button btnExportar = null!;
        private TabControl tabControl = null!;
        private TabPage tabOcupacion = null!;
        private DataGridView dgvOcupacion = null!;
        private TabPage tabIngresos = null!;
        private DataGridView dgvIngresos = null!;
        private TabPage tabPlatillos = null!;
        private DataGridView dgvPlatillos = null!;
        private TabPage tabReservaciones = null!;
        private Panel pnlFiltroRes = null!;
        private Label lblDesdeRes = null!;
        private DateTimePicker dtpDesdeRes = null!;
        private Label lblHastaRes = null!;
        private DateTimePicker dtpHastaRes = null!;
        private Label lblEstadoRes = null!;
        private ComboBox cboEstadoRes = null!;
        private DataGridView dgvReporteReservas = null!;
        private TabPage tabPedidos = null!;
        private Panel pnlFiltroPed = null!;
        private Label lblDesdePed = null!;
        private DateTimePicker dtpDesdePed = null!;
        private Label lblHastaPed = null!;
        private DateTimePicker dtpHastaPed = null!;
        private Label lblEstadoPed = null!;
        private ComboBox cboEstadoPed = null!;
        private DataGridView dgvReportePedidos = null!;
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
    }
}
