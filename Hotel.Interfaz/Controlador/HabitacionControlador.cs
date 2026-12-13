using Microsoft.Extensions.Configuration;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Interfaz.Controlador
{
    /// <summary>
    /// Controlador HTTP para habitaciones, consultas de disponibilidad y tipos de habitación.
    /// </summary>
    public class HabitacionControlador : ApiClientBase
    {
        public HabitacionControlador(IConfiguration configuration) : base(configuration) { }

        public Task<Result<IEnumerable<ETHabitacione>>> ListarAsync()
            => GetAsync<IEnumerable<ETHabitacione>>("Habitacione/Listar");

        public Task<Result<ETHabitacione>> BuscarAsync(int id)
            => GetAsync<ETHabitacione>($"Habitacione/Buscar/{id}");

        public Task<Result<ETHabitacione>> InsertarAsync(ETHabitacione obDatos)
            => PostAsync<ETHabitacione>("Habitacione/Insertar", obDatos);

        public Task<Result<ETHabitacione>> ModificarAsync(ETHabitacione obDatos)
            => PutAsync<ETHabitacione>("Habitacione/Modificar", obDatos);

        public Task<Result<bool>> EliminarAsync(int id)
            => DeleteAsync<bool>($"Habitacione/Eliminar/{id}");

        public Task<Result<IEnumerable<ETHabitacione>>> DisponiblesAsync(
            DateTime fechaEntrada,
            DateTime fechaSalida,
            int cantidadHuespedes,
            int? tipoHabitacionId = null)
        {
            var qs = $"Habitacione/Disponibles?fechaEntrada={Uri.EscapeDataString(fechaEntrada.ToString("yyyy-MM-dd"))}&fechaSalida={Uri.EscapeDataString(fechaSalida.ToString("yyyy-MM-dd"))}&cantidadHuespedes={cantidadHuespedes}";
            if (tipoHabitacionId.HasValue && tipoHabitacionId.Value > 0)
                qs += $"&tipoHabitacionId={tipoHabitacionId.Value}";
            return GetAsync<IEnumerable<ETHabitacione>>(qs);
        }

        public Task<Result<IEnumerable<ETHabitacione>>> OrdenadasPorTarifaYCapacidadAsync()
            => GetAsync<IEnumerable<ETHabitacione>>("Habitacione/OrdenadasPorTarifaYCapacidad");

        // Tipos de Habitación
        public Task<Result<IEnumerable<ETTiposHabitacion>>> ListarTiposAsync()
            => GetAsync<IEnumerable<ETTiposHabitacion>>("TiposHabitacion/Listar");

        public Task<Result<ETTiposHabitacion>> InsertarTipoAsync(ETTiposHabitacion obDatos)
            => PostAsync<ETTiposHabitacion>("TiposHabitacion/Insertar", obDatos);

        public Task<Result<ETTiposHabitacion>> ModificarTipoAsync(ETTiposHabitacion obDatos)
            => PutAsync<ETTiposHabitacion>("TiposHabitacion/Modificar", obDatos);

        public Task<Result<bool>> EliminarTipoAsync(int id)
            => DeleteAsync<bool>($"TiposHabitacion/Eliminar/{id}");
    }
}
