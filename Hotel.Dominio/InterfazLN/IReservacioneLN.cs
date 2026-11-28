using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.DTO;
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
        Task<Result<ETReservacione>> BuscarAsync(ETReservacione obDatos);
        Task<Result<IEnumerable<ETReservacione>>> ListarAsync();

        // Operaciones transaccionales y consultas LINQ requeridas por el enunciado
        Task<Result<ETReservacione>> RegistrarCheckInAsync(int reservacionId, string? codigoLlaveMagnetica = null);
        Task<Result<ETReservacione>> RegistrarCheckOutAsync(int reservacionId, bool inspeccionOk = true, decimal ajustesAutorizados = 0m, string? observacionesCheckOut = null);
        Task<Result<IEnumerable<ResumenOcupacionMesDTO>>> ResumenOcupacionPorMesAsync(int? anio = null);
        Task<Result<decimal>> ConsultarSaldoPendienteAsync(int reservacionId);
    }
}
