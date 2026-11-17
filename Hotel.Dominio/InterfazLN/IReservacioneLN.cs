using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Dominio.InterfazLN
{
    public interface IReservacioneLN
    {
        Task<Result<ETReservacione>> InsertarAsync(ETReservacione obDatos);
        Task<Result<ETReservacione>> ModificarAsync(ETReservacione obDatos);
        Task<Result<bool>> EliminarAsync(ETReservacione obDatos);
        Task<Result<IEnumerable<ETReservacione>>> ObtenerAsync(ETReservacione obDatos);
        Task<Result<ETReservacione>> BuscarAsyc(ETReservacione obDatos);
        Task<Result<IEnumerable<ETReservacione>>> listarAsyc();
    }
}
