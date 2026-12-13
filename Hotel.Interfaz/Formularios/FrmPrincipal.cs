using Microsoft.Extensions.DependencyInjection;
using Hotel.Interfaz.Componentes;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz.Formularios
{
    /// <summary>
    /// Ventana principal con menú lateral colapsable y contenedor de vistas hijas.
    /// Utilizada por todos los roles autenticados (Administrador, Recepción, Cocina, Limpieza y Cliente).
    /// </summary>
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

        /// <summary>
        /// Ajusta título, insignia, opciones visibles del menú y pantalla inicial según el perfil en sesión.
        /// </summary>
        private void ConfigurarSegunRol()
        {
            var perfil = _sesion.Perfil;

            Text = perfil switch
            {
                TipoPerfil.Administrador => "Hotel Suite — Panel de Administración",
                TipoPerfil.Recepcion => "Hotel Suite — Panel de Recepción",
                TipoPerfil.Cocina => "Hotel Suite — Panel de Cocina",
                TipoPerfil.Limpieza => "Hotel Suite — Panel de Limpieza y Habitaciones",
                _ => "Hotel Suite — Portal del Huésped"
            };

            lblUsuario.Text = _sesion.NombreCompleto;

            switch (perfil)
            {
                case TipoPerfil.Administrador:
                    lblRolBadge.Text = _sesion.NombreRol;
                    lblRolBadge.ForeColor = TemaMinimalista.Primario;
                    lblRolBadge.BackColor = Color.FromArgb(239, 246, 255);
                    break;
                case TipoPerfil.Recepcion:
                    lblRolBadge.Text = $"Recepción · {_sesion.NombreRol}";
                    lblRolBadge.ForeColor = Color.FromArgb(3, 105, 161);
                    lblRolBadge.BackColor = Color.FromArgb(224, 242, 254);
                    break;
                case TipoPerfil.Cocina:
                    lblRolBadge.Text = $"Cocina · {_sesion.NombreRol}";
                    lblRolBadge.ForeColor = Color.FromArgb(180, 83, 9);
                    lblRolBadge.BackColor = Color.FromArgb(254, 243, 199);
                    break;
                case TipoPerfil.Limpieza:
                    lblRolBadge.Text = $"Habitaciones · {_sesion.NombreRol}";
                    lblRolBadge.ForeColor = Color.FromArgb(109, 40, 217);
                    lblRolBadge.BackColor = Color.FromArgb(237, 233, 254);
                    break;
                default:
                    lblRolBadge.Text = $"Huésped · {_sesion.NombreRol}";
                    lblRolBadge.ForeColor = TemaMinimalista.Exito;
                    lblRolBadge.BackColor = Color.FromArgb(240, 253, 244);
                    break;
            }

            // Visibilidad independiente de apartados según permisos del puesto
            btnNavDashboard.Visible = _sesion.PuedeVerDashboard;
            btnNavHabitaciones.Visible = _sesion.PuedeVerHabitaciones;
            btnNavTipos.Visible = _sesion.PuedeVerTiposTarifas;
            btnNavClientes.Visible = _sesion.PuedeVerClientes;
            btnNavReservaciones.Visible = _sesion.PuedeVerReservaciones;
            btnNavReservaciones.Text = _sesion.PuedeGestionarTodasReservaciones
                ? "  ◷   Reservaciones"
                : "  ◷   Reservar Habitación";
            btnNavCheckInOut.Visible = _sesion.PuedeHacerCheckInOut;
            btnNavRestauranteAdmin.Visible = _sesion.PuedeVerCocina;
            btnNavRestauranteAdmin.Text = _sesion.EsCocina
                ? "  ♨   Comandas y Cocina"
                : "  ♨   Restaurante y Comandas";
            btnNavReportes.Visible = _sesion.PuedeVerReportes;
            btnNavPersonal.Visible = _sesion.PuedeGestionarPersonal;

            btnNavMiEstadia.Visible = _sesion.PuedeVerMiEstadia;
            btnNavRestauranteUsuario.Visible = _sesion.PuedePedirRestaurante;
            btnNavMiPerfil.Visible = true;

            InicializarSidebarToolTips();

            switch (perfil)
            {
                case TipoPerfil.Cocina:
                    ActivarBoton(btnNavRestauranteAdmin);
                    AbrirSeccion<FrmPlatillos>("Panel de Cocina y Comandas");
                    break;
                case TipoPerfil.Limpieza:
                    ActivarBoton(btnNavHabitaciones);
                    AbrirSeccion<FrmHabitaciones>("Mapa y Gestión de Habitaciones");
                    break;
                case TipoPerfil.Administrador:
                case TipoPerfil.Recepcion:
                    ActivarBoton(btnNavDashboard);
                    AbrirSeccion<FrmDashboardAdmin>("Panel Principal");
                    break;
                default:
                    ActivarBoton(btnNavMiEstadia);
                    AbrirSeccion<FrmMiEstadiaUsuario>("Mi Estadía");
                    break;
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

        /// <summary>
        /// Reemplaza el formulario embebido actual resolviendo la nueva sección mediante inyección de dependencias.
        /// </summary>
        public void AbrirSeccion<TForm>(string titulo) where TForm : Form
        {
            lblTituloSeccion.Text = titulo;
            lblLoading.Text = $"Cargando {titulo}...";
            pnlLoading.Visible = true;
            pnlLoading.BringToFront();

            try
            {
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
                else if (form is FrmMiPerfil perfil)
                    perfil.OnPerfilActualizado = () => lblUsuario.Text = _sesion.NombreCompleto;

                _formActual = form;
                pnlContenido.Controls.Add(form);
                form.Show();
                form.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo abrir '{titulo}': {ex.Message}", "Error de navegación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                pnlLoading.Visible = false;
            }
        }

        // Atajos de navegación disparados desde tarjetas o botones del dashboard y Mi Estadía
        private void NavegarDesdeDashboard(string destino)
        {
            switch (destino)
            {
                case "Habitaciones" when _sesion.PuedeVerHabitaciones:
                    ActivarBoton(btnNavHabitaciones);
                    AbrirSeccion<FrmHabitaciones>("Mapa y Gestión de Habitaciones");
                    break;
                case "Reservaciones" when _sesion.PuedeVerReservaciones:
                    ActivarBoton(btnNavReservaciones);
                    AbrirSeccion<FrmNuevaReservacion>(_sesion.PuedeGestionarTodasReservaciones ? "Gestión de Reservaciones" : "Reservar Habitación");
                    break;
                case "CheckInOut" when _sesion.PuedeHacerCheckInOut:
                    ActivarBoton(btnNavCheckInOut);
                    AbrirSeccion<FrmCheckInOut>("Check-In, Check-Out y Pagos");
                    break;
                case "Reportes" when _sesion.PuedeVerReportes:
                    ActivarBoton(btnNavReportes);
                    AbrirSeccion<FrmReportesOcupacion>("Reportes");
                    break;
                case "RestauranteUsuario" when _sesion.PuedePedirRestaurante:
                    ActivarBoton(btnNavRestauranteUsuario);
                    AbrirSeccion<FrmRestauranteHuespedes>("Restaurante y Room Service");
                    break;
            }
        }

        private void InicializarSidebarToolTips()
        {
            foreach (Control c in pnlNavBotones.Controls)
            {
                if (c is Button b)
                {
                    b.Tag = b.Text;
                    toolTipSidebar.SetToolTip(b, string.Empty);
                }
            }

            btnCerrarSesion.Tag = btnCerrarSesion.Text;
            toolTipSidebar.SetToolTip(btnCerrarSesion, string.Empty);
            toolTipSidebar.SetToolTip(btnToggleMenu, "Contraer menú");
        }

        private static (string Icono, string Nombre) ExtraerIconoYNombre(string textoCompleto)
        {
            var limpio = (textoCompleto ?? string.Empty).Trim();
            int idx = limpio.IndexOf(' ');
            if (idx < 0)
                return (limpio, limpio);

            return (limpio[..idx].Trim(), limpio[(idx + 1)..].Trim());
        }

        private void toolTipSidebar_Popup(object? sender, PopupEventArgs e)
        {
            if (e.AssociatedControl == null) return;
            var texto = toolTipSidebar.GetToolTip(e.AssociatedControl);
            if (string.IsNullOrEmpty(texto)) return;

            var tam = TextRenderer.MeasureText(texto, TemaMinimalista.FuenteNormal);
            e.ToolTipSize = new Size(tam.Width + 16, tam.Height + 10);
        }

        private void toolTipSidebar_Draw(object? sender, DrawToolTipEventArgs e)
        {
            using var fondo = new SolidBrush(TemaMinimalista.FondoSidebar);
            using var borde = new Pen(Color.FromArgb(51, 65, 85));
            e.Graphics.FillRectangle(fondo, e.Bounds);
            e.Graphics.DrawRectangle(borde, 0, 0, e.Bounds.Width - 1, e.Bounds.Height - 1);
            TextRenderer.DrawText(
                e.Graphics,
                e.ToolTipText,
                TemaMinimalista.FuenteNormal,
                e.Bounds,
                Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }

        // Alterna entre barra lateral expandida y compacta mostrando tooltips cuando queda solo en iconos
        private void btnToggleMenu_Click(object? sender, EventArgs e)
        {
            _sidebarExpandido = !_sidebarExpandido;
            pnlSidebar.Width = _sidebarExpandido ? 236 : 64;
            lblMarca.Visible = _sidebarExpandido;
            toolTipSidebar.SetToolTip(btnToggleMenu, _sidebarExpandido ? "Contraer menú" : "Expandir menú");

            foreach (Control c in pnlNavBotones.Controls)
            {
                if (c is Button b)
                {
                    string textoCompleto = b.Tag as string ?? b.Text;
                    var (icono, nombre) = ExtraerIconoYNombre(textoCompleto);

                    b.Width = _sidebarExpandido ? 220 : 48;
                    b.Text = _sidebarExpandido ? textoCompleto : icono;
                    b.TextAlign = _sidebarExpandido ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleCenter;
                    toolTipSidebar.SetToolTip(b, _sidebarExpandido ? string.Empty : nombre);
                }
            }

            string textoCerrar = btnCerrarSesion.Tag as string ?? btnCerrarSesion.Text;
            var (iconoCerrar, nombreCerrar) = ExtraerIconoYNombre(textoCerrar);
            btnCerrarSesion.Text = _sidebarExpandido ? textoCerrar : iconoCerrar;
            btnCerrarSesion.TextAlign = _sidebarExpandido ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleCenter;
            btnCerrarSesion.Padding = _sidebarExpandido ? new Padding(10, 0, 0, 0) : new Padding(0);
            toolTipSidebar.SetToolTip(btnCerrarSesion, _sidebarExpandido ? string.Empty : nombreCerrar);
        }

        private void btnCerrarSesion_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("¿Seguro que deseas cerrar tu sesión actual?", "Cerrar Sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            SolicitoCerrarSesion = true;
            _sesion.Cerrar();
            Close();
        }

        private void btnNavDashboard_Click(object? sender, EventArgs e) { ActivarBoton(btnNavDashboard); AbrirSeccion<FrmDashboardAdmin>("Panel Principal"); }
        private void btnNavMiEstadia_Click(object? sender, EventArgs e) { ActivarBoton(btnNavMiEstadia); AbrirSeccion<FrmMiEstadiaUsuario>("Mi Estadía"); }
        private void btnNavHabitaciones_Click(object? sender, EventArgs e) { ActivarBoton(btnNavHabitaciones); AbrirSeccion<FrmHabitaciones>("Mapa y Gestión de Habitaciones"); }
        private void btnNavTipos_Click(object? sender, EventArgs e) { ActivarBoton(btnNavTipos); AbrirSeccion<FrmTipoHabitacion>("Tipos de Habitación"); }
        private void btnNavClientes_Click(object? sender, EventArgs e) { ActivarBoton(btnNavClientes); AbrirSeccion<FrmClientes>("Registro y Gestión de Clientes"); }
        private void btnNavReservaciones_Click(object? sender, EventArgs e) { ActivarBoton(btnNavReservaciones); AbrirSeccion<FrmNuevaReservacion>(_sesion.PuedeGestionarTodasReservaciones ? "Gestión de Reservaciones" : "Reservar Habitación"); }
        private void btnNavCheckInOut_Click(object? sender, EventArgs e) { ActivarBoton(btnNavCheckInOut); AbrirSeccion<FrmCheckInOut>("Check-In, Check-Out y Pagos"); }
        private void btnNavRestauranteAdmin_Click(object? sender, EventArgs e) { ActivarBoton(btnNavRestauranteAdmin); AbrirSeccion<FrmPlatillos>(_sesion.EsCocina ? "Panel de Cocina y Comandas" : "Menú y Comandas del Restaurante"); }
        private void btnNavRestauranteUsuario_Click(object? sender, EventArgs e) { ActivarBoton(btnNavRestauranteUsuario); AbrirSeccion<FrmRestauranteHuespedes>("Restaurante y Room Service"); }
        private void btnNavReportes_Click(object? sender, EventArgs e) { ActivarBoton(btnNavReportes); AbrirSeccion<FrmReportesOcupacion>("Reportes"); }
        private void btnNavPersonal_Click(object? sender, EventArgs e) { ActivarBoton(btnNavPersonal); AbrirSeccion<FrmPersonal>("Personal y Roles"); }
        private void btnNavMiPerfil_Click(object? sender, EventArgs e) { ActivarBoton(btnNavMiPerfil); AbrirSeccion<FrmMiPerfil>("Mi Perfil"); }
    }
}
