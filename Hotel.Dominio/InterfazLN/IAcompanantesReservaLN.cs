using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Dominio.InterfazLN
{
    public interface IAcompanantesReservaLN
    {
        Task<Result<ETAcompanantesReserva>> InsertarAsync(ETAcompanantesReserva obDatos);
        Task<Result<ETAcompanantesReserva>> ModificarAsync(ETAcompanantesReserva obDatos);
        Task<Result<bool>> EliminarAsync(ETAcompanantesReserva obDatos);
        Task<Result<IEnumerable<ETAcompanantesReserva>>> ObtenerAsync(ETAcompanantesReserva obDatos);
        Task<Result<ETAcompanantesReserva>> BuscarAsync(ETAcompanantesReserva obDatos);
        Task<Result<IEnumerable<ETAcompanantesReserva>>> ListarAsync();
    }
}
