using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.DTO;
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
        Task<Result<ETPago>> BuscarAsync(ETPago obDatos);
        Task<Result<IEnumerable<ETPago>>> ListarAsync();

        // Consulta LINQ de ingresos por período mediante Sum y agrupaciones
        Task<Result<IEnumerable<IngresoPeriodoDTO>>> IngresosPorPeriodoAsync(DateTime? fechaInicio = null, DateTime? fechaFin = null);
    }
}
