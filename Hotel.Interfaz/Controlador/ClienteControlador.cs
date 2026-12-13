using Microsoft.Extensions.Configuration;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Interfaz.Controlador
{
    /// <summary>
    /// Controlador HTTP para operaciones CRUD sobre clientes/huéspedes.
    /// </summary>
    public class ClienteControlador : ApiClientBase
    {
        public ClienteControlador(IConfiguration configuration) : base(configuration) { }

        public Task<Result<IEnumerable<ETCliente>>> ListarAsync()
            => GetAsync<IEnumerable<ETCliente>>("Cliente/Listar");

        public Task<Result<ETCliente>> BuscarAsync(int id)
            => GetAsync<ETCliente>($"Cliente/Buscar/{id}");

        public Task<Result<IEnumerable<ETCliente>>> ObtenerAsync(ETCliente filtro)
            => PostAsync<IEnumerable<ETCliente>>("Cliente/Obtener", filtro);

        public Task<Result<ETCliente>> InsertarAsync(ETCliente obDatos)
            => PostAsync<ETCliente>("Cliente/Insertar", obDatos);

        public Task<Result<ETCliente>> ModificarAsync(ETCliente obDatos)
            => PutAsync<ETCliente>("Cliente/Modificar", obDatos);

        public Task<Result<bool>> EliminarAsync(int id)
            => DeleteAsync<bool>($"Cliente/Eliminar/{id}");
    }
}
