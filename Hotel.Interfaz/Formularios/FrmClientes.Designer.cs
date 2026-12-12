namespace Hotel.Interfaz.Formularios
{
    partial class FrmClientes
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
            dgvClientes = new DataGridView();
            pnlBuscar = new Panel();
            btnTodos = new Button();
            btnBuscar = new Button();
            txtBuscar = new TextBox();
            pnlForm = new Panel();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            btnActualizar = new Button();
            btnGuardar = new Button();
            numDescuento = new NumericUpDown();
            chkFrecuente = new CheckBox();
            txtPreferencias = new TextBox();
            lblPref = new Label();
            txtEmergencia = new TextBox();
            lblEmerg = new Label();
            txtTelefono = new TextBox();
            lblTel = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            dtpNacimiento = new DateTimePicker();
            lblNac = new Label();
            txtNacionalidad = new TextBox();
            lblNacPais = new Label();
            txtApellidos = new TextBox();
            lblApellidos = new Label();
            txtNombres = new TextBox();
            lblNombres = new Label();
            txtNumDoc = new TextBox();
            lblNumDoc = new Label();
            cboTipoDoc = new ComboBox();
            lblTipoDoc = new Label();
            lblFormTit = new Label();
            pnlLoading = new Panel();
            pbLoading = new ProgressBar();
            lblLoading = new Label();
            pnlSplit.SuspendLayout();
            pnlTabla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            pnlBuscar.SuspendLayout();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDescuento).BeginInit();
            pnlLoading.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSplit
            // 
            pnlSplit.ColumnCount = 2;
            pnlSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            pnlSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            pnlSplit.Controls.Add(pnlTabla, 0, 0);
            pnlSplit.Controls.Add(pnlForm, 1, 0);
            pnlSplit.Dock = DockStyle.Fill;
            pnlSplit.Location = new Point(0, 0);
            pnlSplit.Name = "pnlSplit";
            pnlSplit.RowCount = 1;
            pnlSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlSplit.Size = new Size(960, 620);
            pnlSplit.TabIndex = 0;
            // 
            // pnlTabla
            // 
            pnlTabla.BackColor = Color.White;
            pnlTabla.BorderStyle = BorderStyle.FixedSingle;
            pnlTabla.Controls.Add(dgvClientes);
            pnlTabla.Controls.Add(pnlBuscar);
            pnlTabla.Dock = DockStyle.Fill;
            pnlTabla.Location = new Point(0, 0);
            pnlTabla.Margin = new Padding(0, 0, 10, 0);
            pnlTabla.Name = "pnlTabla";
            pnlTabla.Padding = new Padding(14);
            pnlTabla.Size = new Size(585, 620);
            pnlTabla.TabIndex = 0;
            // 
            // pnlBuscar
            // 
            pnlBuscar.Controls.Add(btnTodos);
            pnlBuscar.Controls.Add(btnBuscar);
            pnlBuscar.Controls.Add(txtBuscar);
            pnlBuscar.Dock = DockStyle.Top;
            pnlBuscar.Location = new Point(14, 14);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Size = new Size(555, 44);
            pnlBuscar.TabIndex = 0;
            // 
            // txtBuscar
            // 
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Location = new Point(0, 8);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Buscar por nombre, documento o correo...";
            txtBuscar.Size = new Size(320, 23);
            txtBuscar.TabIndex = 0;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(37, 99, 235);
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(328, 4);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(96, 32);
            btnBuscar.TabIndex = 1;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnTodos
            // 
            btnTodos.BackColor = Color.White;
            btnTodos.Cursor = Cursors.Hand;
            btnTodos.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnTodos.FlatStyle = FlatStyle.Flat;
            btnTodos.Location = new Point(432, 4);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(100, 32);
            btnTodos.TabIndex = 2;
            btnTodos.Text = "↻ Ver todos";
            btnTodos.UseVisualStyleBackColor = false;
            btnTodos.Click += btnTodos_Click;
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.BackgroundColor = Color.White;
            dgvClientes.BorderStyle = BorderStyle.None;
            dgvClientes.Dock = DockStyle.Fill;
            dgvClientes.Location = new Point(14, 58);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(555, 546);
            dgvClientes.TabIndex = 1;
            dgvClientes.CellClick += dgvClientes_CellClick;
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
            pnlForm.Controls.Add(numDescuento);
            pnlForm.Controls.Add(chkFrecuente);
            pnlForm.Controls.Add(txtPreferencias);
            pnlForm.Controls.Add(lblPref);
            pnlForm.Controls.Add(txtEmergencia);
            pnlForm.Controls.Add(lblEmerg);
            pnlForm.Controls.Add(txtTelefono);
            pnlForm.Controls.Add(lblTel);
            pnlForm.Controls.Add(txtEmail);
            pnlForm.Controls.Add(lblEmail);
            pnlForm.Controls.Add(dtpNacimiento);
            pnlForm.Controls.Add(lblNac);
            pnlForm.Controls.Add(txtNacionalidad);
            pnlForm.Controls.Add(lblNacPais);
            pnlForm.Controls.Add(txtApellidos);
            pnlForm.Controls.Add(lblApellidos);
            pnlForm.Controls.Add(txtNombres);
            pnlForm.Controls.Add(lblNombres);
            pnlForm.Controls.Add(txtNumDoc);
            pnlForm.Controls.Add(lblNumDoc);
            pnlForm.Controls.Add(cboTipoDoc);
            pnlForm.Controls.Add(lblTipoDoc);
            pnlForm.Controls.Add(lblFormTit);
            pnlForm.Dock = DockStyle.Fill;
            pnlForm.Location = new Point(595, 0);
            pnlForm.Margin = new Padding(0);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(365, 620);
            pnlForm.TabIndex = 1;
            // 
            // lblFormTit
            // 
            lblFormTit.AutoSize = true;
            lblFormTit.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormTit.Location = new Point(16, 12);
            lblFormTit.Name = "lblFormTit";
            lblFormTit.Size = new Size(135, 20);
            lblFormTit.TabIndex = 0;
            lblFormTit.Text = "Ficha del Cliente";
            // 
            // lblTipoDoc
            // 
            lblTipoDoc.AutoSize = true;
            lblTipoDoc.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTipoDoc.Location = new Point(16, 40);
            lblTipoDoc.Name = "lblTipoDoc";
            lblTipoDoc.Size = new Size(112, 15);
            lblTipoDoc.TabIndex = 1;
            lblTipoDoc.Text = "Tipo de documento";
            // 
            // cboTipoDoc
            // 
            cboTipoDoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoDoc.Items.AddRange(new object[] { "Cédula", "Pasaporte", "DNI", "DIMEX" });
            cboTipoDoc.Location = new Point(16, 58);
            cboTipoDoc.Name = "cboTipoDoc";
            cboTipoDoc.Size = new Size(140, 23);
            cboTipoDoc.TabIndex = 2;
            // 
            // lblNumDoc
            // 
            lblNumDoc.AutoSize = true;
            lblNumDoc.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblNumDoc.Location = new Point(166, 40);
            lblNumDoc.Name = "lblNumDoc";
            lblNumDoc.Size = new Size(118, 15);
            lblNumDoc.TabIndex = 3;
            lblNumDoc.Text = "Núm. documento *";
            // 
            // txtNumDoc
            // 
            txtNumDoc.BorderStyle = BorderStyle.FixedSingle;
            txtNumDoc.Location = new Point(166, 58);
            txtNumDoc.MaxLength = 30;
            txtNumDoc.Name = "txtNumDoc";
            txtNumDoc.Size = new Size(168, 23);
            txtNumDoc.TabIndex = 4;
            // 
            // lblNombres
            // 
            lblNombres.AutoSize = true;
            lblNombres.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblNombres.Location = new Point(16, 90);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(68, 15);
            lblNombres.TabIndex = 5;
            lblNombres.Text = "Nombres *";
            // 
            // txtNombres
            // 
            txtNombres.BorderStyle = BorderStyle.FixedSingle;
            txtNombres.Location = new Point(16, 108);
            txtNombres.MaxLength = 100;
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(318, 23);
            txtNombres.TabIndex = 6;
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblApellidos.Location = new Point(16, 138);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(70, 15);
            lblApellidos.TabIndex = 7;
            lblApellidos.Text = "Apellidos *";
            // 
            // txtApellidos
            // 
            txtApellidos.BorderStyle = BorderStyle.FixedSingle;
            txtApellidos.Location = new Point(16, 156);
            txtApellidos.MaxLength = 100;
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(318, 23);
            txtApellidos.TabIndex = 8;
            // 
            // lblNacPais
            // 
            lblNacPais.AutoSize = true;
            lblNacPais.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblNacPais.Location = new Point(16, 186);
            lblNacPais.Name = "lblNacPais";
            lblNacPais.Size = new Size(80, 15);
            lblNacPais.TabIndex = 9;
            lblNacPais.Text = "Nacionalidad";
            // 
            // txtNacionalidad
            // 
            txtNacionalidad.BorderStyle = BorderStyle.FixedSingle;
            txtNacionalidad.Location = new Point(16, 204);
            txtNacionalidad.MaxLength = 60;
            txtNacionalidad.Name = "txtNacionalidad";
            txtNacionalidad.Size = new Size(155, 23);
            txtNacionalidad.TabIndex = 10;
            txtNacionalidad.Text = "Costarricense";
            // 
            // lblNac
            // 
            lblNac.AutoSize = true;
            lblNac.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblNac.Location = new Point(180, 186);
            lblNac.Name = "lblNac";
            lblNac.Size = new Size(105, 15);
            lblNac.TabIndex = 11;
            lblNac.Text = "Fecha nacimiento";
            // 
            // dtpNacimiento
            // 
            dtpNacimiento.Format = DateTimePickerFormat.Short;
            dtpNacimiento.Location = new Point(180, 204);
            dtpNacimiento.Name = "dtpNacimiento";
            dtpNacimiento.Size = new Size(154, 23);
            dtpNacimiento.TabIndex = 12;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblEmail.Location = new Point(16, 234);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(118, 15);
            lblEmail.TabIndex = 13;
            lblEmail.Text = "Correo electrónico *";
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Location = new Point(16, 252);
            txtEmail.MaxLength = 150;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(318, 23);
            txtEmail.TabIndex = 14;
            // 
            // lblTel
            // 
            lblTel.AutoSize = true;
            lblTel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTel.Location = new Point(16, 282);
            lblTel.Name = "lblTel";
            lblTel.Size = new Size(70, 15);
            lblTel.TabIndex = 15;
            lblTel.Text = "Teléfono *";
            // 
            // txtTelefono
            // 
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.Location = new Point(16, 300);
            txtTelefono.MaxLength = 30;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(154, 23);
            txtTelefono.TabIndex = 16;
            // 
            // lblEmerg
            // 
            lblEmerg.AutoSize = true;
            lblEmerg.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblEmerg.Location = new Point(180, 282);
            lblEmerg.Name = "lblEmerg";
            lblEmerg.Size = new Size(92, 15);
            lblEmerg.TabIndex = 17;
            lblEmerg.Text = "Tel. emergencia";
            // 
            // txtEmergencia
            // 
            txtEmergencia.BorderStyle = BorderStyle.FixedSingle;
            txtEmergencia.Location = new Point(180, 300);
            txtEmergencia.MaxLength = 30;
            txtEmergencia.Name = "txtEmergencia";
            txtEmergencia.Size = new Size(154, 23);
            txtEmergencia.TabIndex = 18;
            // 
            // lblPref
            // 
            lblPref.AutoSize = true;
            lblPref.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblPref.Location = new Point(16, 330);
            lblPref.Name = "lblPref";
            lblPref.Size = new Size(155, 15);
            lblPref.TabIndex = 19;
            lblPref.Text = "Preferencias de habitación";
            // 
            // txtPreferencias
            // 
            txtPreferencias.BorderStyle = BorderStyle.FixedSingle;
            txtPreferencias.Location = new Point(16, 348);
            txtPreferencias.MaxLength = 250;
            txtPreferencias.Name = "txtPreferencias";
            txtPreferencias.Size = new Size(318, 23);
            txtPreferencias.TabIndex = 20;
            // 
            // chkFrecuente
            // 
            chkFrecuente.AutoSize = true;
            chkFrecuente.Location = new Point(16, 384);
            chkFrecuente.Name = "chkFrecuente";
            chkFrecuente.Size = new Size(118, 19);
            chkFrecuente.TabIndex = 21;
            chkFrecuente.Text = "Cliente frecuente";
            // 
            // numDescuento
            // 
            numDescuento.DecimalPlaces = 2;
            numDescuento.Location = new Point(180, 382);
            numDescuento.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numDescuento.Name = "numDescuento";
            numDescuento.Size = new Size(154, 23);
            numDescuento.TabIndex = 22;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(37, 99, 235);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(16, 422);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(154, 36);
            btnGuardar.TabIndex = 23;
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
            btnActualizar.Location = new Point(180, 422);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(154, 36);
            btnActualizar.TabIndex = 24;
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
            btnLimpiar.Location = new Point(16, 466);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(154, 34);
            btnLimpiar.TabIndex = 25;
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
            btnEliminar.Location = new Point(180, 466);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(154, 34);
            btnEliminar.TabIndex = 26;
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
            lblLoading.Text = "Cargando clientes...";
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
            // FrmClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(960, 620);
            Controls.Add(pnlSplit);
            Controls.Add(pnlLoading);
            Name = "FrmClientes";
            Text = "Gestión de Clientes";
            Load += FrmClientes_Load;
            pnlSplit.ResumeLayout(false);
            pnlTabla.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDescuento).EndInit();
            pnlLoading.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel pnlSplit = null!;
        private Panel pnlTabla = null!;
        private Panel pnlBuscar = null!;
        private TextBox txtBuscar = null!;
        private Button btnBuscar = null!;
        private Button btnTodos = null!;
        private DataGridView dgvClientes = null!;
        private Panel pnlForm = null!;
        private Label lblFormTit = null!;
        private Label lblTipoDoc = null!;
        private ComboBox cboTipoDoc = null!;
        private Label lblNumDoc = null!;
        private TextBox txtNumDoc = null!;
        private Label lblNombres = null!;
        private TextBox txtNombres = null!;
        private Label lblApellidos = null!;
        private TextBox txtApellidos = null!;
        private Label lblNacPais = null!;
        private TextBox txtNacionalidad = null!;
        private Label lblNac = null!;
        private DateTimePicker dtpNacimiento = null!;
        private Label lblEmail = null!;
        private TextBox txtEmail = null!;
        private Label lblTel = null!;
        private TextBox txtTelefono = null!;
        private Label lblEmerg = null!;
        private TextBox txtEmergencia = null!;
        private Label lblPref = null!;
        private TextBox txtPreferencias = null!;
        private CheckBox chkFrecuente = null!;
        private NumericUpDown numDescuento = null!;
        private Button btnGuardar = null!;
        private Button btnActualizar = null!;
        private Button btnLimpiar = null!;
        private Button btnEliminar = null!;
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
    }
}
