namespace Hotel.Interfaz.Formularios
{
    partial class FrmTipoHabitacion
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
            pnlTabla = new Panel();
            dgvTipos = new DataGridView();
            pnlTopTabla = new Panel();
            btnRefrescar = new Button();
            lblTitTabla = new Label();
            pnlForm = new Panel();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            btnActualizar = new Button();
            btnGuardar = new Button();
            chkActivo = new CheckBox();
            numRecargo = new NumericUpDown();
            lblRecargo = new Label();
            numPrecio = new NumericUpDown();
            lblPrecio = new Label();
            numNinos = new NumericUpDown();
            lblNinos = new Label();
            numAdultos = new NumericUpDown();
            lblAdultos = new Label();
            txtDescripcion = new TextBox();
            lblDescripcion = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            lblFormTit = new Label();
            pnlLoading = new Panel();
            pbLoading = new ProgressBar();
            lblLoading = new Label();
            pnlSplit.SuspendLayout();
            pnlTabla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTipos).BeginInit();
            pnlTopTabla.SuspendLayout();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numRecargo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNinos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos).BeginInit();
            pnlLoading.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSplit
            // 
            pnlSplit.ColumnCount = 2;
            pnlSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            pnlSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            pnlSplit.Controls.Add(pnlTabla, 0, 0);
            pnlSplit.Controls.Add(pnlForm, 1, 0);
            pnlSplit.Dock = DockStyle.Fill;
            pnlSplit.Location = new Point(0, 0);
            pnlSplit.Name = "pnlSplit";
            pnlSplit.RowCount = 1;
            pnlSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlSplit.Size = new Size(940, 580);
            pnlSplit.TabIndex = 0;
            // 
            // pnlTabla
            // 
            pnlTabla.BackColor = Color.White;
            pnlTabla.BorderStyle = BorderStyle.FixedSingle;
            pnlTabla.Controls.Add(dgvTipos);
            pnlTabla.Controls.Add(pnlTopTabla);
            pnlTabla.Dock = DockStyle.Fill;
            pnlTabla.Location = new Point(0, 0);
            pnlTabla.Margin = new Padding(0, 0, 10, 0);
            pnlTabla.Name = "pnlTabla";
            pnlTabla.Padding = new Padding(14);
            pnlTabla.Size = new Size(591, 580);
            pnlTabla.TabIndex = 0;
            // 
            // pnlTopTabla
            // 
            pnlTopTabla.Controls.Add(btnRefrescar);
            pnlTopTabla.Controls.Add(lblTitTabla);
            pnlTopTabla.Dock = DockStyle.Top;
            pnlTopTabla.Location = new Point(14, 14);
            pnlTopTabla.Name = "pnlTopTabla";
            pnlTopTabla.Size = new Size(561, 40);
            pnlTopTabla.TabIndex = 0;
            // 
            // lblTitTabla
            // 
            lblTitTabla.AutoSize = true;
            lblTitTabla.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitTabla.Location = new Point(0, 8);
            lblTitTabla.Name = "lblTitTabla";
            lblTitTabla.Size = new Size(210, 20);
            lblTitTabla.TabIndex = 0;
            lblTitTabla.Text = "Catálogo de Tipos y Tarifas";
            // 
            // btnRefrescar
            // 
            btnRefrescar.BackColor = Color.White;
            btnRefrescar.Cursor = Cursors.Hand;
            btnRefrescar.Dock = DockStyle.Right;
            btnRefrescar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefrescar.FlatStyle = FlatStyle.Flat;
            btnRefrescar.Location = new Point(451, 0);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(110, 32);
            btnRefrescar.TabIndex = 1;
            btnRefrescar.Text = "↻ Actualizar";
            btnRefrescar.UseVisualStyleBackColor = false;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // dgvTipos
            // 
            dgvTipos.AllowUserToAddRows = false;
            dgvTipos.AllowUserToDeleteRows = false;
            dgvTipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTipos.BackgroundColor = Color.White;
            dgvTipos.BorderStyle = BorderStyle.None;
            dgvTipos.Dock = DockStyle.Fill;
            dgvTipos.Location = new Point(14, 54);
            dgvTipos.Name = "dgvTipos";
            dgvTipos.ReadOnly = true;
            dgvTipos.RowHeadersVisible = false;
            dgvTipos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTipos.Size = new Size(561, 510);
            dgvTipos.TabIndex = 1;
            dgvTipos.CellClick += dgvTipos_CellClick;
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
            pnlForm.Controls.Add(chkActivo);
            pnlForm.Controls.Add(numRecargo);
            pnlForm.Controls.Add(lblRecargo);
            pnlForm.Controls.Add(numPrecio);
            pnlForm.Controls.Add(lblPrecio);
            pnlForm.Controls.Add(numNinos);
            pnlForm.Controls.Add(lblNinos);
            pnlForm.Controls.Add(numAdultos);
            pnlForm.Controls.Add(lblAdultos);
            pnlForm.Controls.Add(txtDescripcion);
            pnlForm.Controls.Add(lblDescripcion);
            pnlForm.Controls.Add(txtNombre);
            pnlForm.Controls.Add(lblNombre);
            pnlForm.Controls.Add(lblFormTit);
            pnlForm.Dock = DockStyle.Fill;
            pnlForm.Location = new Point(601, 0);
            pnlForm.Margin = new Padding(0);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(339, 580);
            pnlForm.TabIndex = 1;
            // 
            // lblFormTit
            // 
            lblFormTit.AutoSize = true;
            lblFormTit.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormTit.Location = new Point(18, 16);
            lblFormTit.Name = "lblFormTit";
            lblFormTit.Size = new Size(215, 20);
            lblFormTit.TabIndex = 0;
            lblFormTit.Text = "Datos del Tipo de Habitación";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombre.Location = new Point(18, 50);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(160, 15);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre (Ej. Suite Ejecutiva)";
            // 
            // txtNombre
            // 
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Location = new Point(18, 70);
            txtNombre.MaxLength = 60;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(288, 23);
            txtNombre.TabIndex = 2;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDescripcion.Location = new Point(18, 102);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(76, 15);
            lblDescripcion.TabIndex = 3;
            lblDescripcion.Text = "Descripción";
            // 
            // txtDescripcion
            // 
            txtDescripcion.BorderStyle = BorderStyle.FixedSingle;
            txtDescripcion.Location = new Point(18, 122);
            txtDescripcion.MaxLength = 300;
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(288, 48);
            txtDescripcion.TabIndex = 4;
            // 
            // lblAdultos
            // 
            lblAdultos.AutoSize = true;
            lblAdultos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAdultos.Location = new Point(18, 180);
            lblAdultos.Name = "lblAdultos";
            lblAdultos.Size = new Size(155, 15);
            lblAdultos.TabIndex = 5;
            lblAdultos.Text = "Capacidad máxima adultos";
            // 
            // numAdultos
            // 
            numAdultos.Location = new Point(18, 200);
            numAdultos.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numAdultos.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numAdultos.Name = "numAdultos";
            numAdultos.Size = new Size(288, 23);
            numAdultos.TabIndex = 6;
            numAdultos.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // lblNinos
            // 
            lblNinos.AutoSize = true;
            lblNinos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNinos.Location = new Point(18, 232);
            lblNinos.Name = "lblNinos";
            lblNinos.Size = new Size(145, 15);
            lblNinos.TabIndex = 7;
            lblNinos.Text = "Capacidad máxima niños";
            // 
            // numNinos
            // 
            numNinos.Location = new Point(18, 252);
            numNinos.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numNinos.Name = "numNinos";
            numNinos.Size = new Size(288, 23);
            numNinos.TabIndex = 8;
            numNinos.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrecio.Location = new Point(18, 284);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(155, 15);
            lblPrecio.TabIndex = 9;
            lblPrecio.Text = "Precio base por noche (₡)";
            // 
            // numPrecio
            // 
            numPrecio.DecimalPlaces = 2;
            numPrecio.Location = new Point(18, 304);
            numPrecio.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numPrecio.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPrecio.Name = "numPrecio";
            numPrecio.Size = new Size(288, 23);
            numPrecio.TabIndex = 10;
            numPrecio.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRecargo.Location = new Point(18, 336);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(175, 15);
            lblRecargo.TabIndex = 11;
            lblRecargo.Text = "Recargo por persona extra (₡)";
            // 
            // numRecargo
            // 
            numRecargo.DecimalPlaces = 2;
            numRecargo.Location = new Point(18, 356);
            numRecargo.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numRecargo.Name = "numRecargo";
            numRecargo.Size = new Size(288, 23);
            numRecargo.TabIndex = 12;
            numRecargo.Value = new decimal(new int[] { 25, 0, 0, 0 });
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Location = new Point(18, 390);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(88, 19);
            chkActivo.TabIndex = 13;
            chkActivo.Text = "Tipo activo";
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(37, 99, 235);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(18, 424);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(140, 36);
            btnGuardar.TabIndex = 14;
            btnGuardar.Text = "Guardar";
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
            btnActualizar.Location = new Point(166, 424);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(140, 36);
            btnActualizar.TabIndex = 15;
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
            btnLimpiar.Location = new Point(18, 468);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(140, 34);
            btnLimpiar.TabIndex = 16;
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
            btnEliminar.Location = new Point(166, 468);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(140, 34);
            btnEliminar.TabIndex = 17;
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
            pnlLoading.Size = new Size(940, 580);
            pnlLoading.TabIndex = 1;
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
            lblLoading.Text = "Cargando tipos de habitación...";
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
            // FrmTipoHabitacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(940, 580);
            Controls.Add(pnlSplit);
            Controls.Add(pnlLoading);
            Name = "FrmTipoHabitacion";
            Text = "Tipos de Habitación";
            Load += FrmTipoHabitacion_Load;
            pnlSplit.ResumeLayout(false);
            pnlTabla.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTipos).EndInit();
            pnlTopTabla.ResumeLayout(false);
            pnlTopTabla.PerformLayout();
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numRecargo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNinos).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos).EndInit();
            pnlLoading.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel pnlSplit = null!;
        private Panel pnlTabla = null!;
        private Panel pnlTopTabla = null!;
        private Label lblTitTabla = null!;
        private Button btnRefrescar = null!;
        private DataGridView dgvTipos = null!;
        private Panel pnlForm = null!;
        private Label lblFormTit = null!;
        private Label lblNombre = null!;
        private TextBox txtNombre = null!;
        private Label lblDescripcion = null!;
        private TextBox txtDescripcion = null!;
        private Label lblAdultos = null!;
        private NumericUpDown numAdultos = null!;
        private Label lblNinos = null!;
        private NumericUpDown numNinos = null!;
        private Label lblPrecio = null!;
        private NumericUpDown numPrecio = null!;
        private Label lblRecargo = null!;
        private NumericUpDown numRecargo = null!;
        private CheckBox chkActivo = null!;
        private Button btnGuardar = null!;
        private Button btnActualizar = null!;
        private Button btnLimpiar = null!;
        private Button btnEliminar = null!;
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
    }
}
