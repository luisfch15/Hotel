using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Dominio.InterfazLN
{
    public interface IDetalleFacturaLN
    {
        Task<Result<ETDetalleFactura>> InsertarAsync(ETDetalleFactura obDatos);
        Task<Result<ETDetalleFactura>> ModificarAsync(ETDetalleFactura obDatos);
        Task<Result<bool>> EliminarAsync(ETDetalleFactura obDatos);
        Task<Result<IEnumerable<ETDetalleFactura>>> ObtenerAsync(ETDetalleFactura obDatos);
        Task<Result<ETDetalleFactura>> BuscarAsync(ETDetalleFactura obDatos);
        Task<Result<IEnumerable<ETDetalleFactura>>> ListarAsync();
    }
}
