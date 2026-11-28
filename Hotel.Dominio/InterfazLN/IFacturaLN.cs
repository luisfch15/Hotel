using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Dominio.InterfazLN
{
    public interface IFacturaLN
    {
        Task<Result<ETFactura>> InsertarAsync(ETFactura obDatos);
        Task<Result<ETFactura>> ModificarAsync(ETFactura obDatos);
        Task<Result<bool>> EliminarAsync(ETFactura obDatos);
        Task<Result<IEnumerable<ETFactura>>> ObtenerAsync(ETFactura obDatos);
        Task<Result<ETFactura>> BuscarAsync(ETFactura obDatos);
        Task<Result<IEnumerable<ETFactura>>> ListarAsync();
    }
}
