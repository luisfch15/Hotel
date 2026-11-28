using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Dominio.InterfazLN
{
    public interface ICategoriasPlatilloLN
    {
        Task<Result<ETCategoriasPlatillo>> InsertarAsync(ETCategoriasPlatillo obDatos);
        Task<Result<ETCategoriasPlatillo>> ModificarAsync(ETCategoriasPlatillo obDatos);
        Task<Result<bool>> EliminarAsync(ETCategoriasPlatillo obDatos);
        Task<Result<IEnumerable<ETCategoriasPlatillo>>> ObtenerAsync(ETCategoriasPlatillo obDatos);
        Task<Result<ETCategoriasPlatillo>> BuscarAsync(ETCategoriasPlatillo obDatos);
        Task<Result<IEnumerable<ETCategoriasPlatillo>>> ListarAsync();
    }
}
