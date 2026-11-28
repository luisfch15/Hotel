using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Dominio.InterfazLN
{
    public interface IPedidosRestauranteLN
    {
        Task<Result<ETPedidosRestaurante>> InsertarAsync(ETPedidosRestaurante obDatos);
        Task<Result<ETPedidosRestaurante>> ModificarAsync(ETPedidosRestaurante obDatos);
        Task<Result<bool>> EliminarAsync(ETPedidosRestaurante obDatos);
        Task<Result<IEnumerable<ETPedidosRestaurante>>> ObtenerAsync(ETPedidosRestaurante obDatos);
        Task<Result<ETPedidosRestaurante>> BuscarAsync(ETPedidosRestaurante obDatos);
        Task<Result<IEnumerable<ETPedidosRestaurante>>> ListarAsync();

        Task<Result<ETPedidosRestaurante>> CambiarEstadoPedidoAsync(int pedidoId, string nuevoEstado);
    }
}
