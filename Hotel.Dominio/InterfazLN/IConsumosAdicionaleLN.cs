using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Dominio.InterfazLN
{
    public interface IConsumosAdicionaleLN
    {
        Task<Result<ETConsumosAdicionale>> InsertarAsync(ETConsumosAdicionale obDatos);
        Task<Result<ETConsumosAdicionale>> ModificarAsync(ETConsumosAdicionale obDatos);
        Task<Result<bool>> EliminarAsync(ETConsumosAdicionale obDatos);
        Task<Result<IEnumerable<ETConsumosAdicionale>>> ObtenerAsync(ETConsumosAdicionale obDatos);
        Task<Result<ETConsumosAdicionale>> BuscarAsync(ETConsumosAdicionale obDatos);
        Task<Result<IEnumerable<ETConsumosAdicionale>>> ListarAsync();
    }
}
