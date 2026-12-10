using Microsoft.Extensions.DependencyInjection;
using Hotel.Interfaz.Componentes;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    public partial class FrmPrincipal : Form
    {
        private readonly IServiceProvider _services;
        private readonly SesionActual _sesion;
        private Button? _btnActivo;
        private Form? _formActual;
        private bool _sidebarExpandido = true;

        public bool SolicitoCerrarSesion { get; private set; }

        public FrmPrincipal(IServiceProvider services, SesionActual sesion)
        {
            InitializeComponent();
            _services = services;
            _sesion = sesion;
            ConfigurarSegunRol();
        }

        private void ConfigurarSegunRol()
        {
            bool esCocina = _sesion.EsCocina;
            bool esAdmin = _sesion.EsAdministrador && !esCocina;

            Text = esCocina
                ? "Hotel Suite — Panel de Cocina"
                : esAdmin
                    ? "Hotel Suite — Panel de Administración"
                    : "Hotel Suite — Portal del Huésped";

            lblUsuario.Text = _sesion.NombreCompleto;
            lblRolBadge.Text = esCocina
                ? $"Cocina · {_sesion.NombreRol}"
                : esAdmin
                    ? _sesion.NombreRol
                    : $"Huésped · {_sesion.NombreRol}";

            if (esCocina)
            {
                lblRolBadge.ForeColor = Color.FromArgb(180, 83, 9);
                lblRolBadge.BackColor = Color.FromArgb(254, 243, 199);
            }
            else
            {
                lblRolBadge.ForeColor = esAdmin ? TemaMinimalista.Primario : TemaMinimalista.Exito;
                lblRolBadge.BackColor = esAdmin ? Color.FromArgb(239, 246, 255) : Color.FromArgb(240, 253, 244);
            }

            // Visibilidad de apartados según perfil
            btnNavDashboard.Visible = esAdmin;
            btnNavHabitaciones.Visible = esAdmin;
            btnNavTipos.Visible = esAdmin;
            btnNavClientes.Visible = esAdmin;
            btnNavReservaciones.Visible = !esCocina;
            btnNavReservaciones.Text = esAdmin ? "  ◷   Reservaciones" : "  ◷   Reservar Habitación";
            btnNavCheckInOut.Visible = esAdmin;
            btnNavRestauranteAdmin.Visible = esAdmin || esCocina;
            btnNavRestauranteAdmin.Text = esCocina ? "  ♨   Comandas y Cocina" : "  ♨   Restaurante y Comandas";
            btnNavReportes.Visible = esAdmin;

            btnNavMiEstadia.Visible = !esAdmin && !esCocina;
            btnNavRestauranteUsuario.Visible = !esAdmin && !esCocina;

            if (esCocina)
            {
                ActivarBoton(btnNavRestauranteAdmin);
                AbrirSeccion<FrmPlatillos>("Panel de Cocina y Comandas");
            }
            else if (esAdmin)
            {
                ActivarBoton(btnNavDashboard);
                AbrirSeccion<FrmDashboardAdmin>("Panel Principal");
            }
            else
            {
                ActivarBoton(btnNavMiEstadia);
                AbrirSeccion<FrmMiEstadiaUsuario>("Mi Estadía");
            }
        }

        private void ActivarBoton(Button btn)
        {
            if (_btnActivo != null)
            {
                _btnActivo.BackColor = TemaMinimalista.FondoSidebar;
                _btnActivo.ForeColor = Color.FromArgb(203, 213, 225);
                _btnActivo.Font = TemaMinimalista.FuenteNormal;
            }
            _btnActivo = btn;
            _btnActivo.BackColor = TemaMinimalista.FondoSidebarActivo;
            _btnActivo.ForeColor = Color.White;
            _btnActivo.Font = TemaMinimalista.FuenteNegrita;
        }

        public void AbrirSeccion<TForm>(string titulo) where TForm : Form
        {
            lblTituloSeccion.Text = titulo;
            lblLoading.Text = $"Cargando {titulo}...";
            pnlLoading.Visible = true;
            pnlLoading.BringToFront();

            if (_formActual != null)
            {
                pnlContenido.Controls.Remove(_formActual);
                _formActual.Close();
                _formActual.Dispose();
                _formActual = null;
            }

            var form = _services.GetRequiredService<TForm>();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            if (form is FrmDashboardAdmin dash)
                dash.NavegarA = NavegarDesdeDashboard;
            else if (form is FrmMiEstadiaUsuario est)
                est.NavegarA = NavegarDesdeDashboard;

            _formActual = form;
            pnlContenido.Controls.Add(form);
            pnlLoading.Visible = false;
            form.Show();
            form.BringToFront();
        }

        private void NavegarDesdeDashboard(string destino)
        {
            switch (destino)
            {
                case "Habitaciones": ActivarBoton(btnNavHabitaciones); AbrirSeccion<FrmHabitaciones>("Mapa y Gestión de Habitaciones"); break;
                case "Reservaciones": ActivarBoton(btnNavReservaciones); AbrirSeccion<FrmNuevaReservacion>("Gestión de Reservaciones"); break;
                case "CheckInOut": ActivarBoton(btnNavCheckInOut); AbrirSeccion<FrmCheckInOut>("Check-In, Check-Out y Pagos"); break;
                case "Reportes": ActivarBoton(btnNavReportes); AbrirSeccion<FrmReportesOcupacion>("Reportes"); break;
                case "RestauranteUsuario": ActivarBoton(btnNavRestauranteUsuario); AbrirSeccion<FrmRestauranteHuespedes>("Restaurante y Room Service"); break;
            }
        }

        private void btnToggleMenu_Click(object? sender, EventArgs e)
        {
            _sidebarExpandido = !_sidebarExpandido;
            pnlSidebar.Width = _sidebarExpandido ? 236 : 64;
            lblMarca.Visible = _sidebarExpandido;
            foreach (Control c in pnlNavBotones.Controls)
            {
                if (c is Button b)
                    b.Width = _sidebarExpandido ? 220 : 48;
            }
        }

        private void btnCerrarSesion_Click(object? sender, EventArgs e)
        {
            SolicitoCerrarSesion = true;
            _sesion.Cerrar();
            Close();
        }

        private void btnNavDashboard_Click(object? sender, EventArgs e) { ActivarBoton(btnNavDashboard); AbrirSeccion<FrmDashboardAdmin>("Panel Principal"); }
        private void btnNavMiEstadia_Click(object? sender, EventArgs e) { ActivarBoton(btnNavMiEstadia); AbrirSeccion<FrmMiEstadiaUsuario>("Mi Estadía"); }
        private void btnNavHabitaciones_Click(object? sender, EventArgs e) { ActivarBoton(btnNavHabitaciones); AbrirSeccion<FrmHabitaciones>("Mapa y Gestión de Habitaciones"); }
        private void btnNavTipos_Click(object? sender, EventArgs e) { ActivarBoton(btnNavTipos); AbrirSeccion<FrmTipoHabitacion>("Tipos de Habitación"); }
        private void btnNavClientes_Click(object? sender, EventArgs e) { ActivarBoton(btnNavClientes); AbrirSeccion<FrmClientes>("Registro y Gestión de Clientes"); }
        private void btnNavReservaciones_Click(object? sender, EventArgs e) { ActivarBoton(btnNavReservaciones); AbrirSeccion<FrmNuevaReservacion>(_sesion.EsAdministrador ? "Gestión de Reservaciones" : "Reservar Habitación"); }
        private void btnNavCheckInOut_Click(object? sender, EventArgs e) { ActivarBoton(btnNavCheckInOut); AbrirSeccion<FrmCheckInOut>("Check-In, Check-Out y Pagos"); }
        private void btnNavRestauranteAdmin_Click(object? sender, EventArgs e) { ActivarBoton(btnNavRestauranteAdmin); AbrirSeccion<FrmPlatillos>(_sesion.EsCocina ? "Panel de Cocina y Comandas" : "Menú y Comandas del Restaurante"); }
        private void btnNavRestauranteUsuario_Click(object? sender, EventArgs e) { ActivarBoton(btnNavRestauranteUsuario); AbrirSeccion<FrmRestauranteHuespedes>("Restaurante y Room Service"); }
        private void btnNavReportes_Click(object? sender, EventArgs e) { ActivarBoton(btnNavReportes); AbrirSeccion<FrmReportesOcupacion>("Reportes"); }
    }
}
