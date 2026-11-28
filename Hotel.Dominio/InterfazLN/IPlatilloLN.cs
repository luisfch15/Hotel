using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.DTO;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Dominio.InterfazLN
{
    public interface IPlatilloLN
    {
        Task<Result<ETPlatillo>> InsertarAsync(ETPlatillo obDatos);
        Task<Result<ETPlatillo>> ModificarAsync(ETPlatillo obDatos);
        Task<Result<bool>> EliminarAsync(ETPlatillo obDatos);
        Task<Result<IEnumerable<ETPlatillo>>> ObtenerAsync(ETPlatillo obDatos);
        Task<Result<ETPlatillo>> BuscarAsync(ETPlatillo obDatos);
        Task<Result<IEnumerable<ETPlatillo>>> ListarAsync();

        // Consulta LINQ: platillos más solicitados con GroupBy, OrderByDescending y Take
        Task<Result<IEnumerable<PlatilloMasSolicitadoDTO>>> PlatillosMasSolicitadosAsync(int top = 5);
    }
}
