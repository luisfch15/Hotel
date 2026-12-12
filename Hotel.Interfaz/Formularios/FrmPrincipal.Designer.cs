namespace Hotel.Interfaz.Formularios
{
    partial class FrmPrincipal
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
            pnlSidebar = new Panel();
            pnlNavBotones = new FlowLayoutPanel();
            btnNavDashboard = new Button();
            btnNavMiEstadia = new Button();
            btnNavHabitaciones = new Button();
            btnNavTipos = new Button();
            btnNavClientes = new Button();
            btnNavReservaciones = new Button();
            btnNavCheckInOut = new Button();
            btnNavRestauranteAdmin = new Button();
            btnNavRestauranteUsuario = new Button();
            btnNavReportes = new Button();
            btnNavPersonal = new Button();
            btnNavMiPerfil = new Button();
            pnlLogo = new Panel();
            lblMarca = new Label();
            btnToggleMenu = new Button();
            pnlFooterSidebar = new Panel();
            btnCerrarSesion = new Button();
            pnlMain = new Panel();
            pnlContenido = new Panel();
            pnlHeader = new Panel();
            lblUsuario = new Label();
            lblRolBadge = new Label();
            lblTituloSeccion = new Label();
            pnlLoading = new Panel();
            pbLoading = new ProgressBar();
            lblLoading = new Label();
            toolTipSidebar = new ToolTip(components);
            pnlSidebar.SuspendLayout();
            pnlNavBotones.SuspendLayout();
            pnlLogo.SuspendLayout();
            pnlFooterSidebar.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlLoading.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(15, 23, 42);
            pnlSidebar.Controls.Add(pnlNavBotones);
            pnlSidebar.Controls.Add(pnlLogo);
            pnlSidebar.Controls.Add(pnlFooterSidebar);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(236, 700);
            pnlSidebar.TabIndex = 0;
            // 
            // pnlLogo
            // 
            pnlLogo.BackColor = Color.FromArgb(15, 23, 42);
            pnlLogo.Controls.Add(lblMarca);
            pnlLogo.Controls.Add(btnToggleMenu);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(236, 64);
            pnlLogo.TabIndex = 0;
            // 
            // btnToggleMenu
            // 
            btnToggleMenu.BackColor = Color.FromArgb(15, 23, 42);
            btnToggleMenu.Cursor = Cursors.Hand;
            btnToggleMenu.FlatAppearance.BorderSize = 0;
            btnToggleMenu.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnToggleMenu.FlatStyle = FlatStyle.Flat;
            btnToggleMenu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnToggleMenu.ForeColor = Color.White;
            btnToggleMenu.Location = new Point(12, 13);
            btnToggleMenu.Name = "btnToggleMenu";
            btnToggleMenu.Size = new Size(38, 38);
            btnToggleMenu.TabIndex = 0;
            btnToggleMenu.Text = "☰";
            btnToggleMenu.UseVisualStyleBackColor = false;
            btnToggleMenu.Click += btnToggleMenu_Click;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMarca.ForeColor = Color.White;
            lblMarca.Location = new Point(58, 22);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(106, 20);
            lblMarca.TabIndex = 1;
            lblMarca.Text = "HOTEL SUITE";
            // 
            // pnlNavBotones
            // 
            pnlNavBotones.AutoScroll = true;
            pnlNavBotones.BackColor = Color.FromArgb(15, 23, 42);
            pnlNavBotones.Controls.Add(btnNavDashboard);
            pnlNavBotones.Controls.Add(btnNavMiEstadia);
            pnlNavBotones.Controls.Add(btnNavHabitaciones);
            pnlNavBotones.Controls.Add(btnNavTipos);
            pnlNavBotones.Controls.Add(btnNavClientes);
            pnlNavBotones.Controls.Add(btnNavReservaciones);
            pnlNavBotones.Controls.Add(btnNavCheckInOut);
            pnlNavBotones.Controls.Add(btnNavRestauranteAdmin);
            pnlNavBotones.Controls.Add(btnNavRestauranteUsuario);
            pnlNavBotones.Controls.Add(btnNavReportes);
            pnlNavBotones.Controls.Add(btnNavPersonal);
            pnlNavBotones.Controls.Add(btnNavMiPerfil);
            pnlNavBotones.Dock = DockStyle.Fill;
            pnlNavBotones.FlowDirection = FlowDirection.TopDown;
            pnlNavBotones.Location = new Point(0, 64);
            pnlNavBotones.Name = "pnlNavBotones";
            pnlNavBotones.Padding = new Padding(8, 10, 8, 10);
            pnlNavBotones.Size = new Size(236, 578);
            pnlNavBotones.TabIndex = 1;
            pnlNavBotones.WrapContents = false;
            // 
            // btnNavDashboard
            // 
            btnNavDashboard.BackColor = Color.FromArgb(37, 99, 235);
            btnNavDashboard.Cursor = Cursors.Hand;
            btnNavDashboard.FlatAppearance.BorderSize = 0;
            btnNavDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnNavDashboard.FlatStyle = FlatStyle.Flat;
            btnNavDashboard.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavDashboard.ForeColor = Color.White;
            btnNavDashboard.Location = new Point(8, 12);
            btnNavDashboard.Margin = new Padding(0, 2, 0, 2);
            btnNavDashboard.Name = "btnNavDashboard";
            btnNavDashboard.Size = new Size(220, 42);
            btnNavDashboard.TabIndex = 0;
            btnNavDashboard.Text = "  ⌂   Dashboard";
            btnNavDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnNavDashboard.UseVisualStyleBackColor = false;
            btnNavDashboard.Click += btnNavDashboard_Click;
            // 
            // btnNavMiEstadia
            // 
            btnNavMiEstadia.BackColor = Color.FromArgb(15, 23, 42);
            btnNavMiEstadia.Cursor = Cursors.Hand;
            btnNavMiEstadia.FlatAppearance.BorderSize = 0;
            btnNavMiEstadia.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnNavMiEstadia.FlatStyle = FlatStyle.Flat;
            btnNavMiEstadia.Font = new Font("Segoe UI", 9.5F);
            btnNavMiEstadia.ForeColor = Color.FromArgb(203, 213, 225);
            btnNavMiEstadia.Location = new Point(8, 58);
            btnNavMiEstadia.Margin = new Padding(0, 2, 0, 2);
            btnNavMiEstadia.Name = "btnNavMiEstadia";
            btnNavMiEstadia.Size = new Size(220, 42);
            btnNavMiEstadia.TabIndex = 1;
            btnNavMiEstadia.Text = "  ⌂   Mi Estadía";
            btnNavMiEstadia.TextAlign = ContentAlignment.MiddleLeft;
            btnNavMiEstadia.UseVisualStyleBackColor = false;
            btnNavMiEstadia.Click += btnNavMiEstadia_Click;
            // 
            // btnNavHabitaciones
            // 
            btnNavHabitaciones.BackColor = Color.FromArgb(15, 23, 42);
            btnNavHabitaciones.Cursor = Cursors.Hand;
            btnNavHabitaciones.FlatAppearance.BorderSize = 0;
            btnNavHabitaciones.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnNavHabitaciones.FlatStyle = FlatStyle.Flat;
            btnNavHabitaciones.Font = new Font("Segoe UI", 9.5F);
            btnNavHabitaciones.ForeColor = Color.FromArgb(203, 213, 225);
            btnNavHabitaciones.Location = new Point(8, 104);
            btnNavHabitaciones.Margin = new Padding(0, 2, 0, 2);
            btnNavHabitaciones.Name = "btnNavHabitaciones";
            btnNavHabitaciones.Size = new Size(220, 42);
            btnNavHabitaciones.TabIndex = 2;
            btnNavHabitaciones.Text = "  ⊞   Habitaciones";
            btnNavHabitaciones.TextAlign = ContentAlignment.MiddleLeft;
            btnNavHabitaciones.UseVisualStyleBackColor = false;
            btnNavHabitaciones.Click += btnNavHabitaciones_Click;
            // 
            // btnNavTipos
            // 
            btnNavTipos.BackColor = Color.FromArgb(15, 23, 42);
            btnNavTipos.Cursor = Cursors.Hand;
            btnNavTipos.FlatAppearance.BorderSize = 0;
            btnNavTipos.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnNavTipos.FlatStyle = FlatStyle.Flat;
            btnNavTipos.Font = new Font("Segoe UI", 9.5F);
            btnNavTipos.ForeColor = Color.FromArgb(203, 213, 225);
            btnNavTipos.Location = new Point(8, 150);
            btnNavTipos.Margin = new Padding(0, 2, 0, 2);
            btnNavTipos.Name = "btnNavTipos";
            btnNavTipos.Size = new Size(220, 42);
            btnNavTipos.TabIndex = 3;
            btnNavTipos.Text = "  ≡   Tipos y Tarifas";
            btnNavTipos.TextAlign = ContentAlignment.MiddleLeft;
            btnNavTipos.UseVisualStyleBackColor = false;
            btnNavTipos.Click += btnNavTipos_Click;
            // 
            // btnNavClientes
            // 
            btnNavClientes.BackColor = Color.FromArgb(15, 23, 42);
            btnNavClientes.Cursor = Cursors.Hand;
            btnNavClientes.FlatAppearance.BorderSize = 0;
            btnNavClientes.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnNavClientes.FlatStyle = FlatStyle.Flat;
            btnNavClientes.Font = new Font("Segoe UI", 9.5F);
            btnNavClientes.ForeColor = Color.FromArgb(203, 213, 225);
            btnNavClientes.Location = new Point(8, 196);
            btnNavClientes.Margin = new Padding(0, 2, 0, 2);
            btnNavClientes.Name = "btnNavClientes";
            btnNavClientes.Size = new Size(220, 42);
            btnNavClientes.TabIndex = 4;
            btnNavClientes.Text = "  ☺   Clientes";
            btnNavClientes.TextAlign = ContentAlignment.MiddleLeft;
            btnNavClientes.UseVisualStyleBackColor = false;
            btnNavClientes.Click += btnNavClientes_Click;
            // 
            // btnNavReservaciones
            // 
            btnNavReservaciones.BackColor = Color.FromArgb(15, 23, 42);
            btnNavReservaciones.Cursor = Cursors.Hand;
            btnNavReservaciones.FlatAppearance.BorderSize = 0;
            btnNavReservaciones.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnNavReservaciones.FlatStyle = FlatStyle.Flat;
            btnNavReservaciones.Font = new Font("Segoe UI", 9.5F);
            btnNavReservaciones.ForeColor = Color.FromArgb(203, 213, 225);
            btnNavReservaciones.Location = new Point(8, 242);
            btnNavReservaciones.Margin = new Padding(0, 2, 0, 2);
            btnNavReservaciones.Name = "btnNavReservaciones";
            btnNavReservaciones.Size = new Size(220, 42);
            btnNavReservaciones.TabIndex = 5;
            btnNavReservaciones.Text = "  ◷   Reservaciones";
            btnNavReservaciones.TextAlign = ContentAlignment.MiddleLeft;
            btnNavReservaciones.UseVisualStyleBackColor = false;
            btnNavReservaciones.Click += btnNavReservaciones_Click;
            // 
            // btnNavCheckInOut
            // 
            btnNavCheckInOut.BackColor = Color.FromArgb(15, 23, 42);
            btnNavCheckInOut.Cursor = Cursors.Hand;
            btnNavCheckInOut.FlatAppearance.BorderSize = 0;
            btnNavCheckInOut.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnNavCheckInOut.FlatStyle = FlatStyle.Flat;
            btnNavCheckInOut.Font = new Font("Segoe UI", 9.5F);
            btnNavCheckInOut.ForeColor = Color.FromArgb(203, 213, 225);
            btnNavCheckInOut.Location = new Point(8, 288);
            btnNavCheckInOut.Margin = new Padding(0, 2, 0, 2);
            btnNavCheckInOut.Name = "btnNavCheckInOut";
            btnNavCheckInOut.Size = new Size(220, 42);
            btnNavCheckInOut.TabIndex = 6;
            btnNavCheckInOut.Text = "  ✓   Check-In / Out";
            btnNavCheckInOut.TextAlign = ContentAlignment.MiddleLeft;
            btnNavCheckInOut.UseVisualStyleBackColor = false;
            btnNavCheckInOut.Click += btnNavCheckInOut_Click;
            // 
            // btnNavRestauranteAdmin
            // 
            btnNavRestauranteAdmin.BackColor = Color.FromArgb(15, 23, 42);
            btnNavRestauranteAdmin.Cursor = Cursors.Hand;
            btnNavRestauranteAdmin.FlatAppearance.BorderSize = 0;
            btnNavRestauranteAdmin.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnNavRestauranteAdmin.FlatStyle = FlatStyle.Flat;
            btnNavRestauranteAdmin.Font = new Font("Segoe UI", 9.5F);
            btnNavRestauranteAdmin.ForeColor = Color.FromArgb(203, 213, 225);
            btnNavRestauranteAdmin.Location = new Point(8, 334);
            btnNavRestauranteAdmin.Margin = new Padding(0, 2, 0, 2);
            btnNavRestauranteAdmin.Name = "btnNavRestauranteAdmin";
            btnNavRestauranteAdmin.Size = new Size(220, 42);
            btnNavRestauranteAdmin.TabIndex = 7;
            btnNavRestauranteAdmin.Text = "  ♨   Restaurante y Comandas";
            btnNavRestauranteAdmin.TextAlign = ContentAlignment.MiddleLeft;
            btnNavRestauranteAdmin.UseVisualStyleBackColor = false;
            btnNavRestauranteAdmin.Click += btnNavRestauranteAdmin_Click;
            // 
            // btnNavRestauranteUsuario
            // 
            btnNavRestauranteUsuario.BackColor = Color.FromArgb(15, 23, 42);
            btnNavRestauranteUsuario.Cursor = Cursors.Hand;
            btnNavRestauranteUsuario.FlatAppearance.BorderSize = 0;
            btnNavRestauranteUsuario.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnNavRestauranteUsuario.FlatStyle = FlatStyle.Flat;
            btnNavRestauranteUsuario.Font = new Font("Segoe UI", 9.5F);
            btnNavRestauranteUsuario.ForeColor = Color.FromArgb(203, 213, 225);
            btnNavRestauranteUsuario.Location = new Point(8, 380);
            btnNavRestauranteUsuario.Margin = new Padding(0, 2, 0, 2);
            btnNavRestauranteUsuario.Name = "btnNavRestauranteUsuario";
            btnNavRestauranteUsuario.Size = new Size(220, 42);
            btnNavRestauranteUsuario.TabIndex = 8;
            btnNavRestauranteUsuario.Text = "  ♨   Pedir Restaurante";
            btnNavRestauranteUsuario.TextAlign = ContentAlignment.MiddleLeft;
            btnNavRestauranteUsuario.UseVisualStyleBackColor = false;
            btnNavRestauranteUsuario.Click += btnNavRestauranteUsuario_Click;
            // 
            // btnNavReportes
            // 
            btnNavReportes.BackColor = Color.FromArgb(15, 23, 42);
            btnNavReportes.Cursor = Cursors.Hand;
            btnNavReportes.FlatAppearance.BorderSize = 0;
            btnNavReportes.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnNavReportes.FlatStyle = FlatStyle.Flat;
            btnNavReportes.Font = new Font("Segoe UI", 9.5F);
            btnNavReportes.ForeColor = Color.FromArgb(203, 213, 225);
            btnNavReportes.Location = new Point(8, 426);
            btnNavReportes.Margin = new Padding(0, 2, 0, 2);
            btnNavReportes.Name = "btnNavReportes";
            btnNavReportes.Size = new Size(220, 42);
            btnNavReportes.TabIndex = 9;
            btnNavReportes.Text = "  ◔   Reportes";
            btnNavReportes.TextAlign = ContentAlignment.MiddleLeft;
            btnNavReportes.UseVisualStyleBackColor = false;
            btnNavReportes.Click += btnNavReportes_Click;
            // 
            // btnNavPersonal
            // 
            btnNavPersonal.BackColor = Color.FromArgb(15, 23, 42);
            btnNavPersonal.Cursor = Cursors.Hand;
            btnNavPersonal.FlatAppearance.BorderSize = 0;
            btnNavPersonal.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnNavPersonal.FlatStyle = FlatStyle.Flat;
            btnNavPersonal.Font = new Font("Segoe UI", 9.5F);
            btnNavPersonal.ForeColor = Color.FromArgb(203, 213, 225);
            btnNavPersonal.Location = new Point(8, 472);
            btnNavPersonal.Margin = new Padding(0, 2, 0, 2);
            btnNavPersonal.Name = "btnNavPersonal";
            btnNavPersonal.Size = new Size(220, 42);
            btnNavPersonal.TabIndex = 10;
            btnNavPersonal.Text = "  ★   Personal y Roles";
            btnNavPersonal.TextAlign = ContentAlignment.MiddleLeft;
            btnNavPersonal.UseVisualStyleBackColor = false;
            btnNavPersonal.Click += btnNavPersonal_Click;
            // 
            // btnNavMiPerfil
            // 
            btnNavMiPerfil.BackColor = Color.FromArgb(15, 23, 42);
            btnNavMiPerfil.Cursor = Cursors.Hand;
            btnNavMiPerfil.FlatAppearance.BorderSize = 0;
            btnNavMiPerfil.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnNavMiPerfil.FlatStyle = FlatStyle.Flat;
            btnNavMiPerfil.Font = new Font("Segoe UI", 9.5F);
            btnNavMiPerfil.ForeColor = Color.FromArgb(203, 213, 225);
            btnNavMiPerfil.Location = new Point(8, 472);
            btnNavMiPerfil.Margin = new Padding(0, 2, 0, 2);
            btnNavMiPerfil.Name = "btnNavMiPerfil";
            btnNavMiPerfil.Size = new Size(220, 42);
            btnNavMiPerfil.TabIndex = 10;
            btnNavMiPerfil.Text = "  ⚙   Mi Perfil";
            btnNavMiPerfil.TextAlign = ContentAlignment.MiddleLeft;
            btnNavMiPerfil.UseVisualStyleBackColor = false;
            btnNavMiPerfil.Click += btnNavMiPerfil_Click;
            // 
            // pnlFooterSidebar
            // 
            pnlFooterSidebar.BackColor = Color.FromArgb(10, 16, 30);
            pnlFooterSidebar.Controls.Add(btnCerrarSesion);
            pnlFooterSidebar.Dock = DockStyle.Bottom;
            pnlFooterSidebar.Location = new Point(0, 642);
            pnlFooterSidebar.Name = "pnlFooterSidebar";
            pnlFooterSidebar.Padding = new Padding(10);
            pnlFooterSidebar.Size = new Size(236, 58);
            pnlFooterSidebar.TabIndex = 2;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.BackColor = Color.FromArgb(10, 16, 30);
            btnCerrarSesion.Cursor = Cursors.Hand;
            btnCerrarSesion.Dock = DockStyle.Fill;
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.FlatAppearance.MouseOverBackColor = Color.FromArgb(127, 29, 29);
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.Font = new Font("Segoe UI", 9.5F);
            btnCerrarSesion.ForeColor = Color.FromArgb(203, 213, 225);
            btnCerrarSesion.Location = new Point(10, 10);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Padding = new Padding(10, 0, 0, 0);
            btnCerrarSesion.Size = new Size(216, 38);
            btnCerrarSesion.TabIndex = 0;
            btnCerrarSesion.Text = "⎋  Cerrar sesión";
            btnCerrarSesion.TextAlign = ContentAlignment.MiddleLeft;
            btnCerrarSesion.UseVisualStyleBackColor = false;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(pnlContenido);
            pnlMain.Controls.Add(pnlHeader);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(236, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(964, 700);
            pnlMain.TabIndex = 1;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(lblUsuario);
            pnlHeader.Controls.Add(lblRolBadge);
            pnlHeader.Controls.Add(lblTituloSeccion);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(964, 64);
            pnlHeader.TabIndex = 0;
            // 
            // lblTituloSeccion
            // 
            lblTituloSeccion.AutoSize = true;
            lblTituloSeccion.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTituloSeccion.ForeColor = Color.FromArgb(15, 23, 42);
            lblTituloSeccion.Location = new Point(20, 17);
            lblTituloSeccion.Name = "lblTituloSeccion";
            lblTituloSeccion.Size = new Size(150, 28);
            lblTituloSeccion.TabIndex = 0;
            lblTituloSeccion.Text = "Panel Principal";
            // 
            // lblRolBadge
            // 
            lblRolBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRolBadge.AutoSize = true;
            lblRolBadge.BackColor = Color.FromArgb(239, 246, 255);
            lblRolBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblRolBadge.ForeColor = Color.FromArgb(37, 99, 235);
            lblRolBadge.Location = new Point(660, 20);
            lblRolBadge.Name = "lblRolBadge";
            lblRolBadge.Padding = new Padding(8, 4, 8, 4);
            lblRolBadge.Size = new Size(105, 23);
            lblRolBadge.TabIndex = 1;
            lblRolBadge.Text = "Administrador";
            // 
            // lblUsuario
            // 
            lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUsuario.ForeColor = Color.FromArgb(15, 23, 42);
            lblUsuario.Location = new Point(780, 22);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(140, 17);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Usuario Conectado";
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.FromArgb(248, 250, 252);
            pnlContenido.Controls.Add(pnlLoading);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 64);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(16);
            pnlContenido.Size = new Size(964, 636);
            pnlContenido.TabIndex = 1;
            // 
            // pnlLoading
            // 
            pnlLoading.BackColor = Color.FromArgb(241, 245, 249);
            pnlLoading.Controls.Add(pbLoading);
            pnlLoading.Controls.Add(lblLoading);
            pnlLoading.Dock = DockStyle.Fill;
            pnlLoading.Location = new Point(16, 16);
            pnlLoading.Name = "pnlLoading";
            pnlLoading.Size = new Size(932, 604);
            pnlLoading.TabIndex = 0;
            pnlLoading.Visible = false;
            // 
            // lblLoading
            // 
            lblLoading.Anchor = AnchorStyles.None;
            lblLoading.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLoading.ForeColor = Color.FromArgb(15, 23, 42);
            lblLoading.Location = new Point(266, 250);
            lblLoading.Name = "lblLoading";
            lblLoading.Size = new Size(400, 26);
            lblLoading.TabIndex = 0;
            lblLoading.Text = "Cargando módulo...";
            lblLoading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pbLoading
            // 
            pbLoading.Anchor = AnchorStyles.None;
            pbLoading.Location = new Point(266, 286);
            pbLoading.MarqueeAnimationSpeed = 30;
            pbLoading.Name = "pbLoading";
            pbLoading.Size = new Size(400, 24);
            pbLoading.Style = ProgressBarStyle.Marquee;
            pbLoading.TabIndex = 1;
            // 
            // toolTipSidebar
            // 
            toolTipSidebar.AutoPopDelay = 4000;
            toolTipSidebar.BackColor = Color.FromArgb(15, 23, 42);
            toolTipSidebar.ForeColor = Color.White;
            toolTipSidebar.InitialDelay = 300;
            toolTipSidebar.OwnerDraw = true;
            toolTipSidebar.ReshowDelay = 100;
            toolTipSidebar.ShowAlways = true;
            toolTipSidebar.Draw += toolTipSidebar_Draw;
            toolTipSidebar.Popup += toolTipSidebar_Popup;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1200, 700);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1100, 660);
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hotel Suite — Sistema de Gestión Hotelera";
            WindowState = FormWindowState.Maximized;
            pnlSidebar.ResumeLayout(false);
            pnlNavBotones.ResumeLayout(false);
            pnlLogo.ResumeLayout(false);
            pnlLogo.PerformLayout();
            pnlFooterSidebar.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlLoading.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar = null!;
        private Panel pnlLogo = null!;
        private Button btnToggleMenu = null!;
        private Label lblMarca = null!;
        private FlowLayoutPanel pnlNavBotones = null!;
        private Button btnNavDashboard = null!;
        private Button btnNavMiEstadia = null!;
        private Button btnNavHabitaciones = null!;
        private Button btnNavTipos = null!;
        private Button btnNavClientes = null!;
        private Button btnNavReservaciones = null!;
        private Button btnNavCheckInOut = null!;
        private Button btnNavRestauranteAdmin = null!;
        private Button btnNavRestauranteUsuario = null!;
        private Button btnNavReportes = null!;
        private Button btnNavPersonal = null!;
        private Button btnNavMiPerfil = null!;
        private Panel pnlFooterSidebar = null!;
        private Button btnCerrarSesion = null!;
        private Panel pnlMain = null!;
        private Panel pnlHeader = null!;
        private Label lblTituloSeccion = null!;
        private Label lblRolBadge = null!;
        private Label lblUsuario = null!;
        private Panel pnlContenido = null!;
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
        private ToolTip toolTipSidebar = null!;
    }
}
