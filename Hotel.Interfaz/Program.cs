using System.Globalization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Hotel.Interfaz.Controlador;
using Hotel.Interfaz.Formularios;
using Hotel.Interfaz.Sesion;

namespace Hotel.Interfaz
{
    internal static class Program
    {
        public static IConfiguration? Configuration;

        [STAThread]
        static void Main()
        {
            // Formato monetario en colones costarricenses (₡) para toda la aplicación WinForms
            var culturaCR = new CultureInfo("es-CR");
            culturaCR.NumberFormat.CurrencySymbol = "₡";
            CultureInfo.DefaultThreadCurrentCulture = culturaCR;
            CultureInfo.DefaultThreadCurrentUICulture = culturaCR;

            ApplicationConfiguration.Initialize();

            var host = CreateHostBuilder().Build();

            // Ciclo principal: permite cerrar sesión y volver al login sin cerrar el proceso
            while (true)
            {
                using var login = host.Services.GetRequiredService<FrmLogin>();
                if (login.ShowDialog() != DialogResult.OK)
                    break;

                using var principal = host.Services.GetRequiredService<FrmPrincipal>();
                Application.Run(principal);

                if (!principal.SolicitoCerrarSesion)
                    break;
            }
        }

        static IHostBuilder CreateHostBuilder() => Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration((context, config) =>
            {
                config.AddJsonFile(
                    "appsetting.json",
                    optional: false,
                    reloadOnChange: true);
            })
            .ConfigureServices((context, services) =>
            {
                Configuration = context.Configuration;

                // Sesión global en memoria
                services.AddSingleton<SesionActual>();

                // Controladores HTTP (consumen Hotel.API)
                services.AddTransient<UsuarioControlador>();
                services.AddTransient<ClienteControlador>();
                services.AddTransient<HabitacionControlador>();
                services.AddTransient<ReservacionControlador>();
                services.AddTransient<PagoFacturaControlador>();
                services.AddTransient<RestauranteControlador>();

                // Formularios (Windows Forms)
                services.AddTransient<FrmLogin>();
                services.AddTransient<FrmRegistroCliente>();
                services.AddTransient<FrmPrincipal>();
                services.AddTransient<FrmDashboardAdmin>();
                services.AddTransient<FrmMiEstadiaUsuario>();
                services.AddTransient<FrmMiPerfil>();
                services.AddTransient<FrmPersonal>();
                services.AddTransient<FrmHabitaciones>();
                services.AddTransient<FrmTipoHabitacion>();
                services.AddTransient<FrmClientes>();
                services.AddTransient<FrmNuevaReservacion>();
                services.AddTransient<FrmCheckInOut>();
                services.AddTransient<FrmPlatillos>();
                services.AddTransient<FrmRestauranteHuespedes>();
                services.AddTransient<FrmReportesOcupacion>();
            });
    }
}
