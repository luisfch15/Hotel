namespace Hotel.Interfaz.Formularios
{
    partial class FrmPersonal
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
            tabPersonal = new TabPage();
            pnlSplitPersonal = new TableLayoutPanel();
            pnlTablaPersonal = new Panel();
            dgvUsuarios = new DataGridView();
            pnlFiltrosPersonal = new Panel();
            btnRefrescar = new Button();
            chkIncluirClientes = new CheckBox();
            txtBuscar = new TextBox();
            cboFiltroRol = new ComboBox();
            pnlFormPersonal = new Panel();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            btnActualizar = new Button();
            btnGuardar = new Button();
            chkActivo = new CheckBox();
            chkMostrarPass = new CheckBox();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsuario = new TextBox();
            lblUsuario = new Label();
            txtTelefono = new TextBox();
            lblTelefono = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtApellidos = new TextBox();
            lblApellidos = new Label();
            txtNombres = new TextBox();
            lblNombres = new Label();
            cboRol = new ComboBox();
            lblRol = new Label();
            lblFormTit = new Label();
            tabRoles = new TabPage();
            pnlSplitRoles = new TableLayoutPanel();
            pnlTablaRoles = new Panel();
            dgvRoles = new DataGridView();
            lblTitRoles = new Label();
            pnlFormRol = new Panel();
            btnLimpiarRol = new Button();
            btnActualizarRol = new Button();
            btnGuardarRol = new Button();
            chkRolActivo = new CheckBox();
            txtRolDesc = new TextBox();
            lblRolDesc = new Label();
            cboTipoInterfaz = new ComboBox();
            lblTipoInterfaz = new Label();
            txtRolNombre = new TextBox();
            lblRolNombre = new Label();
            lblFormRolTit = new Label();
            pnlLoading = new Panel();
            pbLoading = new ProgressBar();
            lblLoading = new Label();
            tabControl.SuspendLayout();
            tabPersonal.SuspendLayout();
            pnlSplitPersonal.SuspendLayout();
            pnlTablaPersonal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            pnlFiltrosPersonal.SuspendLayout();
            pnlFormPersonal.SuspendLayout();
            tabRoles.SuspendLayout();
            pnlSplitRoles.SuspendLayout();
            pnlTablaRoles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRoles).BeginInit();
            pnlFormRol.SuspendLayout();
            pnlLoading.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabPersonal);
            tabControl.Controls.Add(tabRoles);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Segoe UI", 9.5F);
            tabControl.Location = new Point(0, 0);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(960, 620);
            tabControl.TabIndex = 0;
            // 
            // tabPersonal
            // 
            tabPersonal.BackColor = Color.FromArgb(248, 250, 252);
            tabPersonal.Controls.Add(pnlSplitPersonal);
            tabPersonal.Location = new Point(4, 26);
            tabPersonal.Name = "tabPersonal";
            tabPersonal.Padding = new Padding(10);
            tabPersonal.Size = new Size(952, 590);
            tabPersonal.TabIndex = 0;
            tabPersonal.Text = "Cuentas de Personal";
            // 
            // pnlSplitPersonal
            // 
            pnlSplitPersonal.ColumnCount = 2;
            pnlSplitPersonal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            pnlSplitPersonal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            pnlSplitPersonal.Controls.Add(pnlTablaPersonal, 0, 0);
            pnlSplitPersonal.Controls.Add(pnlFormPersonal, 1, 0);
            pnlSplitPersonal.Dock = DockStyle.Fill;
            pnlSplitPersonal.Location = new Point(10, 10);
            pnlSplitPersonal.Name = "pnlSplitPersonal";
            pnlSplitPersonal.RowCount = 1;
            pnlSplitPersonal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlSplitPersonal.Size = new Size(932, 570);
            pnlSplitPersonal.TabIndex = 0;
            // 
            // pnlTablaPersonal
            // 
            pnlTablaPersonal.BackColor = Color.White;
            pnlTablaPersonal.BorderStyle = BorderStyle.FixedSingle;
            pnlTablaPersonal.Controls.Add(dgvUsuarios);
            pnlTablaPersonal.Controls.Add(pnlFiltrosPersonal);
            pnlTablaPersonal.Dock = DockStyle.Fill;
            pnlTablaPersonal.Location = new Point(0, 0);
            pnlTablaPersonal.Margin = new Padding(0, 0, 10, 0);
            pnlTablaPersonal.Name = "pnlTablaPersonal";
            pnlTablaPersonal.Padding = new Padding(12);
            pnlTablaPersonal.Size = new Size(549, 570);
            pnlTablaPersonal.TabIndex = 0;
            // 
            // pnlFiltrosPersonal
            // 
            pnlFiltrosPersonal.Controls.Add(btnRefrescar);
            pnlFiltrosPersonal.Controls.Add(chkIncluirClientes);
            pnlFiltrosPersonal.Controls.Add(txtBuscar);
            pnlFiltrosPersonal.Controls.Add(cboFiltroRol);
            pnlFiltrosPersonal.Dock = DockStyle.Top;
            pnlFiltrosPersonal.Location = new Point(12, 12);
            pnlFiltrosPersonal.Name = "pnlFiltrosPersonal";
            pnlFiltrosPersonal.Size = new Size(523, 74);
            pnlFiltrosPersonal.TabIndex = 0;
            // 
            // cboFiltroRol
            // 
            cboFiltroRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroRol.Location = new Point(0, 6);
            cboFiltroRol.Name = "cboFiltroRol";
            cboFiltroRol.Size = new Size(210, 24);
            cboFiltroRol.TabIndex = 0;
            cboFiltroRol.SelectedIndexChanged += cboFiltroRol_SelectedIndexChanged;
            // 
            // chkIncluirClientes
            // 
            chkIncluirClientes.AutoSize = true;
            chkIncluirClientes.Font = new Font("Segoe UI", 9F);
            chkIncluirClientes.Location = new Point(224, 9);
            chkIncluirClientes.Name = "chkIncluirClientes";
            chkIncluirClientes.Size = new Size(122, 19);
            chkIncluirClientes.TabIndex = 1;
            chkIncluirClientes.Text = "Incluir clientes";
            chkIncluirClientes.CheckedChanged += chkIncluirClientes_CheckedChanged;
            // 
            // btnRefrescar
            // 
            btnRefrescar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefrescar.BackColor = Color.White;
            btnRefrescar.Cursor = Cursors.Hand;
            btnRefrescar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefrescar.FlatStyle = FlatStyle.Flat;
            btnRefrescar.Location = new Point(413, 3);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(110, 30);
            btnRefrescar.TabIndex = 2;
            btnRefrescar.Text = "↻ Actualizar";
            btnRefrescar.UseVisualStyleBackColor = false;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // txtBuscar
            // 
            txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Location = new Point(0, 40);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Buscar por nombre, usuario, puesto o correo...";
            txtBuscar.Size = new Size(523, 24);
            txtBuscar.TabIndex = 3;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.BackgroundColor = Color.White;
            dgvUsuarios.BorderStyle = BorderStyle.None;
            dgvUsuarios.Dock = DockStyle.Fill;
            dgvUsuarios.Location = new Point(12, 86);
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.RowHeadersVisible = false;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new Size(523, 470);
            dgvUsuarios.TabIndex = 1;
            dgvUsuarios.CellClick += dgvUsuarios_CellClick;
            dgvUsuarios.CellFormatting += dgvUsuarios_CellFormatting;
            // 
            // pnlFormPersonal
            // 
            pnlFormPersonal.AutoScroll = true;
            pnlFormPersonal.BackColor = Color.White;
            pnlFormPersonal.BorderStyle = BorderStyle.FixedSingle;
            pnlFormPersonal.Controls.Add(btnEliminar);
            pnlFormPersonal.Controls.Add(btnLimpiar);
            pnlFormPersonal.Controls.Add(btnActualizar);
            pnlFormPersonal.Controls.Add(btnGuardar);
            pnlFormPersonal.Controls.Add(chkActivo);
            pnlFormPersonal.Controls.Add(chkMostrarPass);
            pnlFormPersonal.Controls.Add(txtPassword);
            pnlFormPersonal.Controls.Add(lblPassword);
            pnlFormPersonal.Controls.Add(txtUsuario);
            pnlFormPersonal.Controls.Add(lblUsuario);
            pnlFormPersonal.Controls.Add(txtTelefono);
            pnlFormPersonal.Controls.Add(lblTelefono);
            pnlFormPersonal.Controls.Add(txtEmail);
            pnlFormPersonal.Controls.Add(lblEmail);
            pnlFormPersonal.Controls.Add(txtApellidos);
            pnlFormPersonal.Controls.Add(lblApellidos);
            pnlFormPersonal.Controls.Add(txtNombres);
            pnlFormPersonal.Controls.Add(lblNombres);
            pnlFormPersonal.Controls.Add(cboRol);
            pnlFormPersonal.Controls.Add(lblRol);
            pnlFormPersonal.Controls.Add(lblFormTit);
            pnlFormPersonal.Dock = DockStyle.Fill;
            pnlFormPersonal.Location = new Point(559, 0);
            pnlFormPersonal.Margin = new Padding(0);
            pnlFormPersonal.Name = "pnlFormPersonal";
            pnlFormPersonal.Padding = new Padding(0, 0, 0, 14);
            pnlFormPersonal.Size = new Size(373, 570);
            pnlFormPersonal.TabIndex = 1;
            // 
            // lblFormTit
            // 
            lblFormTit.AutoSize = true;
            lblFormTit.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormTit.ForeColor = Color.FromArgb(15, 23, 42);
            lblFormTit.Location = new Point(16, 14);
            lblFormTit.Name = "lblFormTit";
            lblFormTit.Size = new Size(192, 20);
            lblFormTit.TabIndex = 0;
            lblFormTit.Text = "Mantenimiento de Cuenta";
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRol.Location = new Point(16, 46);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(92, 15);
            lblRol.TabIndex = 1;
            lblRol.Text = "Puesto / Rol *";
            // 
            // cboRol
            // 
            cboRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRol.Location = new Point(16, 66);
            cboRol.Name = "cboRol";
            cboRol.Size = new Size(326, 24);
            cboRol.TabIndex = 2;
            // 
            // lblNombres
            // 
            lblNombres.AutoSize = true;
            lblNombres.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombres.Location = new Point(16, 100);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(72, 15);
            lblNombres.TabIndex = 3;
            lblNombres.Text = "Nombres *";
            // 
            // txtNombres
            // 
            txtNombres.BorderStyle = BorderStyle.FixedSingle;
            txtNombres.Location = new Point(16, 120);
            txtNombres.MaxLength = 100;
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(158, 24);
            txtNombres.TabIndex = 4;
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblApellidos.Location = new Point(184, 100);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(72, 15);
            lblApellidos.TabIndex = 5;
            lblApellidos.Text = "Apellidos *";
            // 
            // txtApellidos
            // 
            txtApellidos.BorderStyle = BorderStyle.FixedSingle;
            txtApellidos.Location = new Point(184, 120);
            txtApellidos.MaxLength = 100;
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(158, 24);
            txtApellidos.TabIndex = 6;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmail.Location = new Point(16, 154);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(134, 15);
            lblEmail.TabIndex = 7;
            lblEmail.Text = "Correo electrónico *";
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Location = new Point(16, 174);
            txtEmail.MaxLength = 120;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(326, 24);
            txtEmail.TabIndex = 8;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTelefono.Location = new Point(16, 208);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(64, 15);
            lblTelefono.TabIndex = 9;
            lblTelefono.Text = "Teléfono";
            // 
            // txtTelefono
            // 
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.Location = new Point(16, 228);
            txtTelefono.MaxLength = 30;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(326, 24);
            txtTelefono.TabIndex = 10;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsuario.Location = new Point(16, 262);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(134, 15);
            lblUsuario.TabIndex = 11;
            lblUsuario.Text = "Nombre de usuario *";
            // 
            // txtUsuario
            // 
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.Location = new Point(16, 282);
            txtUsuario.MaxLength = 50;
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(326, 24);
            txtUsuario.TabIndex = 12;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.Location = new Point(16, 316);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(260, 15);
            lblPassword.TabIndex = 13;
            lblPassword.Text = "Contraseña (obligatoria al crear / opcional al editar)";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Location = new Point(16, 336);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(326, 24);
            txtPassword.TabIndex = 14;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkMostrarPass
            // 
            chkMostrarPass.AutoSize = true;
            chkMostrarPass.Font = new Font("Segoe UI", 8.5F);
            chkMostrarPass.Location = new Point(16, 368);
            chkMostrarPass.Name = "chkMostrarPass";
            chkMostrarPass.Size = new Size(134, 19);
            chkMostrarPass.TabIndex = 15;
            chkMostrarPass.Text = "Mostrar contraseña";
            chkMostrarPass.CheckedChanged += chkMostrarPass_CheckedChanged;
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkActivo.Location = new Point(184, 368);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(112, 19);
            chkActivo.TabIndex = 16;
            chkActivo.Text = "Cuenta activa";
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(22, 163, 74);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(16, 404);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(158, 36);
            btnGuardar.TabIndex = 17;
            btnGuardar.Text = "Crear Cuenta";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(37, 99, 235);
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(184, 404);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(158, 36);
            btnActualizar.TabIndex = 18;
            btnActualizar.Text = "Guardar Cambios";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.White;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Location = new Point(16, 448);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(158, 34);
            btnLimpiar.TabIndex = 19;
            btnLimpiar.Text = "Nuevo / Limpiar";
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
            btnEliminar.Location = new Point(184, 448);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(158, 34);
            btnEliminar.TabIndex = 20;
            btnEliminar.Text = "Eliminar Cuenta";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // tabRoles
            // 
            tabRoles.BackColor = Color.FromArgb(248, 250, 252);
            tabRoles.Controls.Add(pnlSplitRoles);
            tabRoles.Location = new Point(4, 26);
            tabRoles.Name = "tabRoles";
            tabRoles.Padding = new Padding(10);
            tabRoles.Size = new Size(952, 590);
            tabRoles.TabIndex = 1;
            tabRoles.Text = "Puestos / Roles";
            // 
            // pnlSplitRoles
            // 
            pnlSplitRoles.ColumnCount = 2;
            pnlSplitRoles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            pnlSplitRoles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            pnlSplitRoles.Controls.Add(pnlTablaRoles, 0, 0);
            pnlSplitRoles.Controls.Add(pnlFormRol, 1, 0);
            pnlSplitRoles.Dock = DockStyle.Fill;
            pnlSplitRoles.Location = new Point(10, 10);
            pnlSplitRoles.Name = "pnlSplitRoles";
            pnlSplitRoles.RowCount = 1;
            pnlSplitRoles.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlSplitRoles.Size = new Size(932, 570);
            pnlSplitRoles.TabIndex = 0;
            // 
            // pnlTablaRoles
            // 
            pnlTablaRoles.BackColor = Color.White;
            pnlTablaRoles.BorderStyle = BorderStyle.FixedSingle;
            pnlTablaRoles.Controls.Add(dgvRoles);
            pnlTablaRoles.Controls.Add(lblTitRoles);
            pnlTablaRoles.Dock = DockStyle.Fill;
            pnlTablaRoles.Location = new Point(0, 0);
            pnlTablaRoles.Margin = new Padding(0, 0, 10, 0);
            pnlTablaRoles.Name = "pnlTablaRoles";
            pnlTablaRoles.Padding = new Padding(12);
            pnlTablaRoles.Size = new Size(549, 570);
            pnlTablaRoles.TabIndex = 0;
            // 
            // lblTitRoles
            // 
            lblTitRoles.Dock = DockStyle.Top;
            lblTitRoles.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTitRoles.Location = new Point(12, 12);
            lblTitRoles.Name = "lblTitRoles";
            lblTitRoles.Size = new Size(523, 28);
            lblTitRoles.TabIndex = 0;
            lblTitRoles.Text = "Puestos registrados en el hotel";
            // 
            // dgvRoles
            // 
            dgvRoles.AllowUserToAddRows = false;
            dgvRoles.AllowUserToDeleteRows = false;
            dgvRoles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRoles.BackgroundColor = Color.White;
            dgvRoles.BorderStyle = BorderStyle.None;
            dgvRoles.Dock = DockStyle.Fill;
            dgvRoles.Location = new Point(12, 40);
            dgvRoles.MultiSelect = false;
            dgvRoles.Name = "dgvRoles";
            dgvRoles.ReadOnly = true;
            dgvRoles.RowHeadersVisible = false;
            dgvRoles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRoles.Size = new Size(523, 516);
            dgvRoles.TabIndex = 1;
            dgvRoles.CellClick += dgvRoles_CellClick;
            // 
            // pnlFormRol
            // 
            pnlFormRol.AutoScroll = true;
            pnlFormRol.BackColor = Color.White;
            pnlFormRol.BorderStyle = BorderStyle.FixedSingle;
            pnlFormRol.Controls.Add(btnLimpiarRol);
            pnlFormRol.Controls.Add(btnActualizarRol);
            pnlFormRol.Controls.Add(btnGuardarRol);
            pnlFormRol.Controls.Add(chkRolActivo);
            pnlFormRol.Controls.Add(txtRolDesc);
            pnlFormRol.Controls.Add(lblRolDesc);
            pnlFormRol.Controls.Add(cboTipoInterfaz);
            pnlFormRol.Controls.Add(lblTipoInterfaz);
            pnlFormRol.Controls.Add(txtRolNombre);
            pnlFormRol.Controls.Add(lblRolNombre);
            pnlFormRol.Controls.Add(lblFormRolTit);
            pnlFormRol.Dock = DockStyle.Fill;
            pnlFormRol.Location = new Point(559, 0);
            pnlFormRol.Margin = new Padding(0);
            pnlFormRol.Name = "pnlFormRol";
            pnlFormRol.Size = new Size(373, 570);
            pnlFormRol.TabIndex = 1;
            // 
            // lblFormRolTit
            // 
            lblFormRolTit.AutoSize = true;
            lblFormRolTit.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormRolTit.Location = new Point(16, 14);
            lblFormRolTit.Name = "lblFormRolTit";
            lblFormRolTit.Size = new Size(176, 20);
            lblFormRolTit.TabIndex = 0;
            lblFormRolTit.Text = "Mantenimiento de Puesto";
            // 
            // lblRolNombre
            // 
            lblRolNombre.AutoSize = true;
            lblRolNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRolNombre.Location = new Point(16, 48);
            lblRolNombre.Name = "lblRolNombre";
            lblRolNombre.Size = new Size(134, 15);
            lblRolNombre.TabIndex = 1;
            lblRolNombre.Text = "Nombre del puesto *";
            // 
            // txtRolNombre
            // 
            txtRolNombre.BorderStyle = BorderStyle.FixedSingle;
            txtRolNombre.Location = new Point(16, 68);
            txtRolNombre.MaxLength = 50;
            txtRolNombre.Name = "txtRolNombre";
            txtRolNombre.PlaceholderText = "Ej. Recepcionista, Cocinero, Limpieza";
            txtRolNombre.Size = new Size(326, 24);
            txtRolNombre.TabIndex = 2;
            // 
            // lblTipoInterfaz
            // 
            lblTipoInterfaz.AutoSize = true;
            lblTipoInterfaz.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTipoInterfaz.Location = new Point(16, 104);
            lblTipoInterfaz.Name = "lblTipoInterfaz";
            lblTipoInterfaz.Size = new Size(116, 15);
            lblTipoInterfaz.TabIndex = 3;
            lblTipoInterfaz.Text = "Tipo de acceso *";
            // 
            // cboTipoInterfaz
            // 
            cboTipoInterfaz.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoInterfaz.Items.AddRange(new object[] { "Administrativa", "Recepción", "Cocina", "Limpieza", "Cliente" });
            cboTipoInterfaz.Location = new Point(16, 124);
            cboTipoInterfaz.Name = "cboTipoInterfaz";
            cboTipoInterfaz.Size = new Size(326, 24);
            cboTipoInterfaz.TabIndex = 4;
            // 
            // lblRolDesc
            // 
            lblRolDesc.AutoSize = true;
            lblRolDesc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRolDesc.Location = new Point(16, 160);
            lblRolDesc.Name = "lblRolDesc";
            lblRolDesc.Size = new Size(78, 15);
            lblRolDesc.TabIndex = 5;
            lblRolDesc.Text = "Descripción";
            // 
            // txtRolDesc
            // 
            txtRolDesc.BorderStyle = BorderStyle.FixedSingle;
            txtRolDesc.Location = new Point(16, 180);
            txtRolDesc.MaxLength = 200;
            txtRolDesc.Multiline = true;
            txtRolDesc.Name = "txtRolDesc";
            txtRolDesc.Size = new Size(326, 62);
            txtRolDesc.TabIndex = 6;
            // 
            // chkRolActivo
            // 
            chkRolActivo.AutoSize = true;
            chkRolActivo.Checked = true;
            chkRolActivo.CheckState = CheckState.Checked;
            chkRolActivo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkRolActivo.Location = new Point(16, 254);
            chkRolActivo.Name = "chkRolActivo";
            chkRolActivo.Size = new Size(106, 19);
            chkRolActivo.TabIndex = 7;
            chkRolActivo.Text = "Puesto activo";
            // 
            // btnGuardarRol
            // 
            btnGuardarRol.BackColor = Color.FromArgb(22, 163, 74);
            btnGuardarRol.Cursor = Cursors.Hand;
            btnGuardarRol.FlatAppearance.BorderSize = 0;
            btnGuardarRol.FlatStyle = FlatStyle.Flat;
            btnGuardarRol.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardarRol.ForeColor = Color.White;
            btnGuardarRol.Location = new Point(16, 290);
            btnGuardarRol.Name = "btnGuardarRol";
            btnGuardarRol.Size = new Size(158, 36);
            btnGuardarRol.TabIndex = 8;
            btnGuardarRol.Text = "Crear Puesto";
            btnGuardarRol.UseVisualStyleBackColor = false;
            btnGuardarRol.Click += btnGuardarRol_Click;
            // 
            // btnActualizarRol
            // 
            btnActualizarRol.BackColor = Color.FromArgb(37, 99, 235);
            btnActualizarRol.Cursor = Cursors.Hand;
            btnActualizarRol.FlatAppearance.BorderSize = 0;
            btnActualizarRol.FlatStyle = FlatStyle.Flat;
            btnActualizarRol.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActualizarRol.ForeColor = Color.White;
            btnActualizarRol.Location = new Point(184, 290);
            btnActualizarRol.Name = "btnActualizarRol";
            btnActualizarRol.Size = new Size(158, 36);
            btnActualizarRol.TabIndex = 9;
            btnActualizarRol.Text = "Actualizar";
            btnActualizarRol.UseVisualStyleBackColor = false;
            btnActualizarRol.Click += btnActualizarRol_Click;
            // 
            // btnLimpiarRol
            // 
            btnLimpiarRol.BackColor = Color.White;
            btnLimpiarRol.Cursor = Cursors.Hand;
            btnLimpiarRol.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnLimpiarRol.FlatStyle = FlatStyle.Flat;
            btnLimpiarRol.Location = new Point(16, 334);
            btnLimpiarRol.Name = "btnLimpiarRol";
            btnLimpiarRol.Size = new Size(158, 34);
            btnLimpiarRol.TabIndex = 10;
            btnLimpiarRol.Text = "Nuevo / Limpiar";
            btnLimpiarRol.UseVisualStyleBackColor = false;
            btnLimpiarRol.Click += btnLimpiarRol_Click;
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
            lblLoading.Text = "Cargando personal y puestos...";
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
            // FrmPersonal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(960, 620);
            Controls.Add(tabControl);
            Controls.Add(pnlLoading);
            Name = "FrmPersonal";
            Text = "Personal y Roles";
            Load += FrmPersonal_Load;
            tabControl.ResumeLayout(false);
            tabPersonal.ResumeLayout(false);
            pnlSplitPersonal.ResumeLayout(false);
            pnlTablaPersonal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            pnlFiltrosPersonal.ResumeLayout(false);
            pnlFiltrosPersonal.PerformLayout();
            pnlFormPersonal.ResumeLayout(false);
            pnlFormPersonal.PerformLayout();
            tabRoles.ResumeLayout(false);
            pnlSplitRoles.ResumeLayout(false);
            pnlTablaRoles.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRoles).EndInit();
            pnlFormRol.ResumeLayout(false);
            pnlFormRol.PerformLayout();
            pnlLoading.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl = null!;
        private TabPage tabPersonal = null!;
        private TableLayoutPanel pnlSplitPersonal = null!;
        private Panel pnlTablaPersonal = null!;
        private Panel pnlFiltrosPersonal = null!;
        private ComboBox cboFiltroRol = null!;
        private CheckBox chkIncluirClientes = null!;
        private Button btnRefrescar = null!;
        private TextBox txtBuscar = null!;
        private DataGridView dgvUsuarios = null!;
        private Panel pnlFormPersonal = null!;
        private Label lblFormTit = null!;
        private Label lblRol = null!;
        private ComboBox cboRol = null!;
        private Label lblNombres = null!;
        private TextBox txtNombres = null!;
        private Label lblApellidos = null!;
        private TextBox txtApellidos = null!;
        private Label lblEmail = null!;
        private TextBox txtEmail = null!;
        private Label lblTelefono = null!;
        private TextBox txtTelefono = null!;
        private Label lblUsuario = null!;
        private TextBox txtUsuario = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkMostrarPass = null!;
        private CheckBox chkActivo = null!;
        private Button btnGuardar = null!;
        private Button btnActualizar = null!;
        private Button btnLimpiar = null!;
        private Button btnEliminar = null!;
        private TabPage tabRoles = null!;
        private TableLayoutPanel pnlSplitRoles = null!;
        private Panel pnlTablaRoles = null!;
        private Label lblTitRoles = null!;
        private DataGridView dgvRoles = null!;
        private Panel pnlFormRol = null!;
        private Label lblFormRolTit = null!;
        private Label lblRolNombre = null!;
        private TextBox txtRolNombre = null!;
        private Label lblTipoInterfaz = null!;
        private ComboBox cboTipoInterfaz = null!;
        private Label lblRolDesc = null!;
        private TextBox txtRolDesc = null!;
        private CheckBox chkRolActivo = null!;
        private Button btnGuardarRol = null!;
        private Button btnActualizarRol = null!;
        private Button btnLimpiarRol = null!;
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
    }
}
