using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Hotel.Dominio.InterfazAD;
using Hotel.Utilitario;

namespace Hotel.AccesoDatos.Implementaciones
{
    /// <summary>
    /// Repositorio genérico de Entity Framework Core para operaciones CRUD y consultas sobre cualquier entidad.
    /// </summary>
    public class RepositorioAD<TEntity> : IRepositorioAD<TEntity> where TEntity : class
    {
        #region Atributos y Variables

        protected readonly DbContext _context;

        public RepositorioAD(DbContext context)
        {
            this._context = context;
        }

        #endregion

        #region Método y Funciones

        public async Task<Result<TEntity>> InsertarAsync(TEntity objEntidad)
        {
            Result<TEntity> objRespuesta = new Result<TEntity>();
            try
            {
                await _context.Set<TEntity>().AddAsync(objEntidad);
                await _context.SaveChangesAsync();
                objRespuesta.Data = objEntidad;
            }
            catch (Exception ex)
            {
                objRespuesta.Success = false;
                objRespuesta.Error = ex.InnerException?.Message ?? ex.Message;
                objRespuesta.Data = null;
            }
            return objRespuesta;
        }

        public async Task<Result<TEntity>> ModificarAsync(TEntity objEntidad)
        {
            Result<TEntity> objRespuesta = new Result<TEntity>();
            try
            {
                _context.Set<TEntity>().Update(objEntidad);
                await _context.SaveChangesAsync();
                objRespuesta.Data = objEntidad;
            }
            catch (Exception ex)
            {
                objRespuesta.Success = false;
                objRespuesta.Error = ex.InnerException?.Message ?? ex.Message;
                objRespuesta.Data = null;
            }
            return objRespuesta;
        }

        public async Task<Result<bool>> EliminarAsync(TEntity objEntidad)
        {
            Result<bool> objRespuesta = new Result<bool>();
            try
            {
                _context.Entry(objEntidad).State = EntityState.Deleted;
                await _context.SaveChangesAsync();
                objRespuesta.Data = true;
            }
            catch (Exception ex)
            {
                objRespuesta.Success = false;
                objRespuesta.Error = ex.InnerException?.Message ?? ex.Message;
                objRespuesta.Data = false;
            }
            return objRespuesta;
        }

        public async Task<Result<IEnumerable<TEntity>>> ListarAsync(List<string>? objIncludes = null)
        {
            Result<IEnumerable<TEntity>> objRespuesta = new Result<IEnumerable<TEntity>>();
            try
            {
                IQueryable<TEntity> objPreconsulta = _context.Set<TEntity>();

                if (objIncludes != null)
                {
                    objIncludes.ForEach(x => objPreconsulta = objPreconsulta.Include(x));
                }

                objRespuesta.Data = await objPreconsulta.ToListAsync();
            }
            catch (Exception ex)
            {
                objRespuesta.Success = false;
                objRespuesta.Error = ex.Message;
                objRespuesta.Data = null;
            }
            return objRespuesta;
        }

        public async Task<Result<IEnumerable<TEntity>>> BuscarAsync(Expression<Func<TEntity, bool>> objPredicado, List<string>? objIncludes = null)
        {
            Result<IEnumerable<TEntity>> objRespuesta = new Result<IEnumerable<TEntity>>();
            try
            {
                IQueryable<TEntity> objPreconsulta = _context.Set<TEntity>();

                if (objIncludes != null)
                {
                    objIncludes.ForEach(x => objPreconsulta = objPreconsulta.Include(x));
                }

                objRespuesta.Data = await objPreconsulta.Where(objPredicado).ToListAsync();
            }
            catch (Exception ex)
            {
                objRespuesta.Success = false;
                objRespuesta.Error = ex.Message;
                objRespuesta.Data = null;
            }
            return objRespuesta;
        }

        public async Task<Result<TEntity>> ObtenerEntidadAsync(Expression<Func<TEntity, bool>> objPredicado, List<string>? objIncludes = null)
        {
            Result<TEntity> objRespuesta = new Result<TEntity>();
            try
            {
                IQueryable<TEntity> objPreconsulta = _context.Set<TEntity>();

                if (objIncludes != null)
                {
                    objIncludes.ForEach(x => objPreconsulta = objPreconsulta.Include(x));
                }

                objRespuesta.Data = await objPreconsulta.Where(objPredicado).FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                objRespuesta.Success = false;
                objRespuesta.Error = ex.Message;
                objRespuesta.Data = null;
            }
            return objRespuesta;
        }

        public async Task<Result<int?>> ContarAsync(Expression<Func<TEntity, bool>> objPredicado, List<string>? objIncludes = null)
        {
            Result<int?> objRespuesta = new Result<int?>();
            try
            {
                IQueryable<TEntity> objPreconsulta = _context.Set<TEntity>();

                if (objIncludes != null)
                {
                    objIncludes.ForEach(x => objPreconsulta = objPreconsulta.Include(x));
                }

                objRespuesta.Data = await objPreconsulta.Where(objPredicado).CountAsync();
            }
            catch (Exception ex)
            {
                objRespuesta.Success = false;
                objRespuesta.Error = ex.Message;
                objRespuesta.Data = null;
            }
            return objRespuesta;
        }

        public IQueryable<TEntity> Consultar(List<string>? objIncludes = null)
        {
            IQueryable<TEntity> objPreconsulta = _context.Set<TEntity>().AsNoTracking();

            if (objIncludes != null)
            {
                objIncludes.ForEach(x => objPreconsulta = objPreconsulta.Include(x));
            }

            return objPreconsulta;
        }

        #endregion
    }
}
