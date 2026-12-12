namespace Hotel.Interfaz.Formularios
{
    partial class FrmDashboardAdmin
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
            pnlKpis = new TableLayoutPanel();
            cardKpi1 = new Panel();
            lblDisponibles = new Label();
            lblTitKpi1 = new Label();
            cardKpi2 = new Panel();
            lblOcupadas = new Label();
            lblTitKpi2 = new Label();
            cardKpi3 = new Panel();
            lblLimpieza = new Label();
            lblTitKpi3 = new Label();
            cardKpi4 = new Panel();
            lblIngresos = new Label();
            lblTitKpi4 = new Label();
            pnlAcciones = new FlowLayoutPanel();
            btnNuevaReserva = new Button();
            btnCheckInOut = new Button();
            btnMapaHab = new Button();
            btnReportes = new Button();
            btnRefrescar = new Button();
            pnlTabla = new Panel();
            dgvRecientes = new DataGridView();
            lblRecientes = new Label();
            pnlLoading = new Panel();
            pbLoading = new ProgressBar();
            lblLoading = new Label();
            pnlKpis.SuspendLayout();
            cardKpi1.SuspendLayout();
            cardKpi2.SuspendLayout();
            cardKpi3.SuspendLayout();
            cardKpi4.SuspendLayout();
            pnlAcciones.SuspendLayout();
            pnlTabla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecientes).BeginInit();
            pnlLoading.SuspendLayout();
            SuspendLayout();
            // 
            // pnlKpis
            // 
            pnlKpis.ColumnCount = 4;
            pnlKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlKpis.Controls.Add(cardKpi1, 0, 0);
            pnlKpis.Controls.Add(cardKpi2, 1, 0);
            pnlKpis.Controls.Add(cardKpi3, 2, 0);
            pnlKpis.Controls.Add(cardKpi4, 3, 0);
            pnlKpis.Dock = DockStyle.Top;
            pnlKpis.Location = new Point(0, 0);
            pnlKpis.Name = "pnlKpis";
            pnlKpis.RowCount = 1;
            pnlKpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlKpis.Size = new Size(940, 112);
            pnlKpis.TabIndex = 0;
            // 
            // cardKpi1
            // 
            cardKpi1.BackColor = Color.White;
            cardKpi1.BorderStyle = BorderStyle.FixedSingle;
            cardKpi1.Controls.Add(lblDisponibles);
            cardKpi1.Controls.Add(lblTitKpi1);
            cardKpi1.Dock = DockStyle.Fill;
            cardKpi1.Location = new Point(0, 0);
            cardKpi1.Margin = new Padding(0, 0, 10, 8);
            cardKpi1.Name = "cardKpi1";
            cardKpi1.Size = new Size(225, 104);
            cardKpi1.TabIndex = 0;
            // 
            // lblTitKpi1
            // 
            lblTitKpi1.AutoSize = true;
            lblTitKpi1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTitKpi1.ForeColor = Color.FromArgb(22, 163, 74);
            lblTitKpi1.Location = new Point(14, 14);
            lblTitKpi1.Name = "lblTitKpi1";
            lblTitKpi1.Size = new Size(140, 15);
            lblTitKpi1.TabIndex = 0;
            lblTitKpi1.Text = "HAB. DISPONIBLES";
            // 
            // lblDisponibles
            // 
            lblDisponibles.AutoSize = true;
            lblDisponibles.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblDisponibles.ForeColor = Color.FromArgb(15, 23, 42);
            lblDisponibles.Location = new Point(12, 38);
            lblDisponibles.Name = "lblDisponibles";
            lblDisponibles.Size = new Size(34, 41);
            lblDisponibles.TabIndex = 1;
            lblDisponibles.Text = "0";
            // 
            // cardKpi2
            // 
            cardKpi2.BackColor = Color.White;
            cardKpi2.BorderStyle = BorderStyle.FixedSingle;
            cardKpi2.Controls.Add(lblOcupadas);
            cardKpi2.Controls.Add(lblTitKpi2);
            cardKpi2.Dock = DockStyle.Fill;
            cardKpi2.Location = new Point(238, 0);
            cardKpi2.Margin = new Padding(3, 0, 10, 8);
            cardKpi2.Name = "cardKpi2";
            cardKpi2.Size = new Size(222, 104);
            cardKpi2.TabIndex = 1;
            // 
            // lblTitKpi2
            // 
            lblTitKpi2.AutoSize = true;
            lblTitKpi2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTitKpi2.ForeColor = Color.FromArgb(220, 38, 38);
            lblTitKpi2.Location = new Point(14, 14);
            lblTitKpi2.Name = "lblTitKpi2";
            lblTitKpi2.Size = new Size(125, 15);
            lblTitKpi2.TabIndex = 0;
            lblTitKpi2.Text = "HAB. OCUPADAS";
            // 
            // lblOcupadas
            // 
            lblOcupadas.AutoSize = true;
            lblOcupadas.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblOcupadas.ForeColor = Color.FromArgb(15, 23, 42);
            lblOcupadas.Location = new Point(12, 38);
            lblOcupadas.Name = "lblOcupadas";
            lblOcupadas.Size = new Size(34, 41);
            lblOcupadas.TabIndex = 1;
            lblOcupadas.Text = "0";
            // 
            // cardKpi3
            // 
            cardKpi3.BackColor = Color.White;
            cardKpi3.BorderStyle = BorderStyle.FixedSingle;
            cardKpi3.Controls.Add(lblLimpieza);
            cardKpi3.Controls.Add(lblTitKpi3);
            cardKpi3.Dock = DockStyle.Fill;
            cardKpi3.Location = new Point(473, 0);
            cardKpi3.Margin = new Padding(3, 0, 10, 8);
            cardKpi3.Name = "cardKpi3";
            cardKpi3.Size = new Size(222, 104);
            cardKpi3.TabIndex = 2;
            // 
            // lblTitKpi3
            // 
            lblTitKpi3.AutoSize = true;
            lblTitKpi3.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTitKpi3.ForeColor = Color.FromArgb(217, 119, 6);
            lblTitKpi3.Location = new Point(14, 14);
            lblTitKpi3.Name = "lblTitKpi3";
            lblTitKpi3.Size = new Size(110, 15);
            lblTitKpi3.TabIndex = 0;
            lblTitKpi3.Text = "EN LIMPIEZA";
            // 
            // lblLimpieza
            // 
            lblLimpieza.AutoSize = true;
            lblLimpieza.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblLimpieza.ForeColor = Color.FromArgb(15, 23, 42);
            lblLimpieza.Location = new Point(12, 38);
            lblLimpieza.Name = "lblLimpieza";
            lblLimpieza.Size = new Size(34, 41);
            lblLimpieza.TabIndex = 1;
            lblLimpieza.Text = "0";
            // 
            // cardKpi4
            // 
            cardKpi4.BackColor = Color.White;
            cardKpi4.BorderStyle = BorderStyle.FixedSingle;
            cardKpi4.Controls.Add(lblIngresos);
            cardKpi4.Controls.Add(lblTitKpi4);
            cardKpi4.Dock = DockStyle.Fill;
            cardKpi4.Location = new Point(708, 0);
            cardKpi4.Margin = new Padding(3, 0, 0, 8);
            cardKpi4.Name = "cardKpi4";
            cardKpi4.Size = new Size(232, 104);
            cardKpi4.TabIndex = 3;
            // 
            // lblTitKpi4
            // 
            lblTitKpi4.AutoSize = true;
            lblTitKpi4.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTitKpi4.ForeColor = Color.FromArgb(37, 99, 235);
            lblTitKpi4.Location = new Point(14, 14);
            lblTitKpi4.Name = "lblTitKpi4";
            lblTitKpi4.Size = new Size(155, 15);
            lblTitKpi4.TabIndex = 0;
            lblTitKpi4.Text = "INGRESOS CONFIRMADOS";
            // 
            // lblIngresos
            // 
            lblIngresos.AutoSize = true;
            lblIngresos.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblIngresos.ForeColor = Color.FromArgb(15, 23, 42);
            lblIngresos.Location = new Point(12, 40);
            lblIngresos.Name = "lblIngresos";
            lblIngresos.Size = new Size(80, 37);
            lblIngresos.TabIndex = 1;
            lblIngresos.Text = "₡0.00";
            // 
            // pnlAcciones
            // 
            pnlAcciones.Controls.Add(btnNuevaReserva);
            pnlAcciones.Controls.Add(btnCheckInOut);
            pnlAcciones.Controls.Add(btnMapaHab);
            pnlAcciones.Controls.Add(btnReportes);
            pnlAcciones.Controls.Add(btnRefrescar);
            pnlAcciones.Dock = DockStyle.Top;
            pnlAcciones.Location = new Point(0, 112);
            pnlAcciones.Name = "pnlAcciones";
            pnlAcciones.Padding = new Padding(0, 8, 0, 8);
            pnlAcciones.Size = new Size(940, 56);
            pnlAcciones.TabIndex = 1;
            // 
            // btnNuevaReserva
            // 
            btnNuevaReserva.BackColor = Color.FromArgb(37, 99, 235);
            btnNuevaReserva.Cursor = Cursors.Hand;
            btnNuevaReserva.FlatAppearance.BorderSize = 0;
            btnNuevaReserva.FlatStyle = FlatStyle.Flat;
            btnNuevaReserva.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNuevaReserva.ForeColor = Color.White;
            btnNuevaReserva.Location = new Point(3, 11);
            btnNuevaReserva.Name = "btnNuevaReserva";
            btnNuevaReserva.Size = new Size(170, 36);
            btnNuevaReserva.TabIndex = 0;
            btnNuevaReserva.Text = "+ Nueva Reservación";
            btnNuevaReserva.UseVisualStyleBackColor = false;
            btnNuevaReserva.Click += btnNuevaReserva_Click;
            // 
            // btnCheckInOut
            // 
            btnCheckInOut.BackColor = Color.White;
            btnCheckInOut.Cursor = Cursors.Hand;
            btnCheckInOut.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCheckInOut.FlatStyle = FlatStyle.Flat;
            btnCheckInOut.Font = new Font("Segoe UI", 9.5F);
            btnCheckInOut.Location = new Point(179, 11);
            btnCheckInOut.Name = "btnCheckInOut";
            btnCheckInOut.Size = new Size(145, 36);
            btnCheckInOut.TabIndex = 1;
            btnCheckInOut.Text = "Check-In / Out";
            btnCheckInOut.UseVisualStyleBackColor = false;
            btnCheckInOut.Click += btnCheckInOut_Click;
            // 
            // btnMapaHab
            // 
            btnMapaHab.BackColor = Color.White;
            btnMapaHab.Cursor = Cursors.Hand;
            btnMapaHab.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnMapaHab.FlatStyle = FlatStyle.Flat;
            btnMapaHab.Font = new Font("Segoe UI", 9.5F);
            btnMapaHab.Location = new Point(330, 11);
            btnMapaHab.Name = "btnMapaHab";
            btnMapaHab.Size = new Size(160, 36);
            btnMapaHab.TabIndex = 2;
            btnMapaHab.Text = "Mapa Habitaciones";
            btnMapaHab.UseVisualStyleBackColor = false;
            btnMapaHab.Click += btnMapaHab_Click;
            // 
            // btnReportes
            // 
            btnReportes.BackColor = Color.White;
            btnReportes.Cursor = Cursors.Hand;
            btnReportes.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.Font = new Font("Segoe UI", 9.5F);
            btnReportes.Location = new Point(496, 11);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(130, 36);
            btnReportes.TabIndex = 3;
            btnReportes.Text = "Ver Reportes";
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += btnReportes_Click;
            // 
            // btnRefrescar
            // 
            btnRefrescar.BackColor = Color.White;
            btnRefrescar.Cursor = Cursors.Hand;
            btnRefrescar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefrescar.FlatStyle = FlatStyle.Flat;
            btnRefrescar.Font = new Font("Segoe UI", 9.5F);
            btnRefrescar.Location = new Point(632, 11);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(120, 36);
            btnRefrescar.TabIndex = 4;
            btnRefrescar.Text = "↻ Actualizar";
            btnRefrescar.UseVisualStyleBackColor = false;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // pnlTabla
            // 
            pnlTabla.BackColor = Color.White;
            pnlTabla.BorderStyle = BorderStyle.FixedSingle;
            pnlTabla.Controls.Add(dgvRecientes);
            pnlTabla.Controls.Add(lblRecientes);
            pnlTabla.Dock = DockStyle.Fill;
            pnlTabla.Location = new Point(0, 168);
            pnlTabla.Name = "pnlTabla";
            pnlTabla.Padding = new Padding(14);
            pnlTabla.Size = new Size(940, 412);
            pnlTabla.TabIndex = 2;
            // 
            // lblRecientes
            // 
            lblRecientes.Dock = DockStyle.Top;
            lblRecientes.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRecientes.ForeColor = Color.FromArgb(15, 23, 42);
            lblRecientes.Location = new Point(14, 14);
            lblRecientes.Name = "lblRecientes";
            lblRecientes.Size = new Size(910, 30);
            lblRecientes.TabIndex = 0;
            lblRecientes.Text = "Reservaciones recientes";
            // 
            // dgvRecientes
            // 
            dgvRecientes.AllowUserToAddRows = false;
            dgvRecientes.AllowUserToDeleteRows = false;
            dgvRecientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecientes.BackgroundColor = Color.White;
            dgvRecientes.BorderStyle = BorderStyle.None;
            dgvRecientes.ColumnHeadersHeight = 36;
            dgvRecientes.Dock = DockStyle.Fill;
            dgvRecientes.Location = new Point(14, 44);
            dgvRecientes.Name = "dgvRecientes";
            dgvRecientes.ReadOnly = true;
            dgvRecientes.RowHeadersVisible = false;
            dgvRecientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecientes.Size = new Size(910, 352);
            dgvRecientes.TabIndex = 1;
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
            pnlLoading.TabIndex = 3;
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
            lblLoading.Text = "Cargando indicadores del hotel...";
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
            // FrmDashboardAdmin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(940, 580);
            Controls.Add(pnlTabla);
            Controls.Add(pnlAcciones);
            Controls.Add(pnlKpis);
            Controls.Add(pnlLoading);
            Name = "FrmDashboardAdmin";
            Text = "Dashboard Administrador";
            Load += FrmDashboardAdmin_Load;
            pnlKpis.ResumeLayout(false);
            cardKpi1.ResumeLayout(false);
            cardKpi1.PerformLayout();
            cardKpi2.ResumeLayout(false);
            cardKpi2.PerformLayout();
            cardKpi3.ResumeLayout(false);
            cardKpi3.PerformLayout();
            cardKpi4.ResumeLayout(false);
            cardKpi4.PerformLayout();
            pnlAcciones.ResumeLayout(false);
            pnlTabla.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecientes).EndInit();
            pnlLoading.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel pnlKpis = null!;
        private Panel cardKpi1 = null!;
        private Label lblTitKpi1 = null!;
        private Label lblDisponibles = null!;
        private Panel cardKpi2 = null!;
        private Label lblTitKpi2 = null!;
        private Label lblOcupadas = null!;
        private Panel cardKpi3 = null!;
        private Label lblTitKpi3 = null!;
        private Label lblLimpieza = null!;
        private Panel cardKpi4 = null!;
        private Label lblTitKpi4 = null!;
        private Label lblIngresos = null!;
        private FlowLayoutPanel pnlAcciones = null!;
        private Button btnNuevaReserva = null!;
        private Button btnCheckInOut = null!;
        private Button btnMapaHab = null!;
        private Button btnReportes = null!;
        private Button btnRefrescar = null!;
        private Panel pnlTabla = null!;
        private Label lblRecientes = null!;
        private DataGridView dgvRecientes = null!;
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
    }
}
