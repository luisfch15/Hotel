using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Dominio.InterfazLN
{
    public interface IPagoLN
    {
        Task<Result<ETPago>> InsertarAsync(ETPago obDatos);
        Task<Result<ETPago>> ModificarAsync(ETPago obDatos);
        Task<Result<bool>> EliminarAsync(ETPago obDatos);
        Task<Result<IEnumerable<ETPago>>> ObtenerAsync(ETPago obDatos);
        Task<Result<ETPago>> BuscarAsyc(ETPago obDatos);
        Task<Result<IEnumerable<ETPago>>> listarAsyc();
    }
}
