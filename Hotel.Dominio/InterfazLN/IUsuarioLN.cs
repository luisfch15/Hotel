using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Utilitario;

namespace Hotel.Dominio.InterfazLN
{
    public interface IUsuarioLN
    {
        Task<Result<ETUsuario>> InsertarAsync(ETUsuario cliente);
        Task<Result<ETUsuario>> ModificarAsync(ETUsuario obDatos);
        Task<Result<bool>> EliminarAsync(ETUsuario obDatos);
        Task<Result<IEnumerable<ETUsuario>>> ObtenerAsync(ETUsuario obDatos);
        Task<Result<ETUsuario>> BuscarAsync(ETUsuario obDatos);
        Task<Result<IEnumerable<ETUsuario>>> ListarAsync();
        Task<Result<ETUsuario>> AutenticarAsync(string nombreUsuarioOEmail, string password);
        Task<Result<bool>> CambiarPasswordAsync(int usuarioId, string passwordActual, string passwordNueva);
    }
}
