using Microsoft.Extensions.Configuration;
using System.Globalization;
using Hotel.Dominio.DTO;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Interfaz.Controlador
{
    /// <summary>
    /// Controlador HTTP para reservaciones, Check-In/Check-Out, temporadas y reportes de ocupación.
    /// </summary>
    public class ReservacionControlador : ApiClientBase
    {
        public ReservacionControlador(IConfiguration configuration) : base(configuration) { }

        public Task<Result<IEnumerable<ETReservacione>>> ListarAsync()
            => GetAsync<IEnumerable<ETReservacione>>("Reservacione/Listar");

        public Task<Result<ETReservacione>> BuscarAsync(int id)
            => GetAsync<ETReservacione>($"Reservacione/Buscar/{id}");

        public Task<Result<IEnumerable<ETReservacione>>> ObtenerAsync(ETReservacione filtro)
            => PostAsync<IEnumerable<ETReservacione>>("Reservacione/Obtener", filtro);

        public Task<Result<ETReservacione>> InsertarAsync(ETReservacione obDatos)
            => PostAsync<ETReservacione>("Reservacione/Insertar", obDatos);

        public Task<Result<ETReservacione>> ModificarAsync(ETReservacione obDatos)
            => PutAsync<ETReservacione>("Reservacione/Modificar", obDatos);

        public Task<Result<bool>> EliminarAsync(int id)
            => DeleteAsync<bool>($"Reservacione/Eliminar/{id}");

        public Task<Result<ETReservacione>> RegistrarCheckInAsync(int reservacionId, string? codigoLlave = null)
        {
            var ruta = $"Reservacione/CheckIn/{reservacionId}";
            if (!string.IsNullOrWhiteSpace(codigoLlave))
                ruta += $"?codigoLlaveMagnetica={Uri.EscapeDataString(codigoLlave)}";
            return PostAsync<ETReservacione>(ruta);
        }

        public Task<Result<ETReservacione>> RegistrarCheckOutAsync(
            int reservacionId,
            bool inspeccionOk = true,
            decimal ajustesAutorizados = 0m,
            string? observaciones = null)
        {
            var ruta = $"Reservacione/CheckOut/{reservacionId}?inspeccionOk={inspeccionOk.ToString().ToLowerInvariant()}&ajustesAutorizados={ajustesAutorizados.ToString(CultureInfo.InvariantCulture)}";
            if (!string.IsNullOrWhiteSpace(observaciones))
                ruta += $"&observacionesCheckOut={Uri.EscapeDataString(observaciones)}";
            return PostAsync<ETReservacione>(ruta);
        }

        public Task<Result<IEnumerable<ResumenOcupacionMesDTO>>> ResumenOcupacionAsync(int? anio = null)
        {
            var ruta = anio.HasValue && anio.Value > 0
                ? $"Reservacione/ResumenOcupacion?anio={anio.Value}"
                : "Reservacione/ResumenOcupacion";
            return GetAsync<IEnumerable<ResumenOcupacionMesDTO>>(ruta);
        }

        public Task<Result<decimal>> ConsultarSaldoPendienteAsync(int reservacionId)
            => GetAsync<decimal>($"Reservacione/SaldoPendiente/{reservacionId}");

        public Task<Result<IEnumerable<ETTemporada>>> ListarTemporadasAsync()
            => GetAsync<IEnumerable<ETTemporada>>("Temporada/Listar");
    }
}
