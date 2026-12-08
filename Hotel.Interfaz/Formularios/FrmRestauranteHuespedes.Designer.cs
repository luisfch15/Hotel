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
            pnlTop = new Panel();
            btnRefrescar = new Button();
            cboReservacion = new ComboBox();
            lblRes = new Label();
            cboCategoria = new ComboBox();
            lblCat = new Label();
            pnlSplit = new TableLayoutPanel();
            pnlMenu = new Panel();
            flowMenu = new FlowLayoutPanel();
            lblMenuTit = new Label();
            pnlCarrito = new Panel();
            dgvCarrito = new DataGridView();
            lblCarritoTit = new Label();
            pnlBottomCarrito = new Panel();
            btnEnviarPedido = new Button();
            btnVaciar = new Button();
            lblTotalCarrito = new Label();
            txtInstrucciones = new TextBox();
            lblInst = new Label();
            chkRoomService = new CheckBox();
            pnlLoading = new Panel();
            pbLoading = new ProgressBar();
            lblLoading = new Label();
            pnlTop.SuspendLayout();
            pnlSplit.SuspendLayout();
            pnlMenu.SuspendLayout();
            pnlCarrito.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).BeginInit();
            pnlBottomCarrito.SuspendLayout();
            pnlLoading.SuspendLayout();
            SuspendLayout();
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
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(960, 56);
            pnlTop.TabIndex = 0;
            // 
            // lblCat
            // 
            lblCat.AutoSize = true;
            lblCat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCat.Location = new Point(14, 18);
            lblCat.Name = "lblCat";
            lblCat.Size = new Size(68, 15);
            lblCat.TabIndex = 0;
            lblCat.Text = "Categoría:";
            // 
            // cboCategoria
            // 
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.Location = new Point(88, 15);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(185, 23);
            cboCategoria.TabIndex = 1;
            cboCategoria.SelectedIndexChanged += cboCategoria_SelectedIndexChanged;
            // 
            // lblRes
            // 
            lblRes.AutoSize = true;
            lblRes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRes.Location = new Point(290, 18);
            lblRes.Name = "lblRes";
            lblRes.Size = new Size(138, 15);
            lblRes.TabIndex = 2;
            lblRes.Text = "Cargar a reservación:";
            // 
            // cboReservacion
            // 
            cboReservacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReservacion.Location = new Point(434, 15);
            cboReservacion.Name = "cboReservacion";
            cboReservacion.Size = new Size(260, 23);
            cboReservacion.TabIndex = 3;
            // 
            // btnRefrescar
            // 
            btnRefrescar.BackColor = Color.White;
            btnRefrescar.Cursor = Cursors.Hand;
            btnRefrescar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefrescar.FlatStyle = FlatStyle.Flat;
            btnRefrescar.Location = new Point(710, 11);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(140, 32);
            btnRefrescar.TabIndex = 4;
            btnRefrescar.Text = "↻ Actualizar Menú";
            btnRefrescar.UseVisualStyleBackColor = false;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // pnlSplit
            // 
            pnlSplit.ColumnCount = 2;
            pnlSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            pnlSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            pnlSplit.Controls.Add(pnlMenu, 0, 0);
            pnlSplit.Controls.Add(pnlCarrito, 1, 0);
            pnlSplit.Dock = DockStyle.Fill;
            pnlSplit.Location = new Point(0, 56);
            pnlSplit.Name = "pnlSplit";
            pnlSplit.Padding = new Padding(0, 10, 0, 0);
            pnlSplit.RowCount = 1;
            pnlSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlSplit.Size = new Size(960, 544);
            pnlSplit.TabIndex = 1;
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.White;
            pnlMenu.BorderStyle = BorderStyle.FixedSingle;
            pnlMenu.Controls.Add(flowMenu);
            pnlMenu.Controls.Add(lblMenuTit);
            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.Location = new Point(0, 10);
            pnlMenu.Margin = new Padding(0, 0, 10, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Padding = new Padding(12);
            pnlMenu.Size = new Size(585, 534);
            pnlMenu.TabIndex = 0;
            // 
            // lblMenuTit
            // 
            lblMenuTit.Dock = DockStyle.Top;
            lblMenuTit.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblMenuTit.Location = new Point(12, 12);
            lblMenuTit.Name = "lblMenuTit";
            lblMenuTit.Size = new Size(559, 28);
            lblMenuTit.TabIndex = 0;
            lblMenuTit.Text = "Menú Disponible (haz clic en '+ Agregar')";
            // 
            // flowMenu
            // 
            flowMenu.AutoScroll = true;
            flowMenu.BackColor = Color.White;
            flowMenu.Dock = DockStyle.Fill;
            flowMenu.Location = new Point(12, 40);
            flowMenu.Name = "flowMenu";
            flowMenu.Size = new Size(559, 480);
            flowMenu.TabIndex = 1;
            // 
            // pnlCarrito
            // 
            pnlCarrito.BackColor = Color.White;
            pnlCarrito.BorderStyle = BorderStyle.FixedSingle;
            pnlCarrito.Controls.Add(dgvCarrito);
            pnlCarrito.Controls.Add(lblCarritoTit);
            pnlCarrito.Controls.Add(pnlBottomCarrito);
            pnlCarrito.Dock = DockStyle.Fill;
            pnlCarrito.Location = new Point(595, 10);
            pnlCarrito.Margin = new Padding(0);
            pnlCarrito.Name = "pnlCarrito";
            pnlCarrito.Padding = new Padding(14);
            pnlCarrito.Size = new Size(365, 534);
            pnlCarrito.TabIndex = 1;
            // 
            // lblCarritoTit
            // 
            lblCarritoTit.Dock = DockStyle.Top;
            lblCarritoTit.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCarritoTit.Location = new Point(14, 14);
            lblCarritoTit.Name = "lblCarritoTit";
            lblCarritoTit.Size = new Size(335, 28);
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
            dgvCarrito.Location = new Point(14, 42);
            dgvCarrito.Name = "dgvCarrito";
            dgvCarrito.ReadOnly = true;
            dgvCarrito.RowHeadersVisible = false;
            dgvCarrito.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCarrito.Size = new Size(335, 282);
            dgvCarrito.TabIndex = 1;
            // 
            // pnlBottomCarrito
            // 
            pnlBottomCarrito.Controls.Add(btnEnviarPedido);
            pnlBottomCarrito.Controls.Add(btnVaciar);
            pnlBottomCarrito.Controls.Add(lblTotalCarrito);
            pnlBottomCarrito.Controls.Add(txtInstrucciones);
            pnlBottomCarrito.Controls.Add(lblInst);
            pnlBottomCarrito.Controls.Add(chkRoomService);
            pnlBottomCarrito.Dock = DockStyle.Bottom;
            pnlBottomCarrito.Location = new Point(14, 324);
            pnlBottomCarrito.Name = "pnlBottomCarrito";
            pnlBottomCarrito.Size = new Size(335, 194);
            pnlBottomCarrito.TabIndex = 2;
            // 
            // chkRoomService
            // 
            chkRoomService.AutoSize = true;
            chkRoomService.Checked = true;
            chkRoomService.CheckState = CheckState.Checked;
            chkRoomService.Location = new Point(0, 8);
            chkRoomService.Name = "chkRoomService";
            chkRoomService.Size = new Size(275, 19);
            chkRoomService.TabIndex = 0;
            chkRoomService.Text = "Room Service (cargar al folio de habitación)";
            chkRoomService.CheckedChanged += chkRoomService_CheckedChanged;
            // 
            // lblInst
            // 
            lblInst.AutoSize = true;
            lblInst.Font = new Font("Segoe UI", 8.5F);
            lblInst.ForeColor = Color.FromArgb(100, 116, 139);
            lblInst.Location = new Point(0, 34);
            lblInst.Name = "lblInst";
            lblInst.Size = new Size(230, 15);
            lblInst.TabIndex = 1;
            lblInst.Text = "Instrucciones especiales (sin sal, alergias...)";
            // 
            // txtInstrucciones
            // 
            txtInstrucciones.BorderStyle = BorderStyle.FixedSingle;
            txtInstrucciones.Location = new Point(0, 54);
            txtInstrucciones.Name = "txtInstrucciones";
            txtInstrucciones.Size = new Size(330, 23);
            txtInstrucciones.TabIndex = 2;
            // 
            // lblTotalCarrito
            // 
            lblTotalCarrito.AutoSize = true;
            lblTotalCarrito.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalCarrito.ForeColor = Color.FromArgb(37, 99, 235);
            lblTotalCarrito.Location = new Point(0, 90);
            lblTotalCarrito.Name = "lblTotalCarrito";
            lblTotalCarrito.Size = new Size(105, 21);
            lblTotalCarrito.TabIndex = 3;
            lblTotalCarrito.Text = "Total: $0.00";
            // 
            // btnVaciar
            // 
            btnVaciar.BackColor = Color.White;
            btnVaciar.Cursor = Cursors.Hand;
            btnVaciar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnVaciar.FlatStyle = FlatStyle.Flat;
            btnVaciar.Location = new Point(0, 134);
            btnVaciar.Name = "btnVaciar";
            btnVaciar.Size = new Size(102, 38);
            btnVaciar.TabIndex = 4;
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
            btnEnviarPedido.Location = new Point(112, 134);
            btnEnviarPedido.Name = "btnEnviarPedido";
            btnEnviarPedido.Size = new Size(218, 38);
            btnEnviarPedido.TabIndex = 5;
            btnEnviarPedido.Text = "Enviar Pedido a Cocina";
            btnEnviarPedido.UseVisualStyleBackColor = false;
            btnEnviarPedido.Click += btnEnviarPedido_Click;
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
            // FrmRestauranteHuespedes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(960, 600);
            Controls.Add(pnlSplit);
            Controls.Add(pnlTop);
            Controls.Add(pnlLoading);
            Name = "FrmRestauranteHuespedes";
            Text = "Restaurante y Room Service";
            Load += FrmRestauranteHuespedes_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlSplit.ResumeLayout(false);
            pnlMenu.ResumeLayout(false);
            pnlCarrito.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).EndInit();
            pnlBottomCarrito.ResumeLayout(false);
            pnlBottomCarrito.PerformLayout();
            pnlLoading.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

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
        private Panel pnlBottomCarrito = null!;
        private CheckBox chkRoomService = null!;
        private Label lblInst = null!;
        private TextBox txtInstrucciones = null!;
        private Label lblTotalCarrito = null!;
        private Button btnVaciar = null!;
        private Button btnEnviarPedido = null!;
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
    }
}
