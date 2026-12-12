namespace Hotel.Interfaz.Formularios
{
    partial class FrmPlatillos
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
            components = new System.ComponentModel.Container();
            tabControl = new TabControl();
            tabMenu = new TabPage();
            pnlSplitMenu = new TableLayoutPanel();
            pnlTablaPlatillos = new Panel();
            dgvPlatillos = new DataGridView();
            pnlFormPlatillo = new Panel();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            btnActualizar = new Button();
            btnGuardar = new Button();
            chkActivo = new CheckBox();
            chkDisponible = new CheckBox();
            numTiempo = new NumericUpDown();
            lblTiempo = new Label();
            numPrecio = new NumericUpDown();
            lblPrecio = new Label();
            txtDescripcion = new TextBox();
            lblDesc = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            cboCategoria = new ComboBox();
            lblCat = new Label();
            lblFormTit = new Label();
            tabComandas = new TabPage();
            pnlComandas = new Panel();
            pnlSplitComandas = new TableLayoutPanel();
            pnlTablaComandas = new Panel();
            dgvPedidos = new DataGridView();
            lblListaTit = new Label();
            pnlDetalleComanda = new Panel();
            dgvDetallePedido = new DataGridView();
            lblDetTotal = new Label();
            pnlDetHeader = new Panel();
            lblDetInstrucciones = new Label();
            lblDetTiempos = new Label();
            lblDetDestino = new Label();
            lblDetCodigo = new Label();
            pnlAccionesComandas = new FlowLayoutPanel();
            btnRefrescar = new Button();
            btnEnCocina = new Button();
            btnEnCamino = new Button();
            btnEntregado = new Button();
            btnCancelar = new Button();
            lblResumenCola = new Label();
            pnlFiltrosComandas = new Panel();
            lblUltimaAct = new Label();
            chkAutoRefresco = new CheckBox();
            txtBuscarComanda = new TextBox();
            lblBuscarComanda = new Label();
            cboFiltroEstado = new ComboBox();
            lblFiltroEstado = new Label();
            pnlLoading = new Panel();
            pbLoading = new ProgressBar();
            lblLoading = new Label();
            tmrAutoRefresco = new System.Windows.Forms.Timer(components);
            tabCategorias = new TabPage();
            pnlSplitCat = new TableLayoutPanel();
            pnlTablaCat = new Panel();
            dgvCategorias = new DataGridView();
            pnlFormCat = new Panel();
            btnEliminarCat = new Button();
            btnLimpiarCat = new Button();
            btnActualizarCat = new Button();
            btnGuardarCat = new Button();
            chkCatActivo = new CheckBox();
            txtCatDesc = new TextBox();
            lblCatDesc = new Label();
            txtCatNombre = new TextBox();
            lblCatNombre = new Label();
            lblFormCatTit = new Label();
            tabControl.SuspendLayout();
            tabMenu.SuspendLayout();
            pnlSplitMenu.SuspendLayout();
            pnlTablaPlatillos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPlatillos).BeginInit();
            pnlFormPlatillo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTiempo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrecio).BeginInit();
            tabComandas.SuspendLayout();
            pnlComandas.SuspendLayout();
            pnlSplitComandas.SuspendLayout();
            pnlTablaComandas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).BeginInit();
            pnlDetalleComanda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetallePedido).BeginInit();
            pnlDetHeader.SuspendLayout();
            pnlAccionesComandas.SuspendLayout();
            pnlFiltrosComandas.SuspendLayout();
            tabCategorias.SuspendLayout();
            pnlSplitCat.SuspendLayout();
            pnlTablaCat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategorias).BeginInit();
            pnlFormCat.SuspendLayout();
            pnlLoading.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabMenu);
            tabControl.Controls.Add(tabComandas);
            tabControl.Controls.Add(tabCategorias);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Segoe UI", 9.5F);
            tabControl.Location = new Point(0, 0);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(960, 600);
            tabControl.TabIndex = 0;
            // 
            // tabMenu
            // 
            tabMenu.BackColor = Color.FromArgb(248, 250, 252);
            tabMenu.Controls.Add(pnlSplitMenu);
            tabMenu.Location = new Point(4, 26);
            tabMenu.Name = "tabMenu";
            tabMenu.Padding = new Padding(10);
            tabMenu.Size = new Size(952, 570);
            tabMenu.TabIndex = 0;
            tabMenu.Text = "Catálogo de Platillos";
            // 
            // pnlSplitMenu
            // 
            pnlSplitMenu.ColumnCount = 2;
            pnlSplitMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            pnlSplitMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            pnlSplitMenu.Controls.Add(pnlTablaPlatillos, 0, 0);
            pnlSplitMenu.Controls.Add(pnlFormPlatillo, 1, 0);
            pnlSplitMenu.Dock = DockStyle.Fill;
            pnlSplitMenu.Location = new Point(10, 10);
            pnlSplitMenu.Name = "pnlSplitMenu";
            pnlSplitMenu.RowCount = 1;
            pnlSplitMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlSplitMenu.Size = new Size(932, 550);
            pnlSplitMenu.TabIndex = 0;
            // 
            // pnlTablaPlatillos
            // 
            pnlTablaPlatillos.BackColor = Color.White;
            pnlTablaPlatillos.BorderStyle = BorderStyle.FixedSingle;
            pnlTablaPlatillos.Controls.Add(dgvPlatillos);
            pnlTablaPlatillos.Dock = DockStyle.Fill;
            pnlTablaPlatillos.Location = new Point(0, 0);
            pnlTablaPlatillos.Margin = new Padding(0, 0, 10, 0);
            pnlTablaPlatillos.Name = "pnlTablaPlatillos";
            pnlTablaPlatillos.Padding = new Padding(12);
            pnlTablaPlatillos.Size = new Size(586, 550);
            pnlTablaPlatillos.TabIndex = 0;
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
            dgvPlatillos.Size = new Size(560, 524);
            dgvPlatillos.TabIndex = 0;
            dgvPlatillos.CellClick += dgvPlatillos_CellClick;
            // 
            // pnlFormPlatillo
            // 
            pnlFormPlatillo.AutoScroll = true;
            pnlFormPlatillo.BackColor = Color.White;
            pnlFormPlatillo.BorderStyle = BorderStyle.FixedSingle;
            pnlFormPlatillo.Controls.Add(btnEliminar);
            pnlFormPlatillo.Controls.Add(btnLimpiar);
            pnlFormPlatillo.Controls.Add(btnActualizar);
            pnlFormPlatillo.Controls.Add(btnGuardar);
            pnlFormPlatillo.Controls.Add(chkActivo);
            pnlFormPlatillo.Controls.Add(chkDisponible);
            pnlFormPlatillo.Controls.Add(numTiempo);
            pnlFormPlatillo.Controls.Add(lblTiempo);
            pnlFormPlatillo.Controls.Add(numPrecio);
            pnlFormPlatillo.Controls.Add(lblPrecio);
            pnlFormPlatillo.Controls.Add(txtDescripcion);
            pnlFormPlatillo.Controls.Add(lblDesc);
            pnlFormPlatillo.Controls.Add(txtNombre);
            pnlFormPlatillo.Controls.Add(lblNombre);
            pnlFormPlatillo.Controls.Add(cboCategoria);
            pnlFormPlatillo.Controls.Add(lblCat);
            pnlFormPlatillo.Controls.Add(lblFormTit);
            pnlFormPlatillo.Dock = DockStyle.Fill;
            pnlFormPlatillo.Location = new Point(596, 0);
            pnlFormPlatillo.Margin = new Padding(0);
            pnlFormPlatillo.Name = "pnlFormPlatillo";
            pnlFormPlatillo.Size = new Size(336, 550);
            pnlFormPlatillo.TabIndex = 1;
            // 
            // lblFormTit
            // 
            lblFormTit.AutoSize = true;
            lblFormTit.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormTit.Location = new Point(16, 14);
            lblFormTit.Name = "lblFormTit";
            lblFormTit.Size = new Size(155, 20);
            lblFormTit.TabIndex = 0;
            lblFormTit.Text = "Gestión de Platillo";
            // 
            // lblCat
            // 
            lblCat.AutoSize = true;
            lblCat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCat.Location = new Point(16, 46);
            lblCat.Name = "lblCat";
            lblCat.Size = new Size(68, 15);
            lblCat.TabIndex = 1;
            lblCat.Text = "Categoría";
            // 
            // cboCategoria
            // 
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.Location = new Point(16, 66);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(290, 24);
            cboCategoria.TabIndex = 2;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombre.Location = new Point(16, 100);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(128, 15);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre del platillo";
            // 
            // txtNombre
            // 
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Location = new Point(16, 120);
            txtNombre.MaxLength = 120;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(290, 24);
            txtNombre.TabIndex = 4;
            // 
            // lblDesc
            // 
            lblDesc.AutoSize = true;
            lblDesc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDesc.Location = new Point(16, 154);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(78, 15);
            lblDesc.TabIndex = 5;
            lblDesc.Text = "Descripción";
            // 
            // txtDescripcion
            // 
            txtDescripcion.BorderStyle = BorderStyle.FixedSingle;
            txtDescripcion.Location = new Point(16, 174);
            txtDescripcion.MaxLength = 300;
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(290, 52);
            txtDescripcion.TabIndex = 6;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrecio.Location = new Point(16, 236);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(64, 15);
            lblPrecio.TabIndex = 7;
            lblPrecio.Text = "Precio (₡)";
            // 
            // numPrecio
            // 
            numPrecio.DecimalPlaces = 2;
            numPrecio.Location = new Point(16, 256);
            numPrecio.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numPrecio.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPrecio.Name = "numPrecio";
            numPrecio.Size = new Size(138, 24);
            numPrecio.TabIndex = 8;
            numPrecio.Value = new decimal(new int[] { 15, 0, 0, 0 });
            // 
            // lblTiempo
            // 
            lblTiempo.AutoSize = true;
            lblTiempo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTiempo.Location = new Point(166, 236);
            lblTiempo.Name = "lblTiempo";
            lblTiempo.Size = new Size(110, 15);
            lblTiempo.TabIndex = 9;
            lblTiempo.Text = "Prep. (minutos)";
            // 
            // numTiempo
            // 
            numTiempo.Location = new Point(166, 256);
            numTiempo.Maximum = new decimal(new int[] { 240, 0, 0, 0 });
            numTiempo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numTiempo.Name = "numTiempo";
            numTiempo.Size = new Size(140, 24);
            numTiempo.TabIndex = 10;
            numTiempo.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // chkDisponible
            // 
            chkDisponible.AutoSize = true;
            chkDisponible.Checked = true;
            chkDisponible.CheckState = CheckState.Checked;
            chkDisponible.Location = new Point(16, 294);
            chkDisponible.Name = "chkDisponible";
            chkDisponible.Size = new Size(118, 21);
            chkDisponible.TabIndex = 11;
            chkDisponible.Text = "Disponible hoy";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Location = new Point(166, 294);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(66, 21);
            chkActivo.TabIndex = 12;
            chkActivo.Text = "Activo";
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(37, 99, 235);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(16, 336);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(140, 36);
            btnGuardar.TabIndex = 13;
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
            btnActualizar.Location = new Point(166, 336);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(140, 36);
            btnActualizar.TabIndex = 14;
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
            btnLimpiar.Location = new Point(16, 380);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(140, 34);
            btnLimpiar.TabIndex = 15;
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
            btnEliminar.Location = new Point(166, 380);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(140, 34);
            btnEliminar.TabIndex = 16;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // tabComandas
            // 
            tabComandas.BackColor = Color.FromArgb(248, 250, 252);
            tabComandas.Controls.Add(pnlComandas);
            tabComandas.Location = new Point(4, 26);
            tabComandas.Name = "tabComandas";
            tabComandas.Padding = new Padding(10);
            tabComandas.Size = new Size(952, 570);
            tabComandas.TabIndex = 1;
            tabComandas.Text = "Control de Comandas / Pedidos";
            // 
            // pnlComandas
            // 
            pnlComandas.BackColor = Color.FromArgb(248, 250, 252);
            pnlComandas.Controls.Add(pnlSplitComandas);
            pnlComandas.Controls.Add(pnlAccionesComandas);
            pnlComandas.Controls.Add(pnlFiltrosComandas);
            pnlComandas.Dock = DockStyle.Fill;
            pnlComandas.Location = new Point(10, 10);
            pnlComandas.Name = "pnlComandas";
            pnlComandas.Size = new Size(932, 550);
            pnlComandas.TabIndex = 0;
            // 
            // pnlFiltrosComandas
            // 
            pnlFiltrosComandas.BackColor = Color.White;
            pnlFiltrosComandas.BorderStyle = BorderStyle.FixedSingle;
            pnlFiltrosComandas.Controls.Add(lblUltimaAct);
            pnlFiltrosComandas.Controls.Add(chkAutoRefresco);
            pnlFiltrosComandas.Controls.Add(txtBuscarComanda);
            pnlFiltrosComandas.Controls.Add(lblBuscarComanda);
            pnlFiltrosComandas.Controls.Add(cboFiltroEstado);
            pnlFiltrosComandas.Controls.Add(lblFiltroEstado);
            pnlFiltrosComandas.Dock = DockStyle.Top;
            pnlFiltrosComandas.Location = new Point(0, 0);
            pnlFiltrosComandas.Name = "pnlFiltrosComandas";
            pnlFiltrosComandas.Size = new Size(932, 46);
            pnlFiltrosComandas.TabIndex = 0;
            // 
            // lblFiltroEstado
            // 
            lblFiltroEstado.AutoSize = true;
            lblFiltroEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFiltroEstado.Location = new Point(12, 14);
            lblFiltroEstado.Name = "lblFiltroEstado";
            lblFiltroEstado.Size = new Size(51, 15);
            lblFiltroEstado.TabIndex = 0;
            lblFiltroEstado.Text = "Estado:";
            // 
            // cboFiltroEstado
            // 
            cboFiltroEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroEstado.Items.AddRange(new object[] { "Activos (Pendientes)", "Todos", "Recibido", "En Cocina", "En Camino", "Entregado", "Cancelado" });
            cboFiltroEstado.Location = new Point(68, 10);
            cboFiltroEstado.Name = "cboFiltroEstado";
            cboFiltroEstado.Size = new Size(168, 24);
            cboFiltroEstado.TabIndex = 1;
            cboFiltroEstado.SelectedIndexChanged += cboFiltroEstado_SelectedIndexChanged;
            // 
            // lblBuscarComanda
            // 
            lblBuscarComanda.AutoSize = true;
            lblBuscarComanda.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBuscarComanda.Location = new Point(250, 14);
            lblBuscarComanda.Name = "lblBuscarComanda";
            lblBuscarComanda.Size = new Size(52, 15);
            lblBuscarComanda.TabIndex = 2;
            lblBuscarComanda.Text = "Buscar:";
            // 
            // txtBuscarComanda
            // 
            txtBuscarComanda.BorderStyle = BorderStyle.FixedSingle;
            txtBuscarComanda.Location = new Point(308, 10);
            txtBuscarComanda.Name = "txtBuscarComanda";
            txtBuscarComanda.PlaceholderText = "Código, habitación, mesa o huésped...";
            txtBuscarComanda.Size = new Size(230, 24);
            txtBuscarComanda.TabIndex = 3;
            txtBuscarComanda.TextChanged += txtBuscarComanda_TextChanged;
            // 
            // chkAutoRefresco
            // 
            chkAutoRefresco.AutoSize = true;
            chkAutoRefresco.Checked = true;
            chkAutoRefresco.CheckState = CheckState.Checked;
            chkAutoRefresco.Font = new Font("Segoe UI", 9F);
            chkAutoRefresco.Location = new Point(554, 13);
            chkAutoRefresco.Name = "chkAutoRefresco";
            chkAutoRefresco.Size = new Size(155, 19);
            chkAutoRefresco.TabIndex = 4;
            chkAutoRefresco.Text = "Auto-actualizar (20s)";
            chkAutoRefresco.CheckedChanged += chkAutoRefresco_CheckedChanged;
            // 
            // lblUltimaAct
            // 
            lblUltimaAct.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUltimaAct.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblUltimaAct.ForeColor = Color.FromArgb(100, 116, 139);
            lblUltimaAct.Location = new Point(718, 13);
            lblUltimaAct.Name = "lblUltimaAct";
            lblUltimaAct.Size = new Size(202, 20);
            lblUltimaAct.TabIndex = 5;
            lblUltimaAct.Text = "Listo";
            lblUltimaAct.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlAccionesComandas
            // 
            pnlAccionesComandas.BackColor = Color.White;
            pnlAccionesComandas.BorderStyle = BorderStyle.FixedSingle;
            pnlAccionesComandas.Controls.Add(btnRefrescar);
            pnlAccionesComandas.Controls.Add(btnEnCocina);
            pnlAccionesComandas.Controls.Add(btnEnCamino);
            pnlAccionesComandas.Controls.Add(btnEntregado);
            pnlAccionesComandas.Controls.Add(btnCancelar);
            pnlAccionesComandas.Controls.Add(lblResumenCola);
            pnlAccionesComandas.Dock = DockStyle.Top;
            pnlAccionesComandas.Location = new Point(0, 46);
            pnlAccionesComandas.Name = "pnlAccionesComandas";
            pnlAccionesComandas.Padding = new Padding(8, 5, 8, 5);
            pnlAccionesComandas.Size = new Size(932, 48);
            pnlAccionesComandas.TabIndex = 1;
            // 
            // btnRefrescar
            // 
            btnRefrescar.BackColor = Color.White;
            btnRefrescar.Cursor = Cursors.Hand;
            btnRefrescar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefrescar.FlatStyle = FlatStyle.Flat;
            btnRefrescar.Location = new Point(11, 8);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(110, 32);
            btnRefrescar.TabIndex = 0;
            btnRefrescar.Text = "↻ Actualizar";
            btnRefrescar.UseVisualStyleBackColor = false;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // btnEnCocina
            // 
            btnEnCocina.BackColor = Color.FromArgb(217, 119, 6);
            btnEnCocina.Cursor = Cursors.Hand;
            btnEnCocina.FlatAppearance.BorderSize = 0;
            btnEnCocina.FlatStyle = FlatStyle.Flat;
            btnEnCocina.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEnCocina.ForeColor = Color.White;
            btnEnCocina.Location = new Point(127, 8);
            btnEnCocina.Name = "btnEnCocina";
            btnEnCocina.Size = new Size(118, 32);
            btnEnCocina.TabIndex = 1;
            btnEnCocina.Text = "→ En Cocina";
            btnEnCocina.UseVisualStyleBackColor = false;
            btnEnCocina.Click += btnEnCocina_Click;
            // 
            // btnEnCamino
            // 
            btnEnCamino.BackColor = Color.FromArgb(2, 132, 199);
            btnEnCamino.Cursor = Cursors.Hand;
            btnEnCamino.FlatAppearance.BorderSize = 0;
            btnEnCamino.FlatStyle = FlatStyle.Flat;
            btnEnCamino.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEnCamino.ForeColor = Color.White;
            btnEnCamino.Location = new Point(251, 8);
            btnEnCamino.Name = "btnEnCamino";
            btnEnCamino.Size = new Size(118, 32);
            btnEnCamino.TabIndex = 2;
            btnEnCamino.Text = "→ En Camino";
            btnEnCamino.UseVisualStyleBackColor = false;
            btnEnCamino.Click += btnEnCamino_Click;
            // 
            // btnEntregado
            // 
            btnEntregado.BackColor = Color.FromArgb(22, 163, 74);
            btnEntregado.Cursor = Cursors.Hand;
            btnEntregado.FlatAppearance.BorderSize = 0;
            btnEntregado.FlatStyle = FlatStyle.Flat;
            btnEntregado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEntregado.ForeColor = Color.White;
            btnEntregado.Location = new Point(375, 8);
            btnEntregado.Name = "btnEntregado";
            btnEntregado.Size = new Size(118, 32);
            btnEntregado.TabIndex = 3;
            btnEntregado.Text = "✓ Entregado";
            btnEntregado.UseVisualStyleBackColor = false;
            btnEntregado.Click += btnEntregado_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(220, 38, 38);
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(499, 8);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(106, 32);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "✕ Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblResumenCola
            // 
            lblResumenCola.AutoSize = true;
            lblResumenCola.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResumenCola.ForeColor = Color.FromArgb(30, 41, 59);
            lblResumenCola.Location = new Point(618, 15);
            lblResumenCola.Margin = new Padding(12, 10, 4, 0);
            lblResumenCola.Name = "lblResumenCola";
            lblResumenCola.Size = new Size(238, 15);
            lblResumenCola.TabIndex = 5;
            lblResumenCola.Text = "Recibidos: 0  |  En Cocina: 0  |  En Camino: 0";
            // 
            // pnlSplitComandas
            // 
            pnlSplitComandas.ColumnCount = 2;
            pnlSplitComandas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            pnlSplitComandas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            pnlSplitComandas.Controls.Add(pnlTablaComandas, 0, 0);
            pnlSplitComandas.Controls.Add(pnlDetalleComanda, 1, 0);
            pnlSplitComandas.Dock = DockStyle.Fill;
            pnlSplitComandas.Location = new Point(0, 94);
            pnlSplitComandas.Name = "pnlSplitComandas";
            pnlSplitComandas.Padding = new Padding(0, 10, 0, 0);
            pnlSplitComandas.RowCount = 1;
            pnlSplitComandas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlSplitComandas.Size = new Size(932, 456);
            pnlSplitComandas.TabIndex = 2;
            // 
            // pnlTablaComandas
            // 
            pnlTablaComandas.BackColor = Color.White;
            pnlTablaComandas.BorderStyle = BorderStyle.FixedSingle;
            pnlTablaComandas.Controls.Add(dgvPedidos);
            pnlTablaComandas.Controls.Add(lblListaTit);
            pnlTablaComandas.Dock = DockStyle.Fill;
            pnlTablaComandas.Location = new Point(0, 10);
            pnlTablaComandas.Margin = new Padding(0, 0, 10, 0);
            pnlTablaComandas.Name = "pnlTablaComandas";
            pnlTablaComandas.Padding = new Padding(10);
            pnlTablaComandas.Size = new Size(512, 446);
            pnlTablaComandas.TabIndex = 0;
            // 
            // lblListaTit
            // 
            lblListaTit.Dock = DockStyle.Top;
            lblListaTit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblListaTit.ForeColor = Color.FromArgb(15, 23, 42);
            lblListaTit.Location = new Point(10, 10);
            lblListaTit.Name = "lblListaTit";
            lblListaTit.Size = new Size(490, 26);
            lblListaTit.TabIndex = 0;
            lblListaTit.Text = "Cola de Pedidos (selecciona uno para ver la comanda)";
            // 
            // dgvPedidos
            // 
            dgvPedidos.AllowUserToAddRows = false;
            dgvPedidos.AllowUserToDeleteRows = false;
            dgvPedidos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPedidos.BackgroundColor = Color.White;
            dgvPedidos.BorderStyle = BorderStyle.None;
            dgvPedidos.Dock = DockStyle.Fill;
            dgvPedidos.Location = new Point(10, 36);
            dgvPedidos.MultiSelect = false;
            dgvPedidos.Name = "dgvPedidos";
            dgvPedidos.ReadOnly = true;
            dgvPedidos.RowHeadersVisible = false;
            dgvPedidos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPedidos.Size = new Size(490, 398);
            dgvPedidos.TabIndex = 1;
            dgvPedidos.CellFormatting += dgvPedidos_CellFormatting;
            dgvPedidos.SelectionChanged += dgvPedidos_SelectionChanged;
            // 
            // pnlDetalleComanda
            // 
            pnlDetalleComanda.BackColor = Color.White;
            pnlDetalleComanda.BorderStyle = BorderStyle.FixedSingle;
            pnlDetalleComanda.Controls.Add(dgvDetallePedido);
            pnlDetalleComanda.Controls.Add(lblDetTotal);
            pnlDetalleComanda.Controls.Add(pnlDetHeader);
            pnlDetalleComanda.Dock = DockStyle.Fill;
            pnlDetalleComanda.Location = new Point(522, 10);
            pnlDetalleComanda.Margin = new Padding(0);
            pnlDetalleComanda.Name = "pnlDetalleComanda";
            pnlDetalleComanda.Padding = new Padding(12);
            pnlDetalleComanda.Size = new Size(410, 446);
            pnlDetalleComanda.TabIndex = 1;
            // 
            // pnlDetHeader
            // 
            pnlDetHeader.Controls.Add(lblDetInstrucciones);
            pnlDetHeader.Controls.Add(lblDetTiempos);
            pnlDetHeader.Controls.Add(lblDetDestino);
            pnlDetHeader.Controls.Add(lblDetCodigo);
            pnlDetHeader.Dock = DockStyle.Top;
            pnlDetHeader.Location = new Point(12, 12);
            pnlDetHeader.Name = "pnlDetHeader";
            pnlDetHeader.Size = new Size(384, 152);
            pnlDetHeader.TabIndex = 0;
            // 
            // lblDetCodigo
            // 
            lblDetCodigo.Dock = DockStyle.Top;
            lblDetCodigo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetCodigo.ForeColor = Color.FromArgb(15, 23, 42);
            lblDetCodigo.Location = new Point(0, 0);
            lblDetCodigo.Name = "lblDetCodigo";
            lblDetCodigo.Size = new Size(384, 26);
            lblDetCodigo.TabIndex = 0;
            lblDetCodigo.Text = "Detalle de la Comanda";
            // 
            // lblDetDestino
            // 
            lblDetDestino.Dock = DockStyle.Top;
            lblDetDestino.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDetDestino.ForeColor = Color.FromArgb(37, 99, 235);
            lblDetDestino.Location = new Point(0, 26);
            lblDetDestino.Name = "lblDetDestino";
            lblDetDestino.Size = new Size(384, 36);
            lblDetDestino.TabIndex = 1;
            lblDetDestino.Text = "Selecciona un pedido de la cola para ver los platillos a preparar.";
            // 
            // lblDetTiempos
            // 
            lblDetTiempos.Dock = DockStyle.Top;
            lblDetTiempos.Font = new Font("Segoe UI", 8.5F);
            lblDetTiempos.ForeColor = Color.FromArgb(71, 85, 105);
            lblDetTiempos.Location = new Point(0, 62);
            lblDetTiempos.Name = "lblDetTiempos";
            lblDetTiempos.Size = new Size(384, 34);
            lblDetTiempos.TabIndex = 2;
            lblDetTiempos.Text = string.Empty;
            // 
            // lblDetInstrucciones
            // 
            lblDetInstrucciones.BackColor = Color.FromArgb(248, 250, 252);
            lblDetInstrucciones.BorderStyle = BorderStyle.FixedSingle;
            lblDetInstrucciones.Dock = DockStyle.Fill;
            lblDetInstrucciones.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetInstrucciones.ForeColor = Color.FromArgb(71, 85, 105);
            lblDetInstrucciones.Location = new Point(0, 96);
            lblDetInstrucciones.Name = "lblDetInstrucciones";
            lblDetInstrucciones.Padding = new Padding(8, 5, 8, 5);
            lblDetInstrucciones.Size = new Size(384, 56);
            lblDetInstrucciones.TabIndex = 3;
            lblDetInstrucciones.Text = "Instrucciones especiales: —";
            // 
            // lblDetTotal
            // 
            lblDetTotal.BackColor = Color.FromArgb(248, 250, 252);
            lblDetTotal.Dock = DockStyle.Bottom;
            lblDetTotal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDetTotal.ForeColor = Color.FromArgb(15, 23, 42);
            lblDetTotal.Location = new Point(12, 404);
            lblDetTotal.Name = "lblDetTotal";
            lblDetTotal.Padding = new Padding(8, 0, 8, 0);
            lblDetTotal.Size = new Size(384, 28);
            lblDetTotal.TabIndex = 2;
            lblDetTotal.Text = "Total: ₡0.00";
            lblDetTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvDetallePedido
            // 
            dgvDetallePedido.AllowUserToAddRows = false;
            dgvDetallePedido.AllowUserToDeleteRows = false;
            dgvDetallePedido.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetallePedido.BackgroundColor = Color.White;
            dgvDetallePedido.BorderStyle = BorderStyle.None;
            dgvDetallePedido.Dock = DockStyle.Fill;
            dgvDetallePedido.Location = new Point(12, 164);
            dgvDetallePedido.Name = "dgvDetallePedido";
            dgvDetallePedido.ReadOnly = true;
            dgvDetallePedido.RowHeadersVisible = false;
            dgvDetallePedido.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetallePedido.Size = new Size(384, 240);
            dgvDetallePedido.TabIndex = 1;
            // 
            // tabCategorias
            // 
            tabCategorias.BackColor = Color.FromArgb(248, 250, 252);
            tabCategorias.Controls.Add(pnlSplitCat);
            tabCategorias.Location = new Point(4, 26);
            tabCategorias.Name = "tabCategorias";
            tabCategorias.Padding = new Padding(10);
            tabCategorias.Size = new Size(952, 570);
            tabCategorias.TabIndex = 2;
            tabCategorias.Text = "Categorías";
            // 
            // pnlSplitCat
            // 
            pnlSplitCat.ColumnCount = 2;
            pnlSplitCat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            pnlSplitCat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            pnlSplitCat.Controls.Add(pnlTablaCat, 0, 0);
            pnlSplitCat.Controls.Add(pnlFormCat, 1, 0);
            pnlSplitCat.Dock = DockStyle.Fill;
            pnlSplitCat.Location = new Point(10, 10);
            pnlSplitCat.Name = "pnlSplitCat";
            pnlSplitCat.RowCount = 1;
            pnlSplitCat.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlSplitCat.Size = new Size(932, 550);
            pnlSplitCat.TabIndex = 0;
            // 
            // pnlTablaCat
            // 
            pnlTablaCat.BackColor = Color.White;
            pnlTablaCat.BorderStyle = BorderStyle.FixedSingle;
            pnlTablaCat.Controls.Add(dgvCategorias);
            pnlTablaCat.Dock = DockStyle.Fill;
            pnlTablaCat.Location = new Point(0, 0);
            pnlTablaCat.Margin = new Padding(0, 0, 10, 0);
            pnlTablaCat.Name = "pnlTablaCat";
            pnlTablaCat.Padding = new Padding(12);
            pnlTablaCat.Size = new Size(586, 550);
            pnlTablaCat.TabIndex = 0;
            // 
            // dgvCategorias
            // 
            dgvCategorias.AllowUserToAddRows = false;
            dgvCategorias.AllowUserToDeleteRows = false;
            dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategorias.BackgroundColor = Color.White;
            dgvCategorias.BorderStyle = BorderStyle.None;
            dgvCategorias.Dock = DockStyle.Fill;
            dgvCategorias.Location = new Point(12, 12);
            dgvCategorias.MultiSelect = false;
            dgvCategorias.Name = "dgvCategorias";
            dgvCategorias.ReadOnly = true;
            dgvCategorias.RowHeadersVisible = false;
            dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategorias.Size = new Size(560, 524);
            dgvCategorias.TabIndex = 0;
            dgvCategorias.CellClick += dgvCategorias_CellClick;
            // 
            // pnlFormCat
            // 
            pnlFormCat.AutoScroll = true;
            pnlFormCat.BackColor = Color.White;
            pnlFormCat.BorderStyle = BorderStyle.FixedSingle;
            pnlFormCat.Controls.Add(btnEliminarCat);
            pnlFormCat.Controls.Add(btnLimpiarCat);
            pnlFormCat.Controls.Add(btnActualizarCat);
            pnlFormCat.Controls.Add(btnGuardarCat);
            pnlFormCat.Controls.Add(chkCatActivo);
            pnlFormCat.Controls.Add(txtCatDesc);
            pnlFormCat.Controls.Add(lblCatDesc);
            pnlFormCat.Controls.Add(txtCatNombre);
            pnlFormCat.Controls.Add(lblCatNombre);
            pnlFormCat.Controls.Add(lblFormCatTit);
            pnlFormCat.Dock = DockStyle.Fill;
            pnlFormCat.Location = new Point(596, 0);
            pnlFormCat.Margin = new Padding(0);
            pnlFormCat.Name = "pnlFormCat";
            pnlFormCat.Size = new Size(336, 550);
            pnlFormCat.TabIndex = 1;
            // 
            // lblFormCatTit
            // 
            lblFormCatTit.AutoSize = true;
            lblFormCatTit.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormCatTit.Location = new Point(16, 14);
            lblFormCatTit.Name = "lblFormCatTit";
            lblFormCatTit.Size = new Size(162, 20);
            lblFormCatTit.TabIndex = 0;
            lblFormCatTit.Text = "Gestión de Categoría";
            // 
            // lblCatNombre
            // 
            lblCatNombre.AutoSize = true;
            lblCatNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCatNombre.Location = new Point(16, 48);
            lblCatNombre.Name = "lblCatNombre";
            lblCatNombre.Size = new Size(146, 15);
            lblCatNombre.TabIndex = 1;
            lblCatNombre.Text = "Nombre de la categoría";
            // 
            // txtCatNombre
            // 
            txtCatNombre.BorderStyle = BorderStyle.FixedSingle;
            txtCatNombre.Location = new Point(16, 68);
            txtCatNombre.MaxLength = 60;
            txtCatNombre.Name = "txtCatNombre";
            txtCatNombre.Size = new Size(290, 24);
            txtCatNombre.TabIndex = 2;
            // 
            // lblCatDesc
            // 
            lblCatDesc.AutoSize = true;
            lblCatDesc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCatDesc.Location = new Point(16, 106);
            lblCatDesc.Name = "lblCatDesc";
            lblCatDesc.Size = new Size(78, 15);
            lblCatDesc.TabIndex = 3;
            lblCatDesc.Text = "Descripción";
            // 
            // txtCatDesc
            // 
            txtCatDesc.BorderStyle = BorderStyle.FixedSingle;
            txtCatDesc.Location = new Point(16, 126);
            txtCatDesc.MaxLength = 250;
            txtCatDesc.Multiline = true;
            txtCatDesc.Name = "txtCatDesc";
            txtCatDesc.Size = new Size(290, 76);
            txtCatDesc.TabIndex = 4;
            // 
            // chkCatActivo
            // 
            chkCatActivo.AutoSize = true;
            chkCatActivo.Checked = true;
            chkCatActivo.CheckState = CheckState.Checked;
            chkCatActivo.Location = new Point(16, 214);
            chkCatActivo.Name = "chkCatActivo";
            chkCatActivo.Size = new Size(64, 21);
            chkCatActivo.TabIndex = 5;
            chkCatActivo.Text = "Activa";
            // 
            // btnGuardarCat
            // 
            btnGuardarCat.BackColor = Color.FromArgb(37, 99, 235);
            btnGuardarCat.Cursor = Cursors.Hand;
            btnGuardarCat.FlatAppearance.BorderSize = 0;
            btnGuardarCat.FlatStyle = FlatStyle.Flat;
            btnGuardarCat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardarCat.ForeColor = Color.White;
            btnGuardarCat.Location = new Point(16, 252);
            btnGuardarCat.Name = "btnGuardarCat";
            btnGuardarCat.Size = new Size(140, 36);
            btnGuardarCat.TabIndex = 6;
            btnGuardarCat.Text = "Guardar";
            btnGuardarCat.UseVisualStyleBackColor = false;
            btnGuardarCat.Click += btnGuardarCat_Click;
            // 
            // btnActualizarCat
            // 
            btnActualizarCat.BackColor = Color.FromArgb(2, 132, 199);
            btnActualizarCat.Cursor = Cursors.Hand;
            btnActualizarCat.FlatAppearance.BorderSize = 0;
            btnActualizarCat.FlatStyle = FlatStyle.Flat;
            btnActualizarCat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActualizarCat.ForeColor = Color.White;
            btnActualizarCat.Location = new Point(166, 252);
            btnActualizarCat.Name = "btnActualizarCat";
            btnActualizarCat.Size = new Size(140, 36);
            btnActualizarCat.TabIndex = 7;
            btnActualizarCat.Text = "Actualizar";
            btnActualizarCat.UseVisualStyleBackColor = false;
            btnActualizarCat.Click += btnActualizarCat_Click;
            // 
            // btnLimpiarCat
            // 
            btnLimpiarCat.BackColor = Color.White;
            btnLimpiarCat.Cursor = Cursors.Hand;
            btnLimpiarCat.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnLimpiarCat.FlatStyle = FlatStyle.Flat;
            btnLimpiarCat.Location = new Point(16, 296);
            btnLimpiarCat.Name = "btnLimpiarCat";
            btnLimpiarCat.Size = new Size(140, 34);
            btnLimpiarCat.TabIndex = 8;
            btnLimpiarCat.Text = "Limpiar";
            btnLimpiarCat.UseVisualStyleBackColor = false;
            btnLimpiarCat.Click += btnLimpiarCat_Click;
            // 
            // btnEliminarCat
            // 
            btnEliminarCat.BackColor = Color.FromArgb(220, 38, 38);
            btnEliminarCat.Cursor = Cursors.Hand;
            btnEliminarCat.FlatAppearance.BorderSize = 0;
            btnEliminarCat.FlatStyle = FlatStyle.Flat;
            btnEliminarCat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminarCat.ForeColor = Color.White;
            btnEliminarCat.Location = new Point(166, 296);
            btnEliminarCat.Name = "btnEliminarCat";
            btnEliminarCat.Size = new Size(140, 34);
            btnEliminarCat.TabIndex = 9;
            btnEliminarCat.Text = "Eliminar";
            btnEliminarCat.UseVisualStyleBackColor = false;
            btnEliminarCat.Click += btnEliminarCat_Click;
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
            pnlLoading.TabIndex = 1;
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
            lblLoading.Text = "Cargando menú y comandas...";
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
            // tmrAutoRefresco
            // 
            tmrAutoRefresco.Interval = 20000;
            tmrAutoRefresco.Tick += tmrAutoRefresco_Tick;
            // 
            // FrmPlatillos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(960, 600);
            Controls.Add(tabControl);
            Controls.Add(pnlLoading);
            Name = "FrmPlatillos";
            Text = "Menú y Comandas del Restaurante";
            Load += FrmPlatillos_Load;
            tabControl.ResumeLayout(false);
            tabMenu.ResumeLayout(false);
            pnlSplitMenu.ResumeLayout(false);
            pnlTablaPlatillos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPlatillos).EndInit();
            pnlFormPlatillo.ResumeLayout(false);
            pnlFormPlatillo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTiempo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrecio).EndInit();
            tabComandas.ResumeLayout(false);
            pnlComandas.ResumeLayout(false);
            pnlSplitComandas.ResumeLayout(false);
            pnlTablaComandas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).EndInit();
            pnlDetalleComanda.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDetallePedido).EndInit();
            pnlDetHeader.ResumeLayout(false);
            pnlAccionesComandas.ResumeLayout(false);
            pnlAccionesComandas.PerformLayout();
            pnlFiltrosComandas.ResumeLayout(false);
            pnlFiltrosComandas.PerformLayout();
            tabCategorias.ResumeLayout(false);
            pnlSplitCat.ResumeLayout(false);
            pnlTablaCat.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCategorias).EndInit();
            pnlFormCat.ResumeLayout(false);
            pnlFormCat.PerformLayout();
            pnlLoading.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl = null!;
        private TabPage tabMenu = null!;
        private TableLayoutPanel pnlSplitMenu = null!;
        private Panel pnlTablaPlatillos = null!;
        private DataGridView dgvPlatillos = null!;
        private Panel pnlFormPlatillo = null!;
        private Label lblFormTit = null!;
        private Label lblCat = null!;
        private ComboBox cboCategoria = null!;
        private Label lblNombre = null!;
        private TextBox txtNombre = null!;
        private Label lblDesc = null!;
        private TextBox txtDescripcion = null!;
        private Label lblPrecio = null!;
        private NumericUpDown numPrecio = null!;
        private Label lblTiempo = null!;
        private NumericUpDown numTiempo = null!;
        private CheckBox chkDisponible = null!;
        private CheckBox chkActivo = null!;
        private Button btnGuardar = null!;
        private Button btnActualizar = null!;
        private Button btnLimpiar = null!;
        private Button btnEliminar = null!;
        private TabPage tabComandas = null!;
        private Panel pnlComandas = null!;
        private Panel pnlFiltrosComandas = null!;
        private Label lblFiltroEstado = null!;
        private ComboBox cboFiltroEstado = null!;
        private Label lblBuscarComanda = null!;
        private TextBox txtBuscarComanda = null!;
        private CheckBox chkAutoRefresco = null!;
        private Label lblUltimaAct = null!;
        private FlowLayoutPanel pnlAccionesComandas = null!;
        private Button btnRefrescar = null!;
        private Button btnEnCocina = null!;
        private Button btnEnCamino = null!;
        private Button btnEntregado = null!;
        private Button btnCancelar = null!;
        private Label lblResumenCola = null!;
        private TableLayoutPanel pnlSplitComandas = null!;
        private Panel pnlTablaComandas = null!;
        private Label lblListaTit = null!;
        private DataGridView dgvPedidos = null!;
        private Panel pnlDetalleComanda = null!;
        private Panel pnlDetHeader = null!;
        private Label lblDetCodigo = null!;
        private Label lblDetDestino = null!;
        private Label lblDetTiempos = null!;
        private Label lblDetInstrucciones = null!;
        private DataGridView dgvDetallePedido = null!;
        private Label lblDetTotal = null!;
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
        private System.Windows.Forms.Timer tmrAutoRefresco = null!;
        private TabPage tabCategorias = null!;
        private TableLayoutPanel pnlSplitCat = null!;
        private Panel pnlTablaCat = null!;
        private DataGridView dgvCategorias = null!;
        private Panel pnlFormCat = null!;
        private Label lblFormCatTit = null!;
        private Label lblCatNombre = null!;
        private TextBox txtCatNombre = null!;
        private Label lblCatDesc = null!;
        private TextBox txtCatDesc = null!;
        private CheckBox chkCatActivo = null!;
        private Button btnGuardarCat = null!;
        private Button btnActualizarCat = null!;
        private Button btnLimpiarCat = null!;
        private Button btnEliminarCat = null!;
    }
}
