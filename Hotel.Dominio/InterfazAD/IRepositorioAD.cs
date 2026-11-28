using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Hotel.Utilitario;

namespace Hotel.Dominio.InterfazAD
{
    public interface IRepositorioAD<TEntity> where TEntity : class
    {
        Task<Result<TEntity>> InsertarAsync(TEntity objEntidad);

        Task<Result<TEntity>> ModificarAsync(TEntity objEntidad);

        Task<Result<bool>> EliminarAsync(TEntity objEntidad);

        Task<Result<IEnumerable<TEntity>>> ListarAsync(List<string>? objIncludes = null);

        Task<Result<IEnumerable<TEntity>>> BuscarAsync(Expression<Func<TEntity, bool>> objPredicado, List<string>? objIncludes = null);

        Task<Result<TEntity>> ObtenerEntidadAsync(Expression<Func<TEntity, bool>> objPredicado, List<string>? objIncludes = null);

        Task<Result<int?>> ContarAsync(Expression<Func<TEntity, bool>> objPredicado, List<string>? objIncludes = null);

        IQueryable<TEntity> Consultar(List<string>? objIncludes = null);
    }
}
