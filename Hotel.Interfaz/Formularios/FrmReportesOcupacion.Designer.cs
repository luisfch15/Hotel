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
            btnExportar.Text = "Exportar CSV (Excel)";
            btnExportar.UseVisualStyleBackColor = false;
            btnExportar.Click += btnExportar_Click;
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabOcupacion);
            tabControl.Controls.Add(tabIngresos);
            tabControl.Controls.Add(tabPlatillos);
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
            tabOcupacion.Text = "Ocupación por Mes (LINQ GroupBy)";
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
            tabIngresos.Text = "Ingresos por Período (LINQ Sum)";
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
            tabPlatillos.Text = "Platillos Más Solicitados (LINQ Take)";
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
            lblLoading.Text = "Generando reportes LINQ...";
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
            Text = "Reportes y Consultas LINQ";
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
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
    }
}
