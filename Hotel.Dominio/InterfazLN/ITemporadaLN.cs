using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Dominio.InterfazLN
{
    public interface ITemporadaLN
    {
        Task<Result<ETTemporada>> InsertarAsync(ETTemporada obDatos);
        Task<Result<ETTemporada>> ModificarAsync(ETTemporada obDatos);
        Task<Result<bool>> EliminarAsync(ETTemporada obDatos);
        Task<Result<IEnumerable<ETTemporada>>> ObtenerAsync(ETTemporada obDatos);
        Task<Result<ETTemporada>> BuscarAsync(ETTemporada obDatos);
        Task<Result<IEnumerable<ETTemporada>>> ListarAsync();
    }
}
