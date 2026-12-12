namespace Hotel.Interfaz.Formularios
{
    partial class FrmRegistroCliente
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
            lblMarca = new Label();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblTipoDoc = new Label();
            cboTipoDoc = new ComboBox();
            lblNumDoc = new Label();
            txtNumDoc = new TextBox();
            lblNombres = new Label();
            txtNombres = new TextBox();
            lblApellidos = new Label();
            txtApellidos = new TextBox();
            lblNacionalidad = new Label();
            txtNacionalidad = new TextBox();
            lblNacimiento = new Label();
            dtpNacimiento = new DateTimePicker();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            pnlSeparador = new Panel();
            lblCuenta = new Label();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirmar = new Label();
            txtConfirmar = new TextBox();
            chkMostrar = new CheckBox();
            lblError = new Label();
            btnRegistrar = new Button();
            btnCancelar = new Button();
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
            pnlCard.Controls.Add(btnCancelar);
            pnlCard.Controls.Add(btnRegistrar);
            pnlCard.Controls.Add(lblError);
            pnlCard.Controls.Add(chkMostrar);
            pnlCard.Controls.Add(txtConfirmar);
            pnlCard.Controls.Add(lblConfirmar);
            pnlCard.Controls.Add(txtPassword);
            pnlCard.Controls.Add(lblPassword);
            pnlCard.Controls.Add(txtUsuario);
            pnlCard.Controls.Add(lblUsuario);
            pnlCard.Controls.Add(lblCuenta);
            pnlCard.Controls.Add(pnlSeparador);
            pnlCard.Controls.Add(txtDireccion);
            pnlCard.Controls.Add(lblDireccion);
            pnlCard.Controls.Add(txtTelefono);
            pnlCard.Controls.Add(lblTelefono);
            pnlCard.Controls.Add(txtEmail);
            pnlCard.Controls.Add(lblEmail);
            pnlCard.Controls.Add(dtpNacimiento);
            pnlCard.Controls.Add(lblNacimiento);
            pnlCard.Controls.Add(txtNacionalidad);
            pnlCard.Controls.Add(lblNacionalidad);
            pnlCard.Controls.Add(txtApellidos);
            pnlCard.Controls.Add(lblApellidos);
            pnlCard.Controls.Add(txtNombres);
            pnlCard.Controls.Add(lblNombres);
            pnlCard.Controls.Add(txtNumDoc);
            pnlCard.Controls.Add(lblNumDoc);
            pnlCard.Controls.Add(cboTipoDoc);
            pnlCard.Controls.Add(lblTipoDoc);
            pnlCard.Controls.Add(lblSubtitulo);
            pnlCard.Controls.Add(lblTitulo);
            pnlCard.Controls.Add(lblMarca);
            pnlCard.Location = new Point(24, 20);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(492, 570);
            pnlCard.TabIndex = 0;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMarca.ForeColor = Color.FromArgb(37, 99, 235);
            lblMarca.Location = new Point(24, 18);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(88, 15);
            lblMarca.TabIndex = 0;
            lblMarca.Text = "HOTEL SUITE";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitulo.Location = new Point(22, 36);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(210, 30);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Registro de Cliente";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9F);
            lblSubtitulo.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitulo.Location = new Point(24, 68);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(320, 15);
            lblSubtitulo.TabIndex = 2;
            lblSubtitulo.Text = "Completa tus datos para crear una cuenta de huésped";
            // 
            // Fila 1: Tipo Doc y Num Doc
            // 
            lblTipoDoc.AutoSize = true;
            lblTipoDoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTipoDoc.ForeColor = Color.FromArgb(15, 23, 42);
            lblTipoDoc.Location = new Point(24, 96);
            lblTipoDoc.Name = "lblTipoDoc";
            lblTipoDoc.Text = "Tipo Documento *";

            cboTipoDoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoDoc.Font = new Font("Segoe UI", 9.5F);
            cboTipoDoc.Items.AddRange(new object[] { "Cédula", "Pasaporte", "DNI", "DIMEX" });
            cboTipoDoc.Location = new Point(24, 116);
            cboTipoDoc.Name = "cboTipoDoc";
            cboTipoDoc.Size = new Size(210, 24);
            cboTipoDoc.TabIndex = 3;

            lblNumDoc.AutoSize = true;
            lblNumDoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNumDoc.ForeColor = Color.FromArgb(15, 23, 42);
            lblNumDoc.Location = new Point(254, 96);
            lblNumDoc.Name = "lblNumDoc";
            lblNumDoc.Text = "N° Documento *";

            txtNumDoc.BorderStyle = BorderStyle.FixedSingle;
            txtNumDoc.Font = new Font("Segoe UI", 9.5F);
            txtNumDoc.Location = new Point(254, 116);
            txtNumDoc.MaxLength = 30;
            txtNumDoc.Name = "txtNumDoc";
            txtNumDoc.Size = new Size(212, 24);
            txtNumDoc.TabIndex = 4;
            // 
            // Fila 2: Nombres y Apellidos
            // 
            lblNombres.AutoSize = true;
            lblNombres.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombres.ForeColor = Color.FromArgb(15, 23, 42);
            lblNombres.Location = new Point(24, 148);
            lblNombres.Name = "lblNombres";
            lblNombres.Text = "Nombres *";

            txtNombres.BorderStyle = BorderStyle.FixedSingle;
            txtNombres.Font = new Font("Segoe UI", 9.5F);
            txtNombres.Location = new Point(24, 168);
            txtNombres.MaxLength = 100;
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(210, 24);
            txtNombres.TabIndex = 5;

            lblApellidos.AutoSize = true;
            lblApellidos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblApellidos.ForeColor = Color.FromArgb(15, 23, 42);
            lblApellidos.Location = new Point(254, 148);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Text = "Apellidos *";

            txtApellidos.BorderStyle = BorderStyle.FixedSingle;
            txtApellidos.Font = new Font("Segoe UI", 9.5F);
            txtApellidos.Location = new Point(254, 168);
            txtApellidos.MaxLength = 100;
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(212, 24);
            txtApellidos.TabIndex = 6;
            // 
            // Fila 3: Nacionalidad y Fecha Nacimiento
            // 
            lblNacionalidad.AutoSize = true;
            lblNacionalidad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNacionalidad.ForeColor = Color.FromArgb(15, 23, 42);
            lblNacionalidad.Location = new Point(24, 200);
            lblNacionalidad.Name = "lblNacionalidad";
            lblNacionalidad.Text = "Nacionalidad";

            txtNacionalidad.BorderStyle = BorderStyle.FixedSingle;
            txtNacionalidad.Font = new Font("Segoe UI", 9.5F);
            txtNacionalidad.Location = new Point(24, 220);
            txtNacionalidad.MaxLength = 60;
            txtNacionalidad.Name = "txtNacionalidad";
            txtNacionalidad.PlaceholderText = "Ej. Costarricense";
            txtNacionalidad.Size = new Size(210, 24);
            txtNacionalidad.TabIndex = 7;

            lblNacimiento.AutoSize = true;
            lblNacimiento.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNacimiento.ForeColor = Color.FromArgb(15, 23, 42);
            lblNacimiento.Location = new Point(254, 200);
            lblNacimiento.Name = "lblNacimiento";
            lblNacimiento.Text = "Fecha de Nacimiento *";

            dtpNacimiento.Font = new Font("Segoe UI", 9.5F);
            dtpNacimiento.Format = DateTimePickerFormat.Short;
            dtpNacimiento.Location = new Point(254, 220);
            dtpNacimiento.Name = "dtpNacimiento";
            dtpNacimiento.Size = new Size(212, 24);
            dtpNacimiento.TabIndex = 8;
            // 
            // Fila 4: Email y Teléfono
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(15, 23, 42);
            lblEmail.Location = new Point(24, 252);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Correo electrónico *";

            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 9.5F);
            txtEmail.Location = new Point(24, 272);
            txtEmail.MaxLength = 150;
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "correo@ejemplo.com";
            txtEmail.Size = new Size(210, 24);
            txtEmail.TabIndex = 9;

            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTelefono.ForeColor = Color.FromArgb(15, 23, 42);
            lblTelefono.Location = new Point(254, 252);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Text = "Teléfono *";

            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.Font = new Font("Segoe UI", 9.5F);
            txtTelefono.Location = new Point(254, 272);
            txtTelefono.MaxLength = 30;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(212, 24);
            txtTelefono.TabIndex = 10;
            // 
            // Fila 5: Dirección (opcional)
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDireccion.ForeColor = Color.FromArgb(15, 23, 42);
            lblDireccion.Location = new Point(24, 304);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Text = "Dirección (opcional)";

            txtDireccion.BorderStyle = BorderStyle.FixedSingle;
            txtDireccion.Font = new Font("Segoe UI", 9.5F);
            txtDireccion.Location = new Point(24, 324);
            txtDireccion.MaxLength = 250;
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(442, 24);
            txtDireccion.TabIndex = 11;
            // 
            // Separador y Datos de Cuenta
            // 
            pnlSeparador.BackColor = Color.FromArgb(226, 232, 240);
            pnlSeparador.Location = new Point(24, 360);
            pnlSeparador.Name = "pnlSeparador";
            pnlSeparador.Size = new Size(442, 1);

            lblCuenta.AutoSize = true;
            lblCuenta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCuenta.ForeColor = Color.FromArgb(37, 99, 235);
            lblCuenta.Location = new Point(24, 368);
            lblCuenta.Name = "lblCuenta";
            lblCuenta.Text = "DATOS DE ACCESO";

            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsuario.ForeColor = Color.FromArgb(15, 23, 42);
            lblUsuario.Location = new Point(24, 390);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Text = "Nombre de usuario *";

            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.Font = new Font("Segoe UI", 9.5F);
            txtUsuario.Location = new Point(24, 410);
            txtUsuario.MaxLength = 50;
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(140, 24);
            txtUsuario.TabIndex = 12;

            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(15, 23, 42);
            lblPassword.Location = new Point(176, 390);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Contraseña *";

            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 9.5F);
            txtPassword.Location = new Point(176, 410);
            txtPassword.MaxLength = 100;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(140, 24);
            txtPassword.TabIndex = 13;
            txtPassword.UseSystemPasswordChar = true;

            lblConfirmar.AutoSize = true;
            lblConfirmar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblConfirmar.ForeColor = Color.FromArgb(15, 23, 42);
            lblConfirmar.Location = new Point(328, 390);
            lblConfirmar.Name = "lblConfirmar";
            lblConfirmar.Text = "Confirmar *";

            txtConfirmar.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmar.Font = new Font("Segoe UI", 9.5F);
            txtConfirmar.Location = new Point(328, 410);
            txtConfirmar.MaxLength = 100;
            txtConfirmar.Name = "txtConfirmar";
            txtConfirmar.Size = new Size(138, 24);
            txtConfirmar.TabIndex = 14;
            txtConfirmar.UseSystemPasswordChar = true;

            chkMostrar.AutoSize = true;
            chkMostrar.Font = new Font("Segoe UI", 8.5F);
            chkMostrar.ForeColor = Color.FromArgb(100, 116, 139);
            chkMostrar.Location = new Point(24, 442);
            chkMostrar.Name = "chkMostrar";
            chkMostrar.TabIndex = 15;
            chkMostrar.Text = "Mostrar contraseñas";
            chkMostrar.CheckedChanged += chkMostrar_CheckedChanged;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 8.5F);
            lblError.ForeColor = Color.FromArgb(220, 38, 38);
            lblError.Location = new Point(24, 466);
            lblError.Name = "lblError";
            lblError.Size = new Size(442, 34);
            // 
            // btnRegistrar y btnCancelar
            // 
            btnRegistrar.BackColor = Color.FromArgb(37, 99, 235);
            btnRegistrar.Cursor = Cursors.Hand;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Location = new Point(24, 508);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(280, 40);
            btnRegistrar.TabIndex = 16;
            btnRegistrar.Text = "Crear Cuenta";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;

            btnCancelar.BackColor = Color.White;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.FromArgb(15, 23, 42);
            btnCancelar.Location = new Point(316, 508);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(150, 40);
            btnCancelar.TabIndex = 17;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // pnlLoading
            // 
            pnlLoading.BackColor = Color.FromArgb(241, 245, 249);
            pnlLoading.Controls.Add(pbLoading);
            pnlLoading.Controls.Add(lblLoading);
            pnlLoading.Dock = DockStyle.Fill;
            pnlLoading.Location = new Point(0, 0);
            pnlLoading.Name = "pnlLoading";
            pnlLoading.Size = new Size(540, 610);
            pnlLoading.TabIndex = 1;
            pnlLoading.Visible = false;

            lblLoading.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblLoading.ForeColor = Color.FromArgb(15, 23, 42);
            lblLoading.Location = new Point(90, 260);
            lblLoading.Name = "lblLoading";
            lblLoading.Size = new Size(360, 26);
            lblLoading.Text = "Procesando...";
            lblLoading.TextAlign = ContentAlignment.MiddleCenter;

            pbLoading.Location = new Point(100, 296);
            pbLoading.MarqueeAnimationSpeed = 30;
            pbLoading.Name = "pbLoading";
            pbLoading.Size = new Size(340, 22);
            pbLoading.Style = ProgressBarStyle.Marquee;
            // 
            // FrmRegistroCliente
            // 
            AcceptButton = btnRegistrar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            CancelButton = btnCancelar;
            ClientSize = new Size(540, 610);
            Controls.Add(pnlCard);
            Controls.Add(pnlLoading);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmRegistroCliente";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sistema Hotelero — Registro de Cliente";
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
        private Label lblTipoDoc = null!;
        private ComboBox cboTipoDoc = null!;
        private Label lblNumDoc = null!;
        private TextBox txtNumDoc = null!;
        private Label lblNombres = null!;
        private TextBox txtNombres = null!;
        private Label lblApellidos = null!;
        private TextBox txtApellidos = null!;
        private Label lblNacionalidad = null!;
        private TextBox txtNacionalidad = null!;
        private Label lblNacimiento = null!;
        private DateTimePicker dtpNacimiento = null!;
        private Label lblEmail = null!;
        private TextBox txtEmail = null!;
        private Label lblTelefono = null!;
        private TextBox txtTelefono = null!;
        private Label lblDireccion = null!;
        private TextBox txtDireccion = null!;
        private Panel pnlSeparador = null!;
        private Label lblCuenta = null!;
        private Label lblUsuario = null!;
        private TextBox txtUsuario = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private Label lblConfirmar = null!;
        private TextBox txtConfirmar = null!;
        private CheckBox chkMostrar = null!;
        private Label lblError = null!;
        private Button btnRegistrar = null!;
        private Button btnCancelar = null!;
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
    }
}
