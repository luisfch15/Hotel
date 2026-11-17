using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Dominio.InterfazLN
{
    public interface IHabitacioneLN
    {
        Task<Result<ETHabitacione>> InsertarAsync(ETHabitacione obDatos);
        Task<Result<ETHabitacione>> ModificarAsync(ETHabitacione obDatos);
        Task<Result<bool>> EliminarAsync(ETHabitacione obDatos);
        Task<Result<IEnumerable<ETHabitacione>>> ObtenerAsync(ETHabitacione obDatos);
        Task<Result<ETHabitacione>> BuscarAsyc(ETHabitacione obDatos);
        Task<Result<IEnumerable<ETHabitacione>>> listarAsyc();
    }
}
