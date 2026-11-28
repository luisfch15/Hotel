using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Dominio.InterfazLN
{
    public interface IDetallePedidoLN
    {
        Task<Result<ETDetallePedido>> InsertarAsync(ETDetallePedido obDatos);
        Task<Result<ETDetallePedido>> ModificarAsync(ETDetallePedido obDatos);
        Task<Result<bool>> EliminarAsync(ETDetallePedido obDatos);
        Task<Result<IEnumerable<ETDetallePedido>>> ObtenerAsync(ETDetallePedido obDatos);
        Task<Result<ETDetallePedido>> BuscarAsync(ETDetallePedido obDatos);
        Task<Result<IEnumerable<ETDetallePedido>>> ListarAsync();
    }
}
