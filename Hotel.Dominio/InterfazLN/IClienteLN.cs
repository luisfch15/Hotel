using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Dominio.InterfazLN
{
    public interface IClienteLN
    {
        Task<Result<ETCliente>> InsertarAsync(ETCliente cliente);
        Task<Result<ETCliente>> ModificarAsync(ETCliente obDatos);
        Task<Result<bool>> EliminarAsync(ETCliente obDatos);
        Task<Result<IEnumerable<ETCliente>>> ObtenerAsync(ETCliente obDatos);
        Task<Result<ETCliente>> BuscarAsync(ETCliente obDatos);
        Task<Result<IEnumerable<ETCliente>>> ListarAsync();
    }
}
