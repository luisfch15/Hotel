using Microsoft.Extensions.Configuration;
using Hotel.Dominio.DTO;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Interfaz.Controlador
{
    /// <summary>
    /// Controlador HTTP para categorías, menú de platillos y pedidos de restaurante/cocina.
    /// </summary>
    public class RestauranteControlador : ApiClientBase
    {
        public RestauranteControlador(IConfiguration configuration) : base(configuration) { }

        // Categorías
        public Task<Result<IEnumerable<ETCategoriasPlatillo>>> ListarCategoriasAsync()
            => GetAsync<IEnumerable<ETCategoriasPlatillo>>("CategoriasPlatillo/Listar");

        public Task<Result<ETCategoriasPlatillo>> InsertarCategoriaAsync(ETCategoriasPlatillo cat)
            => PostAsync<ETCategoriasPlatillo>("CategoriasPlatillo/Insertar", cat);

        public Task<Result<ETCategoriasPlatillo>> ModificarCategoriaAsync(ETCategoriasPlatillo cat)
            => PutAsync<ETCategoriasPlatillo>("CategoriasPlatillo/Modificar", cat);

        public Task<Result<bool>> EliminarCategoriaAsync(int id)
            => DeleteAsync<bool>($"CategoriasPlatillo/Eliminar/{id}");

        // Platillos
        public Task<Result<IEnumerable<ETPlatillo>>> ListarPlatillosAsync()
            => GetAsync<IEnumerable<ETPlatillo>>("Platillo/Listar");

        public Task<Result<ETPlatillo>> InsertarPlatilloAsync(ETPlatillo platillo)
            => PostAsync<ETPlatillo>("Platillo/Insertar", platillo);

        public Task<Result<ETPlatillo>> ModificarPlatilloAsync(ETPlatillo platillo)
            => PutAsync<ETPlatillo>("Platillo/Modificar", platillo);

        public Task<Result<bool>> EliminarPlatilloAsync(int id)
            => DeleteAsync<bool>($"Platillo/Eliminar/{id}");

        public Task<Result<IEnumerable<PlatilloMasSolicitadoDTO>>> MasSolicitadosAsync(int top = 5)
            => GetAsync<IEnumerable<PlatilloMasSolicitadoDTO>>($"Platillo/MasSolicitados?top={top}");

        // Pedidos
        public Task<Result<IEnumerable<ETPedidosRestaurante>>> ListarPedidosAsync()
            => GetAsync<IEnumerable<ETPedidosRestaurante>>("PedidosRestaurante/Listar");

        public Task<Result<IEnumerable<ETPedidosRestaurante>>> ObtenerPedidosPorReservacionAsync(int reservacionId)
            => PostAsync<IEnumerable<ETPedidosRestaurante>>("PedidosRestaurante/Obtener", new ETPedidosRestaurante { ReservacionId = reservacionId });

        public Task<Result<ETPedidosRestaurante>> CrearPedidoAsync(ETPedidosRestaurante pedido)
            => PostAsync<ETPedidosRestaurante>("PedidosRestaurante/Insertar", pedido);

        public Task<Result<ETPedidosRestaurante>> CambiarEstadoPedidoAsync(int pedidoId, string nuevoEstado)
            => PutAsync<ETPedidosRestaurante>($"PedidosRestaurante/CambiarEstado/{pedidoId}?nuevoEstado={Uri.EscapeDataString(nuevoEstado)}");
    }
}
