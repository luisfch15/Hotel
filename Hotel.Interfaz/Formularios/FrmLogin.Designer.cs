namespace Hotel.Interfaz.Formularios
{
    partial class FrmLogin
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
            pnlCard = new Panel();
            btnDemoUsuario = new Button();
            btnDemoAdmin = new Button();
            lblDemo = new Label();
            pnlSeparador = new Panel();
            btnIngresar = new Button();
            lblError = new Label();
            chkMostrar = new CheckBox();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsuario = new TextBox();
            lblUsuario = new Label();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            lblMarca = new Label();
            pnlLoading = new Panel();
            pbLoading = new ProgressBar();
            lblLoading = new Label();
            pnlCard.SuspendLayout();
            pnlLoading.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(btnDemoUsuario);
            pnlCard.Controls.Add(btnDemoAdmin);
            pnlCard.Controls.Add(lblDemo);
            pnlCard.Controls.Add(pnlSeparador);
            pnlCard.Controls.Add(btnIngresar);
            pnlCard.Controls.Add(lblError);
            pnlCard.Controls.Add(chkMostrar);
            pnlCard.Controls.Add(txtPassword);
            pnlCard.Controls.Add(lblPassword);
            pnlCard.Controls.Add(txtUsuario);
            pnlCard.Controls.Add(lblUsuario);
            pnlCard.Controls.Add(lblSubtitulo);
            pnlCard.Controls.Add(lblTitulo);
            pnlCard.Controls.Add(lblMarca);
            pnlCard.Location = new Point(32, 24);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(384, 470);
            pnlCard.TabIndex = 0;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMarca.ForeColor = Color.FromArgb(37, 99, 235);
            lblMarca.Location = new Point(32, 24);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(88, 15);
            lblMarca.TabIndex = 0;
            lblMarca.Text = "HOTEL SUITE";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitulo.Location = new Point(29, 44);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(155, 36);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Bienvenido";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9.5F);
            lblSubtitulo.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitulo.Location = new Point(32, 86);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(240, 17);
            lblSubtitulo.TabIndex = 2;
            lblSubtitulo.Text = "Ingresa tus credenciales para continuar";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUsuario.ForeColor = Color.FromArgb(15, 23, 42);
            lblUsuario.Location = new Point(32, 124);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(115, 17);
            lblUsuario.TabIndex = 3;
            lblUsuario.Text = "Usuario o correo";
            // 
            // txtUsuario
            // 
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.Font = new Font("Segoe UI", 10.5F);
            txtUsuario.Location = new Point(32, 146);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "Ej. admin o correo@hotel.com";
            txtUsuario.Size = new Size(318, 26);
            txtUsuario.TabIndex = 4;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(15, 23, 42);
            lblPassword.Location = new Point(32, 190);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(80, 17);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Contraseña";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10.5F);
            txtPassword.Location = new Point(32, 212);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "••••••••";
            txtPassword.Size = new Size(318, 26);
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkMostrar
            // 
            chkMostrar.AutoSize = true;
            chkMostrar.Font = new Font("Segoe UI", 8.5F);
            chkMostrar.ForeColor = Color.FromArgb(100, 116, 139);
            chkMostrar.Location = new Point(32, 248);
            chkMostrar.Name = "chkMostrar";
            chkMostrar.Size = new Size(128, 19);
            chkMostrar.TabIndex = 7;
            chkMostrar.Text = "Mostrar contraseña";
            chkMostrar.CheckedChanged += chkMostrar_CheckedChanged;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 8.5F);
            lblError.ForeColor = Color.FromArgb(220, 38, 38);
            lblError.Location = new Point(32, 274);
            lblError.Name = "lblError";
            lblError.Size = new Size(318, 34);
            lblError.TabIndex = 8;
            // 
            // btnIngresar
            // 
            btnIngresar.BackColor = Color.FromArgb(37, 99, 235);
            btnIngresar.Cursor = Cursors.Hand;
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.Location = new Point(32, 314);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(318, 42);
            btnIngresar.TabIndex = 9;
            btnIngresar.Text = "Iniciar Sesión";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // pnlSeparador
            // 
            pnlSeparador.BackColor = Color.FromArgb(226, 232, 240);
            pnlSeparador.Location = new Point(32, 374);
            pnlSeparador.Name = "pnlSeparador";
            pnlSeparador.Size = new Size(318, 1);
            pnlSeparador.TabIndex = 10;
            // 
            // lblDemo
            // 
            lblDemo.AutoSize = true;
            lblDemo.Font = new Font("Segoe UI", 8.5F);
            lblDemo.ForeColor = Color.FromArgb(100, 116, 139);
            lblDemo.Location = new Point(32, 386);
            lblDemo.Name = "lblDemo";
            lblDemo.Size = new Size(245, 15);
            lblDemo.TabIndex = 11;
            lblDemo.Text = "Acceso rápido por perfil (conectado a API)";
            // 
            // btnDemoAdmin
            // 
            btnDemoAdmin.BackColor = Color.White;
            btnDemoAdmin.Cursor = Cursors.Hand;
            btnDemoAdmin.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnDemoAdmin.FlatStyle = FlatStyle.Flat;
            btnDemoAdmin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDemoAdmin.ForeColor = Color.FromArgb(15, 23, 42);
            btnDemoAdmin.Location = new Point(32, 412);
            btnDemoAdmin.Name = "btnDemoAdmin";
            btnDemoAdmin.Size = new Size(154, 36);
            btnDemoAdmin.TabIndex = 12;
            btnDemoAdmin.Text = "Administrador";
            btnDemoAdmin.UseVisualStyleBackColor = false;
            btnDemoAdmin.Click += btnDemoAdmin_Click;
            // 
            // btnDemoUsuario
            // 
            btnDemoUsuario.BackColor = Color.White;
            btnDemoUsuario.Cursor = Cursors.Hand;
            btnDemoUsuario.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnDemoUsuario.FlatStyle = FlatStyle.Flat;
            btnDemoUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDemoUsuario.ForeColor = Color.FromArgb(15, 23, 42);
            btnDemoUsuario.Location = new Point(196, 412);
            btnDemoUsuario.Name = "btnDemoUsuario";
            btnDemoUsuario.Size = new Size(154, 36);
            btnDemoUsuario.TabIndex = 13;
            btnDemoUsuario.Text = "Usuario / Huésped";
            btnDemoUsuario.UseVisualStyleBackColor = false;
            btnDemoUsuario.Click += btnDemoUsuario_Click;
            // 
            // pnlLoading
            // 
            pnlLoading.BackColor = Color.FromArgb(241, 245, 249);
            pnlLoading.Controls.Add(pbLoading);
            pnlLoading.Controls.Add(lblLoading);
            pnlLoading.Dock = DockStyle.Fill;
            pnlLoading.Location = new Point(0, 0);
            pnlLoading.Name = "pnlLoading";
            pnlLoading.Size = new Size(448, 520);
            pnlLoading.TabIndex = 1;
            pnlLoading.Visible = false;
            // 
            // lblLoading
            // 
            lblLoading.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblLoading.ForeColor = Color.FromArgb(15, 23, 42);
            lblLoading.Location = new Point(44, 214);
            lblLoading.Name = "lblLoading";
            lblLoading.Size = new Size(360, 26);
            lblLoading.TabIndex = 0;
            lblLoading.Text = "Procesando...";
            lblLoading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pbLoading
            // 
            pbLoading.Location = new Point(54, 250);
            pbLoading.MarqueeAnimationSpeed = 30;
            pbLoading.Name = "pbLoading";
            pbLoading.Size = new Size(340, 22);
            pbLoading.Style = ProgressBarStyle.Marquee;
            pbLoading.TabIndex = 1;
            // 
            // FrmLogin
            // 
            AcceptButton = btnIngresar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(448, 520);
            Controls.Add(pnlCard);
            Controls.Add(pnlLoading);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema Hotelero — Iniciar Sesión";
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            pnlLoading.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCard = null!;
        private Label lblMarca = null!;
        private Label lblTitulo = null!;
        private Label lblSubtitulo = null!;
        private Label lblUsuario = null!;
        private TextBox txtUsuario = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkMostrar = null!;
        private Label lblError = null!;
        private Button btnIngresar = null!;
        private Panel pnlSeparador = null!;
        private Label lblDemo = null!;
        private Button btnDemoAdmin = null!;
        private Button btnDemoUsuario = null!;
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
    }
}
