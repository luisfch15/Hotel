namespace Hotel.Interfaz.Formularios
{
    partial class FrmMiEstadiaUsuario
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
            pnlHero = new Panel();
            lblSaldo = new Label();
            lblDetalleEstadia = new Label();
            lblEstadoReserva = new Label();
            lblSaludo = new Label();
            pnlAcciones = new FlowLayoutPanel();
            btnReservar = new Button();
            btnPedirRestaurante = new Button();
            btnActualizar = new Button();
            pnlTablas = new TableLayoutPanel();
            cardReservas = new Panel();
            dgvMisReservas = new DataGridView();
            lblMisReservas = new Label();
            cardPedidos = new Panel();
            dgvMisPedidos = new DataGridView();
            lblMisPedidos = new Label();
            pnlLoading = new Panel();
            pbLoading = new ProgressBar();
            lblLoading = new Label();
            pnlHero.SuspendLayout();
            pnlAcciones.SuspendLayout();
            pnlTablas.SuspendLayout();
            cardReservas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMisReservas).BeginInit();
            cardPedidos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMisPedidos).BeginInit();
            pnlLoading.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHero
            // 
            pnlHero.BackColor = Color.White;
            pnlHero.BorderStyle = BorderStyle.FixedSingle;
            pnlHero.Controls.Add(lblSaldo);
            pnlHero.Controls.Add(lblDetalleEstadia);
            pnlHero.Controls.Add(lblEstadoReserva);
            pnlHero.Controls.Add(lblSaludo);
            pnlHero.Dock = DockStyle.Top;
            pnlHero.Location = new Point(0, 0);
            pnlHero.Name = "pnlHero";
            pnlHero.Size = new Size(940, 140);
            pnlHero.TabIndex = 0;
            // 
            // lblSaludo
            // 
            lblSaludo.AutoSize = true;
            lblSaludo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblSaludo.ForeColor = Color.FromArgb(15, 23, 42);
            lblSaludo.Location = new Point(22, 16);
            lblSaludo.Name = "lblSaludo";
            lblSaludo.Size = new Size(195, 30);
            lblSaludo.TabIndex = 0;
            lblSaludo.Text = "Hola, Huésped";
            // 
            // lblEstadoReserva
            // 
            lblEstadoReserva.AutoSize = true;
            lblEstadoReserva.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEstadoReserva.ForeColor = Color.FromArgb(37, 99, 235);
            lblEstadoReserva.Location = new Point(22, 54);
            lblEstadoReserva.Name = "lblEstadoReserva";
            lblEstadoReserva.Size = new Size(210, 19);
            lblEstadoReserva.TabIndex = 1;
            lblEstadoReserva.Text = "Consultando tu reservación...";
            // 
            // lblDetalleEstadia
            // 
            lblDetalleEstadia.AutoSize = true;
            lblDetalleEstadia.Font = new Font("Segoe UI", 9.5F);
            lblDetalleEstadia.ForeColor = Color.FromArgb(100, 116, 139);
            lblDetalleEstadia.Location = new Point(22, 80);
            lblDetalleEstadia.Name = "lblDetalleEstadia";
            lblDetalleEstadia.Size = new Size(340, 17);
            lblDetalleEstadia.TabIndex = 2;
            lblDetalleEstadia.Text = "Fechas, habitación asignada y detalle de tu estadía.";
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSaldo.ForeColor = Color.FromArgb(22, 163, 74);
            lblSaldo.Location = new Point(22, 106);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(185, 20);
            lblSaldo.TabIndex = 3;
            lblSaldo.Text = "Saldo pendiente: ₡0.00";
            // 
            // pnlAcciones
            // 
            pnlAcciones.Controls.Add(btnReservar);
            pnlAcciones.Controls.Add(btnPedirRestaurante);
            pnlAcciones.Controls.Add(btnActualizar);
            pnlAcciones.Dock = DockStyle.Top;
            pnlAcciones.Location = new Point(0, 140);
            pnlAcciones.Name = "pnlAcciones";
            pnlAcciones.Padding = new Padding(0, 8, 0, 8);
            pnlAcciones.Size = new Size(940, 56);
            pnlAcciones.TabIndex = 1;
            // 
            // btnReservar
            // 
            btnReservar.BackColor = Color.FromArgb(37, 99, 235);
            btnReservar.Cursor = Cursors.Hand;
            btnReservar.FlatAppearance.BorderSize = 0;
            btnReservar.FlatStyle = FlatStyle.Flat;
            btnReservar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnReservar.ForeColor = Color.White;
            btnReservar.Location = new Point(3, 11);
            btnReservar.Name = "btnReservar";
            btnReservar.Size = new Size(185, 36);
            btnReservar.TabIndex = 0;
            btnReservar.Text = "+ Reservar Habitación";
            btnReservar.UseVisualStyleBackColor = false;
            btnReservar.Click += btnReservar_Click;
            // 
            // btnPedirRestaurante
            // 
            btnPedirRestaurante.BackColor = Color.FromArgb(22, 163, 74);
            btnPedirRestaurante.Cursor = Cursors.Hand;
            btnPedirRestaurante.FlatAppearance.BorderSize = 0;
            btnPedirRestaurante.FlatStyle = FlatStyle.Flat;
            btnPedirRestaurante.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnPedirRestaurante.ForeColor = Color.White;
            btnPedirRestaurante.Location = new Point(194, 11);
            btnPedirRestaurante.Name = "btnPedirRestaurante";
            btnPedirRestaurante.Size = new Size(195, 36);
            btnPedirRestaurante.TabIndex = 1;
            btnPedirRestaurante.Text = "♨ Pedir al Restaurante";
            btnPedirRestaurante.UseVisualStyleBackColor = false;
            btnPedirRestaurante.Click += btnPedirRestaurante_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.White;
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 9.5F);
            btnActualizar.Location = new Point(395, 11);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(125, 36);
            btnActualizar.TabIndex = 2;
            btnActualizar.Text = "↻ Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // pnlTablas
            // 
            pnlTablas.ColumnCount = 2;
            pnlTablas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            pnlTablas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            pnlTablas.Controls.Add(cardReservas, 0, 0);
            pnlTablas.Controls.Add(cardPedidos, 1, 0);
            pnlTablas.Dock = DockStyle.Fill;
            pnlTablas.Location = new Point(0, 196);
            pnlTablas.Name = "pnlTablas";
            pnlTablas.RowCount = 1;
            pnlTablas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlTablas.Size = new Size(940, 384);
            pnlTablas.TabIndex = 2;
            // 
            // cardReservas
            // 
            cardReservas.BackColor = Color.White;
            cardReservas.BorderStyle = BorderStyle.FixedSingle;
            cardReservas.Controls.Add(dgvMisReservas);
            cardReservas.Controls.Add(lblMisReservas);
            cardReservas.Dock = DockStyle.Fill;
            cardReservas.Location = new Point(0, 0);
            cardReservas.Margin = new Padding(0, 0, 8, 0);
            cardReservas.Name = "cardReservas";
            cardReservas.Padding = new Padding(12);
            cardReservas.Size = new Size(509, 384);
            cardReservas.TabIndex = 0;
            // 
            // lblMisReservas
            // 
            lblMisReservas.Dock = DockStyle.Top;
            lblMisReservas.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblMisReservas.Location = new Point(12, 12);
            lblMisReservas.Name = "lblMisReservas";
            lblMisReservas.Size = new Size(483, 28);
            lblMisReservas.TabIndex = 0;
            lblMisReservas.Text = "Mis Reservaciones";
            // 
            // dgvMisReservas
            // 
            dgvMisReservas.AllowUserToAddRows = false;
            dgvMisReservas.AllowUserToDeleteRows = false;
            dgvMisReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMisReservas.BackgroundColor = Color.White;
            dgvMisReservas.BorderStyle = BorderStyle.None;
            dgvMisReservas.Dock = DockStyle.Fill;
            dgvMisReservas.Location = new Point(12, 40);
            dgvMisReservas.Name = "dgvMisReservas";
            dgvMisReservas.ReadOnly = true;
            dgvMisReservas.RowHeadersVisible = false;
            dgvMisReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMisReservas.Size = new Size(483, 330);
            dgvMisReservas.TabIndex = 1;
            // 
            // cardPedidos
            // 
            cardPedidos.BackColor = Color.White;
            cardPedidos.BorderStyle = BorderStyle.FixedSingle;
            cardPedidos.Controls.Add(dgvMisPedidos);
            cardPedidos.Controls.Add(lblMisPedidos);
            cardPedidos.Dock = DockStyle.Fill;
            cardPedidos.Location = new Point(525, 0);
            cardPedidos.Margin = new Padding(8, 0, 0, 0);
            cardPedidos.Name = "cardPedidos";
            cardPedidos.Padding = new Padding(12);
            cardPedidos.Size = new Size(415, 384);
            cardPedidos.TabIndex = 1;
            // 
            // lblMisPedidos
            // 
            lblMisPedidos.Dock = DockStyle.Top;
            lblMisPedidos.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblMisPedidos.Location = new Point(12, 12);
            lblMisPedidos.Name = "lblMisPedidos";
            lblMisPedidos.Size = new Size(389, 28);
            lblMisPedidos.TabIndex = 0;
            lblMisPedidos.Text = "Mis Pedidos de Restaurante";
            // 
            // dgvMisPedidos
            // 
            dgvMisPedidos.AllowUserToAddRows = false;
            dgvMisPedidos.AllowUserToDeleteRows = false;
            dgvMisPedidos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMisPedidos.BackgroundColor = Color.White;
            dgvMisPedidos.BorderStyle = BorderStyle.None;
            dgvMisPedidos.Dock = DockStyle.Fill;
            dgvMisPedidos.Location = new Point(12, 40);
            dgvMisPedidos.Name = "dgvMisPedidos";
            dgvMisPedidos.ReadOnly = true;
            dgvMisPedidos.RowHeadersVisible = false;
            dgvMisPedidos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMisPedidos.Size = new Size(389, 330);
            dgvMisPedidos.TabIndex = 1;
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
            lblLoading.Text = "Cargando tu estadía...";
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
            // FrmMiEstadiaUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(940, 580);
            Controls.Add(pnlTablas);
            Controls.Add(pnlAcciones);
            Controls.Add(pnlHero);
            Controls.Add(pnlLoading);
            Name = "FrmMiEstadiaUsuario";
            Text = "Mi Estadía";
            Load += FrmMiEstadiaUsuario_Load;
            pnlHero.ResumeLayout(false);
            pnlHero.PerformLayout();
            pnlAcciones.ResumeLayout(false);
            pnlTablas.ResumeLayout(false);
            cardReservas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMisReservas).EndInit();
            cardPedidos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMisPedidos).EndInit();
            pnlLoading.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHero = null!;
        private Label lblSaludo = null!;
        private Label lblEstadoReserva = null!;
        private Label lblDetalleEstadia = null!;
        private Label lblSaldo = null!;
        private FlowLayoutPanel pnlAcciones = null!;
        private Button btnReservar = null!;
        private Button btnPedirRestaurante = null!;
        private Button btnActualizar = null!;
        private TableLayoutPanel pnlTablas = null!;
        private Panel cardReservas = null!;
        private Label lblMisReservas = null!;
        private DataGridView dgvMisReservas = null!;
        private Panel cardPedidos = null!;
        private Label lblMisPedidos = null!;
        private DataGridView dgvMisPedidos = null!;
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
    }
}
