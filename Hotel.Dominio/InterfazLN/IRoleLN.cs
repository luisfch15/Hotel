using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Dominio.InterfazLN
{
    public interface IRoleLN
    {
        Task<Result<ETRole>> InsertarAsync(ETRole obDatos);
        Task<Result<ETRole>> ModificarAsync(ETRole obDatos);
        Task<Result<bool>> EliminarAsync(ETRole obDatos);
        Task<Result<IEnumerable<ETRole>>> ObtenerAsync(ETRole obDatos);
        Task<Result<ETRole>> BuscarAsync(ETRole obDatos);
        Task<Result<IEnumerable<ETRole>>> ListarAsync();
    }
}
