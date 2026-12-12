namespace Hotel.Interfaz.Formularios
{
    partial class FrmRestauranteHuespedes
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
            tabPedir = new TabPage();
            pnlSplit = new TableLayoutPanel();
            pnlMenu = new Panel();
            flowMenu = new FlowLayoutPanel();
            lblMenuTit = new Label();
            pnlCarrito = new Panel();
            dgvCarrito = new DataGridView();
            pnlAccionesCarrito = new FlowLayoutPanel();
            btnMas = new Button();
            btnMenos = new Button();
            btnQuitar = new Button();
            btnNotaPlatillo = new Button();
            pnlBottomCarrito = new Panel();
            btnEnviarPedido = new Button();
            btnVaciar = new Button();
            lblTotalCarrito = new Label();
            lblTiempoEst = new Label();
            txtInstrucciones = new TextBox();
            lblInst = new Label();
            dtpHoraDeseada = new DateTimePicker();
            lblHoraDeseada = new Label();
            numComensales = new NumericUpDown();
            lblComensales = new Label();
            numMesa = new NumericUpDown();
            lblMesa = new Label();
            chkRoomService = new CheckBox();
            lblCarritoTit = new Label();
            pnlTop = new Panel();
            btnRefrescar = new Button();
            cboReservacion = new ComboBox();
            lblRes = new Label();
            cboCategoria = new ComboBox();
            lblCat = new Label();
            tabMisPedidos = new TabPage();
            pnlSplitMisPedidos = new TableLayoutPanel();
            pnlTablaMisPedidos = new Panel();
            dgvMisPedidos = new DataGridView();
            lblTitMisPedidos = new Label();
            pnlSeguimiento = new Panel();
            dgvDetalleMiPedido = new DataGridView();
            lblSegTotal = new Label();
            pnlSegHeader = new Panel();
            lblSegInstrucciones = new Label();
            lblSegInfo = new Label();
            pnlPasos = new TableLayoutPanel();
            lblPaso1 = new Label();
            lblPaso2 = new Label();
            lblPaso3 = new Label();
            lblPaso4 = new Label();
            lblSegCodigo = new Label();
            pnlTopMisPedidos = new Panel();
            lblActCliente = new Label();
            chkAutoRefrescoCliente = new CheckBox();
            btnCancelarMiPedido = new Button();
            btnRefrescarPedidos = new Button();
            pnlLoading = new Panel();
            pbLoading = new ProgressBar();
            lblLoading = new Label();
            tmrMisPedidos = new System.Windows.Forms.Timer(components);
            tabControl.SuspendLayout();
            tabPedir.SuspendLayout();
            pnlSplit.SuspendLayout();
            pnlMenu.SuspendLayout();
            pnlCarrito.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).BeginInit();
            pnlAccionesCarrito.SuspendLayout();
            pnlBottomCarrito.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numComensales).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMesa).BeginInit();
            pnlTop.SuspendLayout();
            tabMisPedidos.SuspendLayout();
            pnlSplitMisPedidos.SuspendLayout();
            pnlTablaMisPedidos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMisPedidos).BeginInit();
            pnlSeguimiento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleMiPedido).BeginInit();
            pnlSegHeader.SuspendLayout();
            pnlPasos.SuspendLayout();
            pnlTopMisPedidos.SuspendLayout();
            pnlLoading.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabPedir);
            tabControl.Controls.Add(tabMisPedidos);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Segoe UI", 9.5F);
            tabControl.Location = new Point(0, 0);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(960, 600);
            tabControl.TabIndex = 0;
            tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;
            // 
            // tabPedir
            // 
            tabPedir.BackColor = Color.FromArgb(248, 250, 252);
            tabPedir.Controls.Add(pnlSplit);
            tabPedir.Controls.Add(pnlTop);
            tabPedir.Location = new Point(4, 26);
            tabPedir.Name = "tabPedir";
            tabPedir.Padding = new Padding(8);
            tabPedir.Size = new Size(952, 570);
            tabPedir.TabIndex = 0;
            tabPedir.Text = "Hacer Pedido";
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.BorderStyle = BorderStyle.FixedSingle;
            pnlTop.Controls.Add(btnRefrescar);
            pnlTop.Controls.Add(cboReservacion);
            pnlTop.Controls.Add(lblRes);
            pnlTop.Controls.Add(cboCategoria);
            pnlTop.Controls.Add(lblCat);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(8, 8);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(936, 52);
            pnlTop.TabIndex = 0;
            // 
            // lblCat
            // 
            lblCat.AutoSize = true;
            lblCat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCat.Location = new Point(12, 16);
            lblCat.Name = "lblCat";
            lblCat.Size = new Size(68, 15);
            lblCat.TabIndex = 0;
            lblCat.Text = "Categoría:";
            // 
            // cboCategoria
            // 
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.Location = new Point(84, 13);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(175, 24);
            cboCategoria.TabIndex = 1;
            cboCategoria.SelectedIndexChanged += cboCategoria_SelectedIndexChanged;
            // 
            // lblRes
            // 
            lblRes.AutoSize = true;
            lblRes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRes.Location = new Point(272, 16);
            lblRes.Name = "lblRes";
            lblRes.Size = new Size(85, 15);
            lblRes.TabIndex = 2;
            lblRes.Text = "Reservación:";
            // 
            // cboReservacion
            // 
            cboReservacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReservacion.Location = new Point(362, 13);
            cboReservacion.Name = "cboReservacion";
            cboReservacion.Size = new Size(340, 24);
            cboReservacion.TabIndex = 3;
            cboReservacion.SelectedIndexChanged += cboReservacion_SelectedIndexChanged;
            // 
            // btnRefrescar
            // 
            btnRefrescar.BackColor = Color.White;
            btnRefrescar.Cursor = Cursors.Hand;
            btnRefrescar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefrescar.FlatStyle = FlatStyle.Flat;
            btnRefrescar.Location = new Point(716, 10);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(145, 30);
            btnRefrescar.TabIndex = 4;
            btnRefrescar.Text = "↻ Actualizar Menú";
            btnRefrescar.UseVisualStyleBackColor = false;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // pnlSplit
            // 
            pnlSplit.ColumnCount = 2;
            pnlSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            pnlSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            pnlSplit.Controls.Add(pnlMenu, 0, 0);
            pnlSplit.Controls.Add(pnlCarrito, 1, 0);
            pnlSplit.Dock = DockStyle.Fill;
            pnlSplit.Location = new Point(8, 60);
            pnlSplit.Name = "pnlSplit";
            pnlSplit.Padding = new Padding(0, 8, 0, 0);
            pnlSplit.RowCount = 1;
            pnlSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlSplit.Size = new Size(936, 502);
            pnlSplit.TabIndex = 1;
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.White;
            pnlMenu.BorderStyle = BorderStyle.FixedSingle;
            pnlMenu.Controls.Add(flowMenu);
            pnlMenu.Controls.Add(lblMenuTit);
            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.Location = new Point(0, 8);
            pnlMenu.Margin = new Padding(0, 0, 10, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Padding = new Padding(10);
            pnlMenu.Size = new Size(504, 494);
            pnlMenu.TabIndex = 0;
            // 
            // lblMenuTit
            // 
            lblMenuTit.Dock = DockStyle.Top;
            lblMenuTit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMenuTit.Location = new Point(10, 10);
            lblMenuTit.Name = "lblMenuTit";
            lblMenuTit.Size = new Size(482, 26);
            lblMenuTit.TabIndex = 0;
            lblMenuTit.Text = "Menú Disponible (haz clic en '+ Agregar')";
            // 
            // flowMenu
            // 
            flowMenu.AutoScroll = true;
            flowMenu.BackColor = Color.White;
            flowMenu.Dock = DockStyle.Fill;
            flowMenu.Location = new Point(10, 36);
            flowMenu.Name = "flowMenu";
            flowMenu.Size = new Size(482, 446);
            flowMenu.TabIndex = 1;
            // 
            // pnlCarrito
            // 
            pnlCarrito.BackColor = Color.White;
            pnlCarrito.BorderStyle = BorderStyle.FixedSingle;
            pnlCarrito.Controls.Add(dgvCarrito);
            pnlCarrito.Controls.Add(pnlAccionesCarrito);
            pnlCarrito.Controls.Add(pnlBottomCarrito);
            pnlCarrito.Controls.Add(lblCarritoTit);
            pnlCarrito.Dock = DockStyle.Fill;
            pnlCarrito.Location = new Point(514, 8);
            pnlCarrito.Margin = new Padding(0);
            pnlCarrito.Name = "pnlCarrito";
            pnlCarrito.Padding = new Padding(12);
            pnlCarrito.Size = new Size(422, 494);
            pnlCarrito.TabIndex = 1;
            // 
            // lblCarritoTit
            // 
            lblCarritoTit.Dock = DockStyle.Top;
            lblCarritoTit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCarritoTit.Location = new Point(12, 12);
            lblCarritoTit.Name = "lblCarritoTit";
            lblCarritoTit.Size = new Size(396, 26);
            lblCarritoTit.TabIndex = 0;
            lblCarritoTit.Text = "Tu Pedido Actual";
            // 
            // dgvCarrito
            // 
            dgvCarrito.AllowUserToAddRows = false;
            dgvCarrito.AllowUserToDeleteRows = false;
            dgvCarrito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCarrito.BackgroundColor = Color.White;
            dgvCarrito.BorderStyle = BorderStyle.None;
            dgvCarrito.Dock = DockStyle.Fill;
            dgvCarrito.Location = new Point(12, 38);
            dgvCarrito.MultiSelect = false;
            dgvCarrito.Name = "dgvCarrito";
            dgvCarrito.ReadOnly = true;
            dgvCarrito.RowHeadersVisible = false;
            dgvCarrito.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCarrito.Size = new Size(396, 174);
            dgvCarrito.TabIndex = 1;
            // 
            // pnlAccionesCarrito
            // 
            pnlAccionesCarrito.Controls.Add(btnMas);
            pnlAccionesCarrito.Controls.Add(btnMenos);
            pnlAccionesCarrito.Controls.Add(btnQuitar);
            pnlAccionesCarrito.Controls.Add(btnNotaPlatillo);
            pnlAccionesCarrito.Dock = DockStyle.Bottom;
            pnlAccionesCarrito.Location = new Point(12, 212);
            pnlAccionesCarrito.Name = "pnlAccionesCarrito";
            pnlAccionesCarrito.Padding = new Padding(0, 4, 0, 4);
            pnlAccionesCarrito.Size = new Size(396, 36);
            pnlAccionesCarrito.TabIndex = 2;
            // 
            // btnMas
            // 
            btnMas.BackColor = Color.White;
            btnMas.Cursor = Cursors.Hand;
            btnMas.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnMas.FlatStyle = FlatStyle.Flat;
            btnMas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnMas.Location = new Point(0, 4);
            btnMas.Margin = new Padding(0, 0, 6, 0);
            btnMas.Name = "btnMas";
            btnMas.Size = new Size(34, 28);
            btnMas.TabIndex = 0;
            btnMas.Text = "+";
            btnMas.UseVisualStyleBackColor = false;
            btnMas.Click += btnMas_Click;
            // 
            // btnMenos
            // 
            btnMenos.BackColor = Color.White;
            btnMenos.Cursor = Cursors.Hand;
            btnMenos.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnMenos.FlatStyle = FlatStyle.Flat;
            btnMenos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnMenos.Location = new Point(40, 4);
            btnMenos.Margin = new Padding(0, 0, 6, 0);
            btnMenos.Name = "btnMenos";
            btnMenos.Size = new Size(34, 28);
            btnMenos.TabIndex = 1;
            btnMenos.Text = "−";
            btnMenos.UseVisualStyleBackColor = false;
            btnMenos.Click += btnMenos_Click;
            // 
            // btnQuitar
            // 
            btnQuitar.BackColor = Color.White;
            btnQuitar.Cursor = Cursors.Hand;
            btnQuitar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnQuitar.FlatStyle = FlatStyle.Flat;
            btnQuitar.Font = new Font("Segoe UI", 8.5F);
            btnQuitar.ForeColor = Color.FromArgb(220, 38, 38);
            btnQuitar.Location = new Point(80, 4);
            btnQuitar.Margin = new Padding(0, 0, 6, 0);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(64, 28);
            btnQuitar.TabIndex = 2;
            btnQuitar.Text = "Quitar";
            btnQuitar.UseVisualStyleBackColor = false;
            btnQuitar.Click += btnQuitar_Click;
            // 
            // btnNotaPlatillo
            // 
            btnNotaPlatillo.BackColor = Color.FromArgb(239, 246, 255);
            btnNotaPlatillo.Cursor = Cursors.Hand;
            btnNotaPlatillo.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnNotaPlatillo.FlatStyle = FlatStyle.Flat;
            btnNotaPlatillo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnNotaPlatillo.ForeColor = Color.FromArgb(29, 78, 216);
            btnNotaPlatillo.Location = new Point(150, 4);
            btnNotaPlatillo.Margin = new Padding(0);
            btnNotaPlatillo.Name = "btnNotaPlatillo";
            btnNotaPlatillo.Size = new Size(160, 28);
            btnNotaPlatillo.TabIndex = 3;
            btnNotaPlatillo.Text = "✎ Nota para cocina";
            btnNotaPlatillo.UseVisualStyleBackColor = false;
            btnNotaPlatillo.Click += btnNotaPlatillo_Click;
            // 
            // pnlBottomCarrito
            // 
            pnlBottomCarrito.Controls.Add(btnEnviarPedido);
            pnlBottomCarrito.Controls.Add(btnVaciar);
            pnlBottomCarrito.Controls.Add(lblTotalCarrito);
            pnlBottomCarrito.Controls.Add(lblTiempoEst);
            pnlBottomCarrito.Controls.Add(txtInstrucciones);
            pnlBottomCarrito.Controls.Add(lblInst);
            pnlBottomCarrito.Controls.Add(dtpHoraDeseada);
            pnlBottomCarrito.Controls.Add(lblHoraDeseada);
            pnlBottomCarrito.Controls.Add(numComensales);
            pnlBottomCarrito.Controls.Add(lblComensales);
            pnlBottomCarrito.Controls.Add(numMesa);
            pnlBottomCarrito.Controls.Add(lblMesa);
            pnlBottomCarrito.Controls.Add(chkRoomService);
            pnlBottomCarrito.Dock = DockStyle.Bottom;
            pnlBottomCarrito.Location = new Point(12, 248);
            pnlBottomCarrito.Name = "pnlBottomCarrito";
            pnlBottomCarrito.Size = new Size(396, 232);
            pnlBottomCarrito.TabIndex = 3;
            // 
            // chkRoomService
            // 
            chkRoomService.AutoSize = true;
            chkRoomService.Checked = true;
            chkRoomService.CheckState = CheckState.Checked;
            chkRoomService.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkRoomService.Location = new Point(0, 4);
            chkRoomService.Name = "chkRoomService";
            chkRoomService.Size = new Size(274, 19);
            chkRoomService.TabIndex = 0;
            chkRoomService.Text = "Room Service (enviar a habitación, +₡2,500)";
            chkRoomService.CheckedChanged += chkRoomService_CheckedChanged;
            // 
            // lblMesa
            // 
            lblMesa.AutoSize = true;
            lblMesa.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblMesa.Location = new Point(0, 30);
            lblMesa.Name = "lblMesa";
            lblMesa.Size = new Size(46, 15);
            lblMesa.TabIndex = 1;
            lblMesa.Text = "Mesa #";
            // 
            // numMesa
            // 
            numMesa.Enabled = false;
            numMesa.Location = new Point(0, 48);
            numMesa.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            numMesa.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMesa.Name = "numMesa";
            numMesa.Size = new Size(80, 24);
            numMesa.TabIndex = 2;
            numMesa.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblComensales
            // 
            lblComensales.AutoSize = true;
            lblComensales.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblComensales.Location = new Point(98, 30);
            lblComensales.Name = "lblComensales";
            lblComensales.Size = new Size(76, 15);
            lblComensales.TabIndex = 3;
            lblComensales.Text = "Comensales";
            // 
            // numComensales
            // 
            numComensales.Location = new Point(98, 48);
            numComensales.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numComensales.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numComensales.Name = "numComensales";
            numComensales.Size = new Size(84, 24);
            numComensales.TabIndex = 4;
            numComensales.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblHoraDeseada
            // 
            lblHoraDeseada.AutoSize = true;
            lblHoraDeseada.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblHoraDeseada.Location = new Point(200, 30);
            lblHoraDeseada.Name = "lblHoraDeseada";
            lblHoraDeseada.Size = new Size(86, 15);
            lblHoraDeseada.TabIndex = 5;
            lblHoraDeseada.Text = "Hora deseada";
            // 
            // dtpHoraDeseada
            // 
            dtpHoraDeseada.CustomFormat = "HH:mm";
            dtpHoraDeseada.Format = DateTimePickerFormat.Custom;
            dtpHoraDeseada.Location = new Point(200, 48);
            dtpHoraDeseada.Name = "dtpHoraDeseada";
            dtpHoraDeseada.ShowUpDown = true;
            dtpHoraDeseada.Size = new Size(92, 24);
            dtpHoraDeseada.TabIndex = 6;
            // 
            // lblInst
            // 
            lblInst.AutoSize = true;
            lblInst.Font = new Font("Segoe UI", 8.5F);
            lblInst.ForeColor = Color.FromArgb(100, 116, 139);
            lblInst.Location = new Point(0, 80);
            lblInst.Name = "lblInst";
            lblInst.Size = new Size(278, 15);
            lblInst.TabIndex = 7;
            lblInst.Text = "Instrucciones generales (alergias, sin sal, cubiertos...)";
            // 
            // txtInstrucciones
            // 
            txtInstrucciones.BorderStyle = BorderStyle.FixedSingle;
            txtInstrucciones.Location = new Point(0, 98);
            txtInstrucciones.MaxLength = 300;
            txtInstrucciones.Name = "txtInstrucciones";
            txtInstrucciones.Size = new Size(392, 24);
            txtInstrucciones.TabIndex = 8;
            // 
            // lblTiempoEst
            // 
            lblTiempoEst.AutoSize = true;
            lblTiempoEst.Font = new Font("Segoe UI", 8.5F);
            lblTiempoEst.ForeColor = Color.FromArgb(100, 116, 139);
            lblTiempoEst.Location = new Point(0, 128);
            lblTiempoEst.Name = "lblTiempoEst";
            lblTiempoEst.Size = new Size(165, 15);
            lblTiempoEst.TabIndex = 9;
            lblTiempoEst.Text = "Preparación estimada: —";
            // 
            // lblTotalCarrito
            // 
            lblTotalCarrito.AutoSize = true;
            lblTotalCarrito.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalCarrito.ForeColor = Color.FromArgb(37, 99, 235);
            lblTotalCarrito.Location = new Point(0, 148);
            lblTotalCarrito.Name = "lblTotalCarrito";
            lblTotalCarrito.Size = new Size(105, 21);
            lblTotalCarrito.TabIndex = 10;
            lblTotalCarrito.Text = "Total: ₡0.00";
            // 
            // btnVaciar
            // 
            btnVaciar.BackColor = Color.White;
            btnVaciar.Cursor = Cursors.Hand;
            btnVaciar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnVaciar.FlatStyle = FlatStyle.Flat;
            btnVaciar.Location = new Point(0, 184);
            btnVaciar.Name = "btnVaciar";
            btnVaciar.Size = new Size(106, 38);
            btnVaciar.TabIndex = 11;
            btnVaciar.Text = "Vaciar";
            btnVaciar.UseVisualStyleBackColor = false;
            btnVaciar.Click += btnVaciar_Click;
            // 
            // btnEnviarPedido
            // 
            btnEnviarPedido.BackColor = Color.FromArgb(22, 163, 74);
            btnEnviarPedido.Cursor = Cursors.Hand;
            btnEnviarPedido.FlatAppearance.BorderSize = 0;
            btnEnviarPedido.FlatStyle = FlatStyle.Flat;
            btnEnviarPedido.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEnviarPedido.ForeColor = Color.White;
            btnEnviarPedido.Location = new Point(116, 184);
            btnEnviarPedido.Name = "btnEnviarPedido";
            btnEnviarPedido.Size = new Size(276, 38);
            btnEnviarPedido.TabIndex = 12;
            btnEnviarPedido.Text = "Enviar Pedido a Cocina";
            btnEnviarPedido.UseVisualStyleBackColor = false;
            btnEnviarPedido.Click += btnEnviarPedido_Click;
            // 
            // tabMisPedidos
            // 
            tabMisPedidos.BackColor = Color.FromArgb(248, 250, 252);
            tabMisPedidos.Controls.Add(pnlSplitMisPedidos);
            tabMisPedidos.Controls.Add(pnlTopMisPedidos);
            tabMisPedidos.Location = new Point(4, 26);
            tabMisPedidos.Name = "tabMisPedidos";
            tabMisPedidos.Padding = new Padding(8);
            tabMisPedidos.Size = new Size(952, 570);
            tabMisPedidos.TabIndex = 1;
            tabMisPedidos.Text = "Mis Pedidos";
            // 
            // pnlTopMisPedidos
            // 
            pnlTopMisPedidos.BackColor = Color.White;
            pnlTopMisPedidos.BorderStyle = BorderStyle.FixedSingle;
            pnlTopMisPedidos.Controls.Add(lblActCliente);
            pnlTopMisPedidos.Controls.Add(chkAutoRefrescoCliente);
            pnlTopMisPedidos.Controls.Add(btnCancelarMiPedido);
            pnlTopMisPedidos.Controls.Add(btnRefrescarPedidos);
            pnlTopMisPedidos.Dock = DockStyle.Top;
            pnlTopMisPedidos.Location = new Point(8, 8);
            pnlTopMisPedidos.Name = "pnlTopMisPedidos";
            pnlTopMisPedidos.Size = new Size(936, 48);
            pnlTopMisPedidos.TabIndex = 0;
            // 
            // btnRefrescarPedidos
            // 
            btnRefrescarPedidos.BackColor = Color.White;
            btnRefrescarPedidos.Cursor = Cursors.Hand;
            btnRefrescarPedidos.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefrescarPedidos.FlatStyle = FlatStyle.Flat;
            btnRefrescarPedidos.Location = new Point(12, 8);
            btnRefrescarPedidos.Name = "btnRefrescarPedidos";
            btnRefrescarPedidos.Size = new Size(135, 30);
            btnRefrescarPedidos.TabIndex = 0;
            btnRefrescarPedidos.Text = "↻ Actualizar Estado";
            btnRefrescarPedidos.UseVisualStyleBackColor = false;
            btnRefrescarPedidos.Click += btnRefrescarPedidos_Click;
            // 
            // btnCancelarMiPedido
            // 
            btnCancelarMiPedido.BackColor = Color.FromArgb(220, 38, 38);
            btnCancelarMiPedido.Cursor = Cursors.Hand;
            btnCancelarMiPedido.FlatAppearance.BorderSize = 0;
            btnCancelarMiPedido.FlatStyle = FlatStyle.Flat;
            btnCancelarMiPedido.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelarMiPedido.ForeColor = Color.White;
            btnCancelarMiPedido.Location = new Point(157, 8);
            btnCancelarMiPedido.Name = "btnCancelarMiPedido";
            btnCancelarMiPedido.Size = new Size(145, 30);
            btnCancelarMiPedido.TabIndex = 1;
            btnCancelarMiPedido.Text = "✕ Cancelar Pedido";
            btnCancelarMiPedido.UseVisualStyleBackColor = false;
            btnCancelarMiPedido.Click += btnCancelarMiPedido_Click;
            // 
            // chkAutoRefrescoCliente
            // 
            chkAutoRefrescoCliente.AutoSize = true;
            chkAutoRefrescoCliente.Checked = true;
            chkAutoRefrescoCliente.CheckState = CheckState.Checked;
            chkAutoRefrescoCliente.Font = new Font("Segoe UI", 9F);
            chkAutoRefrescoCliente.Location = new Point(320, 14);
            chkAutoRefrescoCliente.Name = "chkAutoRefrescoCliente";
            chkAutoRefrescoCliente.Size = new Size(155, 19);
            chkAutoRefrescoCliente.TabIndex = 2;
            chkAutoRefrescoCliente.Text = "Auto-actualizar (20s)";
            chkAutoRefrescoCliente.CheckedChanged += chkAutoRefrescoCliente_CheckedChanged;
            // 
            // lblActCliente
            // 
            lblActCliente.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblActCliente.Font = new Font("Segoe UI", 8.5F);
            lblActCliente.ForeColor = Color.FromArgb(100, 116, 139);
            lblActCliente.Location = new Point(718, 14);
            lblActCliente.Name = "lblActCliente";
            lblActCliente.Size = new Size(204, 20);
            lblActCliente.TabIndex = 3;
            lblActCliente.Text = "Listo";
            lblActCliente.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlSplitMisPedidos
            // 
            pnlSplitMisPedidos.ColumnCount = 2;
            pnlSplitMisPedidos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            pnlSplitMisPedidos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            pnlSplitMisPedidos.Controls.Add(pnlTablaMisPedidos, 0, 0);
            pnlSplitMisPedidos.Controls.Add(pnlSeguimiento, 1, 0);
            pnlSplitMisPedidos.Dock = DockStyle.Fill;
            pnlSplitMisPedidos.Location = new Point(8, 56);
            pnlSplitMisPedidos.Name = "pnlSplitMisPedidos";
            pnlSplitMisPedidos.Padding = new Padding(0, 8, 0, 0);
            pnlSplitMisPedidos.RowCount = 1;
            pnlSplitMisPedidos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlSplitMisPedidos.Size = new Size(936, 506);
            pnlSplitMisPedidos.TabIndex = 1;
            // 
            // pnlTablaMisPedidos
            // 
            pnlTablaMisPedidos.BackColor = Color.White;
            pnlTablaMisPedidos.BorderStyle = BorderStyle.FixedSingle;
            pnlTablaMisPedidos.Controls.Add(dgvMisPedidos);
            pnlTablaMisPedidos.Controls.Add(lblTitMisPedidos);
            pnlTablaMisPedidos.Dock = DockStyle.Fill;
            pnlTablaMisPedidos.Location = new Point(0, 8);
            pnlTablaMisPedidos.Margin = new Padding(0, 0, 10, 0);
            pnlTablaMisPedidos.Name = "pnlTablaMisPedidos";
            pnlTablaMisPedidos.Padding = new Padding(10);
            pnlTablaMisPedidos.Size = new Size(504, 498);
            pnlTablaMisPedidos.TabIndex = 0;
            // 
            // lblTitMisPedidos
            // 
            lblTitMisPedidos.Dock = DockStyle.Top;
            lblTitMisPedidos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitMisPedidos.Location = new Point(10, 10);
            lblTitMisPedidos.Name = "lblTitMisPedidos";
            lblTitMisPedidos.Size = new Size(482, 26);
            lblTitMisPedidos.TabIndex = 0;
            lblTitMisPedidos.Text = "Historial y Estado de Mis Pedidos";
            // 
            // dgvMisPedidos
            // 
            dgvMisPedidos.AllowUserToAddRows = false;
            dgvMisPedidos.AllowUserToDeleteRows = false;
            dgvMisPedidos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMisPedidos.BackgroundColor = Color.White;
            dgvMisPedidos.BorderStyle = BorderStyle.None;
            dgvMisPedidos.Dock = DockStyle.Fill;
            dgvMisPedidos.Location = new Point(10, 36);
            dgvMisPedidos.MultiSelect = false;
            dgvMisPedidos.Name = "dgvMisPedidos";
            dgvMisPedidos.ReadOnly = true;
            dgvMisPedidos.RowHeadersVisible = false;
            dgvMisPedidos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMisPedidos.Size = new Size(482, 450);
            dgvMisPedidos.TabIndex = 1;
            dgvMisPedidos.CellFormatting += dgvMisPedidos_CellFormatting;
            dgvMisPedidos.SelectionChanged += dgvMisPedidos_SelectionChanged;
            // 
            // pnlSeguimiento
            // 
            pnlSeguimiento.BackColor = Color.White;
            pnlSeguimiento.BorderStyle = BorderStyle.FixedSingle;
            pnlSeguimiento.Controls.Add(dgvDetalleMiPedido);
            pnlSeguimiento.Controls.Add(lblSegTotal);
            pnlSeguimiento.Controls.Add(pnlSegHeader);
            pnlSeguimiento.Dock = DockStyle.Fill;
            pnlSeguimiento.Location = new Point(514, 8);
            pnlSeguimiento.Margin = new Padding(0);
            pnlSeguimiento.Name = "pnlSeguimiento";
            pnlSeguimiento.Padding = new Padding(12);
            pnlSeguimiento.Size = new Size(422, 498);
            pnlSeguimiento.TabIndex = 1;
            // 
            // pnlSegHeader
            // 
            pnlSegHeader.Controls.Add(lblSegInstrucciones);
            pnlSegHeader.Controls.Add(lblSegInfo);
            pnlSegHeader.Controls.Add(pnlPasos);
            pnlSegHeader.Controls.Add(lblSegCodigo);
            pnlSegHeader.Dock = DockStyle.Top;
            pnlSegHeader.Location = new Point(12, 12);
            pnlSegHeader.Name = "pnlSegHeader";
            pnlSegHeader.Size = new Size(396, 174);
            pnlSegHeader.TabIndex = 0;
            // 
            // lblSegCodigo
            // 
            lblSegCodigo.Dock = DockStyle.Top;
            lblSegCodigo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSegCodigo.ForeColor = Color.FromArgb(15, 23, 42);
            lblSegCodigo.Location = new Point(0, 0);
            lblSegCodigo.Name = "lblSegCodigo";
            lblSegCodigo.Size = new Size(396, 26);
            lblSegCodigo.TabIndex = 0;
            lblSegCodigo.Text = "Seguimiento del Pedido";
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
            pnlPasos.Location = new Point(0, 26);
            pnlPasos.Name = "pnlPasos";
            pnlPasos.Padding = new Padding(0, 4, 0, 4);
            pnlPasos.RowCount = 1;
            pnlPasos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlPasos.Size = new Size(396, 36);
            pnlPasos.TabIndex = 1;
            // 
            // lblPaso1
            // 
            lblPaso1.BackColor = Color.FromArgb(241, 245, 249);
            lblPaso1.Dock = DockStyle.Fill;
            lblPaso1.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPaso1.ForeColor = Color.FromArgb(100, 116, 139);
            lblPaso1.Location = new Point(2, 6);
            lblPaso1.Margin = new Padding(2);
            lblPaso1.Name = "lblPaso1";
            lblPaso1.Size = new Size(95, 24);
            lblPaso1.TabIndex = 0;
            lblPaso1.Text = "1. Recibido";
            lblPaso1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPaso2
            // 
            lblPaso2.BackColor = Color.FromArgb(241, 245, 249);
            lblPaso2.Dock = DockStyle.Fill;
            lblPaso2.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPaso2.ForeColor = Color.FromArgb(100, 116, 139);
            lblPaso2.Location = new Point(101, 6);
            lblPaso2.Margin = new Padding(2);
            lblPaso2.Name = "lblPaso2";
            lblPaso2.Size = new Size(95, 24);
            lblPaso2.TabIndex = 1;
            lblPaso2.Text = "2. En Cocina";
            lblPaso2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPaso3
            // 
            lblPaso3.BackColor = Color.FromArgb(241, 245, 249);
            lblPaso3.Dock = DockStyle.Fill;
            lblPaso3.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPaso3.ForeColor = Color.FromArgb(100, 116, 139);
            lblPaso3.Location = new Point(200, 6);
            lblPaso3.Margin = new Padding(2);
            lblPaso3.Name = "lblPaso3";
            lblPaso3.Size = new Size(95, 24);
            lblPaso3.TabIndex = 2;
            lblPaso3.Text = "3. En Camino";
            lblPaso3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPaso4
            // 
            lblPaso4.BackColor = Color.FromArgb(241, 245, 249);
            lblPaso4.Dock = DockStyle.Fill;
            lblPaso4.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPaso4.ForeColor = Color.FromArgb(100, 116, 139);
            lblPaso4.Location = new Point(299, 6);
            lblPaso4.Margin = new Padding(2);
            lblPaso4.Name = "lblPaso4";
            lblPaso4.Size = new Size(95, 24);
            lblPaso4.TabIndex = 3;
            lblPaso4.Text = "4. Entregado";
            lblPaso4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSegInfo
            // 
            lblSegInfo.Dock = DockStyle.Top;
            lblSegInfo.Font = new Font("Segoe UI", 9F);
            lblSegInfo.ForeColor = Color.FromArgb(51, 65, 85);
            lblSegInfo.Location = new Point(0, 62);
            lblSegInfo.Name = "lblSegInfo";
            lblSegInfo.Padding = new Padding(0, 4, 0, 0);
            lblSegInfo.Size = new Size(396, 56);
            lblSegInfo.TabIndex = 2;
            lblSegInfo.Text = "Selecciona un pedido para ver su estado y detalle.";
            // 
            // lblSegInstrucciones
            // 
            lblSegInstrucciones.BackColor = Color.FromArgb(248, 250, 252);
            lblSegInstrucciones.BorderStyle = BorderStyle.FixedSingle;
            lblSegInstrucciones.Dock = DockStyle.Fill;
            lblSegInstrucciones.Font = new Font("Segoe UI", 8.5F);
            lblSegInstrucciones.ForeColor = Color.FromArgb(71, 85, 105);
            lblSegInstrucciones.Location = new Point(0, 118);
            lblSegInstrucciones.Name = "lblSegInstrucciones";
            lblSegInstrucciones.Padding = new Padding(8, 4, 8, 4);
            lblSegInstrucciones.Size = new Size(396, 56);
            lblSegInstrucciones.TabIndex = 3;
            lblSegInstrucciones.Text = "Instrucciones: —";
            // 
            // lblSegTotal
            // 
            lblSegTotal.BackColor = Color.FromArgb(248, 250, 252);
            lblSegTotal.Dock = DockStyle.Bottom;
            lblSegTotal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSegTotal.ForeColor = Color.FromArgb(15, 23, 42);
            lblSegTotal.Location = new Point(12, 456);
            lblSegTotal.Name = "lblSegTotal";
            lblSegTotal.Padding = new Padding(8, 0, 8, 0);
            lblSegTotal.Size = new Size(396, 28);
            lblSegTotal.TabIndex = 2;
            lblSegTotal.Text = "Total: ₡0.00";
            lblSegTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvDetalleMiPedido
            // 
            dgvDetalleMiPedido.AllowUserToAddRows = false;
            dgvDetalleMiPedido.AllowUserToDeleteRows = false;
            dgvDetalleMiPedido.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalleMiPedido.BackgroundColor = Color.White;
            dgvDetalleMiPedido.BorderStyle = BorderStyle.None;
            dgvDetalleMiPedido.Dock = DockStyle.Fill;
            dgvDetalleMiPedido.Location = new Point(12, 186);
            dgvDetalleMiPedido.Name = "dgvDetalleMiPedido";
            dgvDetalleMiPedido.ReadOnly = true;
            dgvDetalleMiPedido.RowHeadersVisible = false;
            dgvDetalleMiPedido.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalleMiPedido.Size = new Size(396, 270);
            dgvDetalleMiPedido.TabIndex = 1;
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
            lblLoading.Text = "Cargando menú gastronómico...";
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
            // tmrMisPedidos
            // 
            tmrMisPedidos.Interval = 20000;
            tmrMisPedidos.Tick += tmrMisPedidos_Tick;
            // 
            // FrmRestauranteHuespedes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(960, 600);
            Controls.Add(tabControl);
            Controls.Add(pnlLoading);
            Name = "FrmRestauranteHuespedes";
            Text = "Restaurante y Room Service";
            Load += FrmRestauranteHuespedes_Load;
            tabControl.ResumeLayout(false);
            tabPedir.ResumeLayout(false);
            pnlSplit.ResumeLayout(false);
            pnlMenu.ResumeLayout(false);
            pnlCarrito.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).EndInit();
            pnlAccionesCarrito.ResumeLayout(false);
            pnlBottomCarrito.ResumeLayout(false);
            pnlBottomCarrito.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numComensales).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMesa).EndInit();
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            tabMisPedidos.ResumeLayout(false);
            pnlSplitMisPedidos.ResumeLayout(false);
            pnlTablaMisPedidos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMisPedidos).EndInit();
            pnlSeguimiento.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDetalleMiPedido).EndInit();
            pnlSegHeader.ResumeLayout(false);
            pnlPasos.ResumeLayout(false);
            pnlTopMisPedidos.ResumeLayout(false);
            pnlTopMisPedidos.PerformLayout();
            pnlLoading.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl = null!;
        private TabPage tabPedir = null!;
        private Panel pnlTop = null!;
        private Label lblCat = null!;
        private ComboBox cboCategoria = null!;
        private Label lblRes = null!;
        private ComboBox cboReservacion = null!;
        private Button btnRefrescar = null!;
        private TableLayoutPanel pnlSplit = null!;
        private Panel pnlMenu = null!;
        private Label lblMenuTit = null!;
        private FlowLayoutPanel flowMenu = null!;
        private Panel pnlCarrito = null!;
        private Label lblCarritoTit = null!;
        private DataGridView dgvCarrito = null!;
        private FlowLayoutPanel pnlAccionesCarrito = null!;
        private Button btnMas = null!;
        private Button btnMenos = null!;
        private Button btnQuitar = null!;
        private Button btnNotaPlatillo = null!;
        private Panel pnlBottomCarrito = null!;
        private CheckBox chkRoomService = null!;
        private Label lblMesa = null!;
        private NumericUpDown numMesa = null!;
        private Label lblComensales = null!;
        private NumericUpDown numComensales = null!;
        private Label lblHoraDeseada = null!;
        private DateTimePicker dtpHoraDeseada = null!;
        private Label lblInst = null!;
        private TextBox txtInstrucciones = null!;
        private Label lblTiempoEst = null!;
        private Label lblTotalCarrito = null!;
        private Button btnVaciar = null!;
        private Button btnEnviarPedido = null!;
        private TabPage tabMisPedidos = null!;
        private Panel pnlTopMisPedidos = null!;
        private Button btnRefrescarPedidos = null!;
        private Button btnCancelarMiPedido = null!;
        private CheckBox chkAutoRefrescoCliente = null!;
        private Label lblActCliente = null!;
        private TableLayoutPanel pnlSplitMisPedidos = null!;
        private Panel pnlTablaMisPedidos = null!;
        private Label lblTitMisPedidos = null!;
        private DataGridView dgvMisPedidos = null!;
        private Panel pnlSeguimiento = null!;
        private Panel pnlSegHeader = null!;
        private Label lblSegCodigo = null!;
        private TableLayoutPanel pnlPasos = null!;
        private Label lblPaso1 = null!;
        private Label lblPaso2 = null!;
        private Label lblPaso3 = null!;
        private Label lblPaso4 = null!;
        private Label lblSegInfo = null!;
        private Label lblSegInstrucciones = null!;
        private DataGridView dgvDetalleMiPedido = null!;
        private Label lblSegTotal = null!;
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
        private System.Windows.Forms.Timer tmrMisPedidos = null!;
    }
}
