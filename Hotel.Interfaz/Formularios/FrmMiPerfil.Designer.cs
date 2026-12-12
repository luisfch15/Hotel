namespace Hotel.Interfaz.Formularios
{
    partial class FrmMiPerfil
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
            pnlResumen = new Panel();
            btnRecargar = new Button();
            lblEstatusCuenta = new Label();
            pnlSplit = new TableLayoutPanel();
            pnlDatosPersonales = new Panel();
            pnlCamposInfo = new Panel();
            pnlDatosCliente = new Panel();
            txtPreferencias = new TextBox();
            lblPreferencias = new Label();
            txtDireccion = new TextBox();
            lblDireccion = new Label();
            txtTelEmergencia = new TextBox();
            lblTelEmergencia = new Label();
            dtpNacimiento = new DateTimePicker();
            lblNacimiento = new Label();
            txtNacionalidad = new TextBox();
            lblNacionalidad = new Label();
            txtNumDoc = new TextBox();
            lblNumDoc = new Label();
            cboTipoDoc = new ComboBox();
            lblTipoDoc = new Label();
            lblSeccionCliente = new Label();
            txtTelefono = new TextBox();
            lblTelefono = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtApellidos = new TextBox();
            lblApellidos = new Label();
            txtNombres = new TextBox();
            lblNombres = new Label();
            lblTitInfo = new Label();
            pnlGuardarInfo = new Panel();
            btnGuardarInfo = new Button();
            pnlAcceso = new Panel();
            btnGuardarAcceso = new Button();
            lblErrorAcceso = new Label();
            chkMostrarPass = new CheckBox();
            txtPassConfirmar = new TextBox();
            lblPassConfirmar = new Label();
            txtPassNueva = new TextBox();
            lblPassNueva = new Label();
            txtPassActual = new TextBox();
            lblPassActual = new Label();
            txtUsuario = new TextBox();
            lblUsuarioAcceso = new Label();
            lblSubAcceso = new Label();
            lblTitAcceso = new Label();
            pnlLoading = new Panel();
            pbLoading = new ProgressBar();
            lblLoading = new Label();
            pnlResumen.SuspendLayout();
            pnlSplit.SuspendLayout();
            pnlDatosPersonales.SuspendLayout();
            pnlCamposInfo.SuspendLayout();
            pnlDatosCliente.SuspendLayout();
            pnlGuardarInfo.SuspendLayout();
            pnlAcceso.SuspendLayout();
            pnlLoading.SuspendLayout();
            SuspendLayout();
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.White;
            pnlResumen.BorderStyle = BorderStyle.FixedSingle;
            pnlResumen.Controls.Add(btnRecargar);
            pnlResumen.Controls.Add(lblEstatusCuenta);
            pnlResumen.Dock = DockStyle.Top;
            pnlResumen.Location = new Point(0, 0);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(960, 56);
            pnlResumen.TabIndex = 0;
            // 
            // lblEstatusCuenta
            // 
            lblEstatusCuenta.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblEstatusCuenta.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEstatusCuenta.ForeColor = Color.FromArgb(15, 23, 42);
            lblEstatusCuenta.Location = new Point(16, 8);
            lblEstatusCuenta.Name = "lblEstatusCuenta";
            lblEstatusCuenta.Size = new Size(790, 38);
            lblEstatusCuenta.TabIndex = 0;
            lblEstatusCuenta.Text = "Cargando información de tu cuenta...";
            lblEstatusCuenta.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnRecargar
            // 
            btnRecargar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRecargar.BackColor = Color.White;
            btnRecargar.Cursor = Cursors.Hand;
            btnRecargar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRecargar.FlatStyle = FlatStyle.Flat;
            btnRecargar.Font = new Font("Segoe UI", 9F);
            btnRecargar.Location = new Point(822, 11);
            btnRecargar.Name = "btnRecargar";
            btnRecargar.Size = new Size(122, 32);
            btnRecargar.TabIndex = 1;
            btnRecargar.Text = "↻ Recargar";
            btnRecargar.UseVisualStyleBackColor = false;
            btnRecargar.Click += btnRecargar_Click;
            // 
            // pnlSplit
            // 
            pnlSplit.ColumnCount = 2;
            pnlSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            pnlSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            pnlSplit.Controls.Add(pnlDatosPersonales, 0, 0);
            pnlSplit.Controls.Add(pnlAcceso, 1, 0);
            pnlSplit.Dock = DockStyle.Fill;
            pnlSplit.Location = new Point(0, 56);
            pnlSplit.Name = "pnlSplit";
            pnlSplit.Padding = new Padding(0, 12, 0, 0);
            pnlSplit.RowCount = 1;
            pnlSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlSplit.Size = new Size(960, 544);
            pnlSplit.TabIndex = 1;
            // 
            // pnlDatosPersonales
            // 
            pnlDatosPersonales.BackColor = Color.White;
            pnlDatosPersonales.BorderStyle = BorderStyle.FixedSingle;
            pnlDatosPersonales.Controls.Add(pnlCamposInfo);
            pnlDatosPersonales.Controls.Add(pnlGuardarInfo);
            pnlDatosPersonales.Dock = DockStyle.Fill;
            pnlDatosPersonales.Location = new Point(0, 12);
            pnlDatosPersonales.Margin = new Padding(0, 0, 12, 0);
            pnlDatosPersonales.Name = "pnlDatosPersonales";
            pnlDatosPersonales.Size = new Size(525, 532);
            pnlDatosPersonales.TabIndex = 0;
            // 
            // pnlGuardarInfo
            // 
            pnlGuardarInfo.BackColor = Color.FromArgb(248, 250, 252);
            pnlGuardarInfo.Controls.Add(btnGuardarInfo);
            pnlGuardarInfo.Dock = DockStyle.Bottom;
            pnlGuardarInfo.Location = new Point(0, 474);
            pnlGuardarInfo.Name = "pnlGuardarInfo";
            pnlGuardarInfo.Size = new Size(523, 56);
            pnlGuardarInfo.TabIndex = 1;
            // 
            // btnGuardarInfo
            // 
            btnGuardarInfo.BackColor = Color.FromArgb(37, 99, 235);
            btnGuardarInfo.Cursor = Cursors.Hand;
            btnGuardarInfo.FlatAppearance.BorderSize = 0;
            btnGuardarInfo.FlatStyle = FlatStyle.Flat;
            btnGuardarInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuardarInfo.ForeColor = Color.White;
            btnGuardarInfo.Location = new Point(18, 10);
            btnGuardarInfo.Name = "btnGuardarInfo";
            btnGuardarInfo.Size = new Size(210, 36);
            btnGuardarInfo.TabIndex = 0;
            btnGuardarInfo.Text = "Guardar Información";
            btnGuardarInfo.UseVisualStyleBackColor = false;
            btnGuardarInfo.Click += btnGuardarInfo_Click;
            // 
            // pnlCamposInfo
            // 
            pnlCamposInfo.AutoScroll = true;
            pnlCamposInfo.BackColor = Color.White;
            pnlCamposInfo.Controls.Add(pnlDatosCliente);
            pnlCamposInfo.Controls.Add(txtTelefono);
            pnlCamposInfo.Controls.Add(lblTelefono);
            pnlCamposInfo.Controls.Add(txtEmail);
            pnlCamposInfo.Controls.Add(lblEmail);
            pnlCamposInfo.Controls.Add(txtApellidos);
            pnlCamposInfo.Controls.Add(lblApellidos);
            pnlCamposInfo.Controls.Add(txtNombres);
            pnlCamposInfo.Controls.Add(lblNombres);
            pnlCamposInfo.Controls.Add(lblTitInfo);
            pnlCamposInfo.Dock = DockStyle.Fill;
            pnlCamposInfo.Location = new Point(0, 0);
            pnlCamposInfo.Name = "pnlCamposInfo";
            pnlCamposInfo.Padding = new Padding(0, 0, 0, 12);
            pnlCamposInfo.Size = new Size(523, 474);
            pnlCamposInfo.TabIndex = 0;
            // 
            // lblTitInfo
            // 
            lblTitInfo.AutoSize = true;
            lblTitInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitInfo.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitInfo.Location = new Point(18, 14);
            lblTitInfo.Name = "lblTitInfo";
            lblTitInfo.Size = new Size(188, 20);
            lblTitInfo.TabIndex = 0;
            lblTitInfo.Text = "Información de la Cuenta";
            // 
            // lblNombres
            // 
            lblNombres.AutoSize = true;
            lblNombres.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombres.Location = new Point(18, 48);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(72, 15);
            lblNombres.TabIndex = 1;
            lblNombres.Text = "Nombres *";
            // 
            // txtNombres
            // 
            txtNombres.BorderStyle = BorderStyle.FixedSingle;
            txtNombres.Location = new Point(18, 68);
            txtNombres.MaxLength = 100;
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(228, 24);
            txtNombres.TabIndex = 2;
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblApellidos.Location = new Point(260, 48);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(72, 15);
            lblApellidos.TabIndex = 3;
            lblApellidos.Text = "Apellidos *";
            // 
            // txtApellidos
            // 
            txtApellidos.BorderStyle = BorderStyle.FixedSingle;
            txtApellidos.Location = new Point(260, 68);
            txtApellidos.MaxLength = 100;
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(228, 24);
            txtApellidos.TabIndex = 4;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmail.Location = new Point(18, 104);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(134, 15);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "Correo electrónico *";
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Location = new Point(18, 124);
            txtEmail.MaxLength = 120;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(228, 24);
            txtEmail.TabIndex = 6;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTelefono.Location = new Point(260, 104);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(64, 15);
            lblTelefono.TabIndex = 7;
            lblTelefono.Text = "Teléfono";
            // 
            // txtTelefono
            // 
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.Location = new Point(260, 124);
            txtTelefono.MaxLength = 30;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(228, 24);
            txtTelefono.TabIndex = 8;
            // 
            // pnlDatosCliente
            // 
            pnlDatosCliente.Controls.Add(txtPreferencias);
            pnlDatosCliente.Controls.Add(lblPreferencias);
            pnlDatosCliente.Controls.Add(txtDireccion);
            pnlDatosCliente.Controls.Add(lblDireccion);
            pnlDatosCliente.Controls.Add(txtTelEmergencia);
            pnlDatosCliente.Controls.Add(lblTelEmergencia);
            pnlDatosCliente.Controls.Add(dtpNacimiento);
            pnlDatosCliente.Controls.Add(lblNacimiento);
            pnlDatosCliente.Controls.Add(txtNacionalidad);
            pnlDatosCliente.Controls.Add(lblNacionalidad);
            pnlDatosCliente.Controls.Add(txtNumDoc);
            pnlDatosCliente.Controls.Add(lblNumDoc);
            pnlDatosCliente.Controls.Add(cboTipoDoc);
            pnlDatosCliente.Controls.Add(lblTipoDoc);
            pnlDatosCliente.Controls.Add(lblSeccionCliente);
            pnlDatosCliente.Location = new Point(18, 162);
            pnlDatosCliente.Name = "pnlDatosCliente";
            pnlDatosCliente.Size = new Size(476, 304);
            pnlDatosCliente.TabIndex = 9;
            pnlDatosCliente.Visible = false;
            // 
            // lblSeccionCliente
            // 
            lblSeccionCliente.AutoSize = true;
            lblSeccionCliente.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSeccionCliente.ForeColor = Color.FromArgb(37, 99, 235);
            lblSeccionCliente.Location = new Point(0, 4);
            lblSeccionCliente.Name = "lblSeccionCliente";
            lblSeccionCliente.Size = new Size(188, 17);
            lblSeccionCliente.TabIndex = 0;
            lblSeccionCliente.Text = "Datos de Huésped y Estancia";
            // 
            // lblTipoDoc
            // 
            lblTipoDoc.AutoSize = true;
            lblTipoDoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTipoDoc.Location = new Point(0, 30);
            lblTipoDoc.Name = "lblTipoDoc";
            lblTipoDoc.Size = new Size(124, 15);
            lblTipoDoc.TabIndex = 1;
            lblTipoDoc.Text = "Tipo de documento";
            // 
            // cboTipoDoc
            // 
            cboTipoDoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoDoc.Items.AddRange(new object[] { "Cédula", "Pasaporte", "DNI", "DIMEX", "Licencia" });
            cboTipoDoc.Location = new Point(0, 50);
            cboTipoDoc.Name = "cboTipoDoc";
            cboTipoDoc.Size = new Size(228, 24);
            cboTipoDoc.TabIndex = 2;
            // 
            // lblNumDoc
            // 
            lblNumDoc.AutoSize = true;
            lblNumDoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNumDoc.Location = new Point(242, 30);
            lblNumDoc.Name = "lblNumDoc";
            lblNumDoc.Size = new Size(146, 15);
            lblNumDoc.TabIndex = 3;
            lblNumDoc.Text = "Número de documento *";
            // 
            // txtNumDoc
            // 
            txtNumDoc.BorderStyle = BorderStyle.FixedSingle;
            txtNumDoc.Location = new Point(242, 50);
            txtNumDoc.MaxLength = 30;
            txtNumDoc.Name = "txtNumDoc";
            txtNumDoc.Size = new Size(228, 24);
            txtNumDoc.TabIndex = 4;
            // 
            // lblNacionalidad
            // 
            lblNacionalidad.AutoSize = true;
            lblNacionalidad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNacionalidad.Location = new Point(0, 86);
            lblNacionalidad.Name = "lblNacionalidad";
            lblNacionalidad.Size = new Size(88, 15);
            lblNacionalidad.TabIndex = 5;
            lblNacionalidad.Text = "Nacionalidad";
            // 
            // txtNacionalidad
            // 
            txtNacionalidad.BorderStyle = BorderStyle.FixedSingle;
            txtNacionalidad.Location = new Point(0, 106);
            txtNacionalidad.MaxLength = 60;
            txtNacionalidad.Name = "txtNacionalidad";
            txtNacionalidad.Size = new Size(228, 24);
            txtNacionalidad.TabIndex = 6;
            // 
            // lblNacimiento
            // 
            lblNacimiento.AutoSize = true;
            lblNacimiento.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNacimiento.Location = new Point(242, 86);
            lblNacimiento.Name = "lblNacimiento";
            lblNacimiento.Size = new Size(132, 15);
            lblNacimiento.TabIndex = 7;
            lblNacimiento.Text = "Fecha de nacimiento";
            // 
            // dtpNacimiento
            // 
            dtpNacimiento.Format = DateTimePickerFormat.Short;
            dtpNacimiento.Location = new Point(242, 106);
            dtpNacimiento.Name = "dtpNacimiento";
            dtpNacimiento.Size = new Size(228, 24);
            dtpNacimiento.TabIndex = 8;
            // 
            // lblTelEmergencia
            // 
            lblTelEmergencia.AutoSize = true;
            lblTelEmergencia.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTelEmergencia.Location = new Point(0, 142);
            lblTelEmergencia.Name = "lblTelEmergencia";
            lblTelEmergencia.Size = new Size(146, 15);
            lblTelEmergencia.TabIndex = 9;
            lblTelEmergencia.Text = "Teléfono de emergencia";
            // 
            // txtTelEmergencia
            // 
            txtTelEmergencia.BorderStyle = BorderStyle.FixedSingle;
            txtTelEmergencia.Location = new Point(0, 162);
            txtTelEmergencia.MaxLength = 30;
            txtTelEmergencia.Name = "txtTelEmergencia";
            txtTelEmergencia.Size = new Size(228, 24);
            txtTelEmergencia.TabIndex = 10;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDireccion.Location = new Point(242, 142);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(142, 15);
            lblDireccion.TabIndex = 11;
            lblDireccion.Text = "Dirección de residencia";
            // 
            // txtDireccion
            // 
            txtDireccion.BorderStyle = BorderStyle.FixedSingle;
            txtDireccion.Location = new Point(242, 162);
            txtDireccion.MaxLength = 200;
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(228, 24);
            txtDireccion.TabIndex = 12;
            // 
            // lblPreferencias
            // 
            lblPreferencias.AutoSize = true;
            lblPreferencias.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPreferencias.Location = new Point(0, 198);
            lblPreferencias.Name = "lblPreferencias";
            lblPreferencias.Size = new Size(168, 15);
            lblPreferencias.TabIndex = 13;
            lblPreferencias.Text = "Preferencias de habitación";
            // 
            // txtPreferencias
            // 
            txtPreferencias.BorderStyle = BorderStyle.FixedSingle;
            txtPreferencias.Location = new Point(0, 218);
            txtPreferencias.MaxLength = 250;
            txtPreferencias.Multiline = true;
            txtPreferencias.Name = "txtPreferencias";
            txtPreferencias.Size = new Size(470, 62);
            txtPreferencias.TabIndex = 14;
            // 
            // pnlAcceso
            // 
            pnlAcceso.AutoScroll = true;
            pnlAcceso.BackColor = Color.White;
            pnlAcceso.BorderStyle = BorderStyle.FixedSingle;
            pnlAcceso.Controls.Add(btnGuardarAcceso);
            pnlAcceso.Controls.Add(lblErrorAcceso);
            pnlAcceso.Controls.Add(chkMostrarPass);
            pnlAcceso.Controls.Add(txtPassConfirmar);
            pnlAcceso.Controls.Add(lblPassConfirmar);
            pnlAcceso.Controls.Add(txtPassNueva);
            pnlAcceso.Controls.Add(lblPassNueva);
            pnlAcceso.Controls.Add(txtPassActual);
            pnlAcceso.Controls.Add(lblPassActual);
            pnlAcceso.Controls.Add(txtUsuario);
            pnlAcceso.Controls.Add(lblUsuarioAcceso);
            pnlAcceso.Controls.Add(lblSubAcceso);
            pnlAcceso.Controls.Add(lblTitAcceso);
            pnlAcceso.Dock = DockStyle.Fill;
            pnlAcceso.Location = new Point(537, 12);
            pnlAcceso.Margin = new Padding(0);
            pnlAcceso.Name = "pnlAcceso";
            pnlAcceso.Size = new Size(423, 532);
            pnlAcceso.TabIndex = 1;
            // 
            // lblTitAcceso
            // 
            lblTitAcceso.AutoSize = true;
            lblTitAcceso.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitAcceso.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitAcceso.Location = new Point(18, 14);
            lblTitAcceso.Name = "lblTitAcceso";
            lblTitAcceso.Size = new Size(156, 20);
            lblTitAcceso.TabIndex = 0;
            lblTitAcceso.Text = "Acceso y Seguridad";
            // 
            // lblSubAcceso
            // 
            lblSubAcceso.Font = new Font("Segoe UI", 8.5F);
            lblSubAcceso.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubAcceso.Location = new Point(18, 40);
            lblSubAcceso.Name = "lblSubAcceso";
            lblSubAcceso.Size = new Size(378, 32);
            lblSubAcceso.TabIndex = 1;
            lblSubAcceso.Text = "Cambia tu nombre de usuario o contraseña. Debes ingresar tu contraseña actual para confirmar los cambios.";
            // 
            // lblUsuarioAcceso
            // 
            lblUsuarioAcceso.AutoSize = true;
            lblUsuarioAcceso.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsuarioAcceso.Location = new Point(18, 86);
            lblUsuarioAcceso.Name = "lblUsuarioAcceso";
            lblUsuarioAcceso.Size = new Size(134, 15);
            lblUsuarioAcceso.TabIndex = 2;
            lblUsuarioAcceso.Text = "Nombre de usuario *";
            // 
            // txtUsuario
            // 
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.Location = new Point(18, 106);
            txtUsuario.MaxLength = 50;
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(376, 24);
            txtUsuario.TabIndex = 3;
            // 
            // lblPassActual
            // 
            lblPassActual.AutoSize = true;
            lblPassActual.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassActual.Location = new Point(18, 144);
            lblPassActual.Name = "lblPassActual";
            lblPassActual.Size = new Size(126, 15);
            lblPassActual.TabIndex = 4;
            lblPassActual.Text = "Contraseña actual *";
            // 
            // txtPassActual
            // 
            txtPassActual.BorderStyle = BorderStyle.FixedSingle;
            txtPassActual.Location = new Point(18, 164);
            txtPassActual.Name = "txtPassActual";
            txtPassActual.Size = new Size(376, 24);
            txtPassActual.TabIndex = 5;
            txtPassActual.UseSystemPasswordChar = true;
            // 
            // lblPassNueva
            // 
            lblPassNueva.AutoSize = true;
            lblPassNueva.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassNueva.Location = new Point(18, 202);
            lblPassNueva.Name = "lblPassNueva";
            lblPassNueva.Size = new Size(176, 15);
            lblPassNueva.TabIndex = 6;
            lblPassNueva.Text = "Nueva contraseña (opcional)";
            // 
            // txtPassNueva
            // 
            txtPassNueva.BorderStyle = BorderStyle.FixedSingle;
            txtPassNueva.Location = new Point(18, 222);
            txtPassNueva.Name = "txtPassNueva";
            txtPassNueva.Size = new Size(376, 24);
            txtPassNueva.TabIndex = 7;
            txtPassNueva.UseSystemPasswordChar = true;
            // 
            // lblPassConfirmar
            // 
            lblPassConfirmar.AutoSize = true;
            lblPassConfirmar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassConfirmar.Location = new Point(18, 260);
            lblPassConfirmar.Name = "lblPassConfirmar";
            lblPassConfirmar.Size = new Size(176, 15);
            lblPassConfirmar.TabIndex = 8;
            lblPassConfirmar.Text = "Confirmar nueva contraseña";
            // 
            // txtPassConfirmar
            // 
            txtPassConfirmar.BorderStyle = BorderStyle.FixedSingle;
            txtPassConfirmar.Location = new Point(18, 280);
            txtPassConfirmar.Name = "txtPassConfirmar";
            txtPassConfirmar.Size = new Size(376, 24);
            txtPassConfirmar.TabIndex = 9;
            txtPassConfirmar.UseSystemPasswordChar = true;
            // 
            // chkMostrarPass
            // 
            chkMostrarPass.AutoSize = true;
            chkMostrarPass.Font = new Font("Segoe UI", 9F);
            chkMostrarPass.Location = new Point(18, 316);
            chkMostrarPass.Name = "chkMostrarPass";
            chkMostrarPass.Size = new Size(146, 19);
            chkMostrarPass.TabIndex = 10;
            chkMostrarPass.Text = "Mostrar contraseñas";
            chkMostrarPass.CheckedChanged += chkMostrarPass_CheckedChanged;
            // 
            // lblErrorAcceso
            // 
            lblErrorAcceso.Font = new Font("Segoe UI", 9F);
            lblErrorAcceso.ForeColor = Color.FromArgb(220, 38, 38);
            lblErrorAcceso.Location = new Point(18, 346);
            lblErrorAcceso.Name = "lblErrorAcceso";
            lblErrorAcceso.Size = new Size(376, 36);
            lblErrorAcceso.TabIndex = 11;
            // 
            // btnGuardarAcceso
            // 
            btnGuardarAcceso.BackColor = Color.FromArgb(15, 23, 42);
            btnGuardarAcceso.Cursor = Cursors.Hand;
            btnGuardarAcceso.FlatAppearance.BorderSize = 0;
            btnGuardarAcceso.FlatStyle = FlatStyle.Flat;
            btnGuardarAcceso.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuardarAcceso.ForeColor = Color.White;
            btnGuardarAcceso.Location = new Point(18, 392);
            btnGuardarAcceso.Name = "btnGuardarAcceso";
            btnGuardarAcceso.Size = new Size(240, 38);
            btnGuardarAcceso.TabIndex = 12;
            btnGuardarAcceso.Text = "Actualizar Usuario y Contraseña";
            btnGuardarAcceso.UseVisualStyleBackColor = false;
            btnGuardarAcceso.Click += btnGuardarAcceso_Click;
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
            lblLoading.Text = "Cargando tu perfil...";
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
            // FrmMiPerfil
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(960, 600);
            Controls.Add(pnlSplit);
            Controls.Add(pnlResumen);
            Controls.Add(pnlLoading);
            Name = "FrmMiPerfil";
            Text = "Mi Perfil";
            Load += FrmMiPerfil_Load;
            pnlResumen.ResumeLayout(false);
            pnlSplit.ResumeLayout(false);
            pnlDatosPersonales.ResumeLayout(false);
            pnlCamposInfo.ResumeLayout(false);
            pnlCamposInfo.PerformLayout();
            pnlDatosCliente.ResumeLayout(false);
            pnlDatosCliente.PerformLayout();
            pnlGuardarInfo.ResumeLayout(false);
            pnlAcceso.ResumeLayout(false);
            pnlAcceso.PerformLayout();
            pnlLoading.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlResumen = null!;
        private Label lblEstatusCuenta = null!;
        private Button btnRecargar = null!;
        private TableLayoutPanel pnlSplit = null!;
        private Panel pnlDatosPersonales = null!;
        private Panel pnlGuardarInfo = null!;
        private Button btnGuardarInfo = null!;
        private Panel pnlCamposInfo = null!;
        private Label lblTitInfo = null!;
        private Label lblNombres = null!;
        private TextBox txtNombres = null!;
        private Label lblApellidos = null!;
        private TextBox txtApellidos = null!;
        private Label lblEmail = null!;
        private TextBox txtEmail = null!;
        private Label lblTelefono = null!;
        private TextBox txtTelefono = null!;
        private Panel pnlDatosCliente = null!;
        private Label lblSeccionCliente = null!;
        private Label lblTipoDoc = null!;
        private ComboBox cboTipoDoc = null!;
        private Label lblNumDoc = null!;
        private TextBox txtNumDoc = null!;
        private Label lblNacionalidad = null!;
        private TextBox txtNacionalidad = null!;
        private Label lblNacimiento = null!;
        private DateTimePicker dtpNacimiento = null!;
        private Label lblTelEmergencia = null!;
        private TextBox txtTelEmergencia = null!;
        private Label lblDireccion = null!;
        private TextBox txtDireccion = null!;
        private Label lblPreferencias = null!;
        private TextBox txtPreferencias = null!;
        private Panel pnlAcceso = null!;
        private Label lblTitAcceso = null!;
        private Label lblSubAcceso = null!;
        private Label lblUsuarioAcceso = null!;
        private TextBox txtUsuario = null!;
        private Label lblPassActual = null!;
        private TextBox txtPassActual = null!;
        private Label lblPassNueva = null!;
        private TextBox txtPassNueva = null!;
        private Label lblPassConfirmar = null!;
        private TextBox txtPassConfirmar = null!;
        private CheckBox chkMostrarPass = null!;
        private Label lblErrorAcceso = null!;
        private Button btnGuardarAcceso = null!;
        private Panel pnlLoading = null!;
        private Label lblLoading = null!;
        private ProgressBar pbLoading = null!;
    }
}
