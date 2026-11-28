using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Dominio.InterfazLN
{
    public interface ITiposHabitacionLN
    {
        Task<Result<ETTiposHabitacion>> InsertarAsync(ETTiposHabitacion obDatos);
        Task<Result<ETTiposHabitacion>> ModificarAsync(ETTiposHabitacion obDatos);
        Task<Result<bool>> EliminarAsync(ETTiposHabitacion obDatos);
        Task<Result<IEnumerable<ETTiposHabitacion>>> ObtenerAsync(ETTiposHabitacion obDatos);
        Task<Result<ETTiposHabitacion>> BuscarAsync(ETTiposHabitacion obDatos);
        Task<Result<IEnumerable<ETTiposHabitacion>>> ListarAsync();
    }
}
