using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.InterfazAD;
using Hotel.Dominio.InterfazLN;
using Hotel.Utilitario;

namespace Hotel.LogicaDeNegocio.Implementaciones
{
    /// <summary>
    /// Gestiona la lógica de negocio de las categorías de platillos del restaurante.
    /// </summary>
    public class CategoriasPlatilloLN : BaseLN<CategoriasPlatilloLN>, ICategoriasPlatilloLN
    {
        public CategoriasPlatilloLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<CategoriasPlatilloLN> logger) : base(unidadDeTrabajo, mapper, logger)
        {
        }

        public async Task<Result<ETCategoriasPlatillo>> BuscarAsync(ETCategoriasPlatillo obDatos)
        {
            Result<ETCategoriasPlatillo> resultado = new Result<ETCategoriasPlatillo>();
            try
            {
                var resp = await _unidadDeTrabajo.TCategoriasPlatillo.ObtenerEntidadAsync(c => c.Id == obDatos.Id);
                if (!resp.Success) return Result<ETCategoriasPlatillo>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETCategoriasPlatillo>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al buscar categoría de platillo: {Mensaje}", ex.Message);
                resultado.Error = "Error al buscar categoría de platillo : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        private static string? ValidarDatosCategoria(ETCategoriasPlatillo obDatos)
        {
            if (string.IsNullOrWhiteSpace(obDatos.Nombre))
                return "El nombre de la categoría es obligatorio.";

            obDatos.Nombre = obDatos.Nombre.Trim();
            obDatos.Descripcion = string.IsNullOrWhiteSpace(obDatos.Descripcion) ? null : obDatos.Descripcion.Trim();

            if (obDatos.Nombre.Length > 60)
                return "El nombre de la categoría no puede exceder 60 caracteres.";

            if (obDatos.Descripcion != null && obDatos.Descripcion.Length > 250)
                return "La descripción de la categoría no puede exceder 250 caracteres.";

            return null;
        }

        /// <summary>
        /// Elimina una categoría siempre que no tenga platillos asociados.
        /// </summary>
        public async Task<Result<bool>> EliminarAsync(ETCategoriasPlatillo obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<bool>.Fail("Debe indicar un identificador de categoría válido.");

                var existente = await _unidadDeTrabajo.TCategoriasPlatillo.ObtenerEntidadAsync(c => c.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<bool>.Fail("La categoría de platillo no existe.");

                bool tienePlatillos = await _unidadDeTrabajo.TPlatillo.Consultar()
                    .AnyAsync(p => p.CategoriaId == obDatos.Id);
                if (tienePlatillos)
                    return Result<bool>.Fail("No se puede eliminar esta categoría porque tiene platillos asociados. Puedes desactivarla.");

                var resp = await _unidadDeTrabajo.TCategoriasPlatillo.EliminarAsync(existente.Data);
                if (!resp.Success) return Result<bool>.Fail(resp.Error);
                resultado.Data = resp.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar categoría de platillo: {Mensaje}", ex.Message);
                resultado.Error = "Error al eliminar categoría de platillo : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Crea una nueva categoría validando sus datos y la unicidad del nombre.
        /// </summary>
        public async Task<Result<ETCategoriasPlatillo>> InsertarAsync(ETCategoriasPlatillo obDatos)
        {
            Result<ETCategoriasPlatillo> resultado = new Result<ETCategoriasPlatillo>();
            try
            {
                var errorVal = ValidarDatosCategoria(obDatos);
                if (errorVal != null)
                    return Result<ETCategoriasPlatillo>.Fail(errorVal);

                bool dup = await _unidadDeTrabajo.TCategoriasPlatillo.Consultar()
                    .AnyAsync(c => c.Nombre == obDatos.Nombre);
                if (dup)
                    return Result<ETCategoriasPlatillo>.Fail($"Ya existe una categoría llamada '{obDatos.Nombre}'.");

                var entidad = _mapper.Map<CategoriasPlatillo>(obDatos);
                var resp = await _unidadDeTrabajo.TCategoriasPlatillo.InsertarAsync(entidad);
                if (!resp.Success) return Result<ETCategoriasPlatillo>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETCategoriasPlatillo>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al insertar categoría de platillo: {Mensaje}", ex.Message);
                resultado.Error = "Error al insertar categoría de platillo : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETCategoriasPlatillo>>> ListarAsync()
        {
            Result<IEnumerable<ETCategoriasPlatillo>> resultado = new Result<IEnumerable<ETCategoriasPlatillo>>();
            try
            {
                var resp = await _unidadDeTrabajo.TCategoriasPlatillo.ListarAsync();
                if (!resp.Success) return Result<IEnumerable<ETCategoriasPlatillo>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETCategoriasPlatillo>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al listar categorías de platillo: {Mensaje}", ex.Message);
                resultado.Error = "Error al listar categorías de platillo : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Actualiza una categoría verificando su existencia y que el nombre no se repita en otro registro.
        /// </summary>
        public async Task<Result<ETCategoriasPlatillo>> ModificarAsync(ETCategoriasPlatillo obDatos)
        {
            Result<ETCategoriasPlatillo> resultado = new Result<ETCategoriasPlatillo>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<ETCategoriasPlatillo>.Fail("Debe indicar un identificador de categoría válido.");

                var errorVal = ValidarDatosCategoria(obDatos);
                if (errorVal != null)
                    return Result<ETCategoriasPlatillo>.Fail(errorVal);

                var existente = await _unidadDeTrabajo.TCategoriasPlatillo.ObtenerEntidadAsync(c => c.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<ETCategoriasPlatillo>.Fail("La categoría que intenta modificar no existe.");

                bool dup = await _unidadDeTrabajo.TCategoriasPlatillo.Consultar()
                    .AnyAsync(c => c.Id != obDatos.Id && c.Nombre == obDatos.Nombre);
                if (dup)
                    return Result<ETCategoriasPlatillo>.Fail($"Ya existe otra categoría llamada '{obDatos.Nombre}'.");

                _unidadDeTrabajo.DiscardChanges();
                var entidad = _mapper.Map<CategoriasPlatillo>(obDatos);
                var resp = await _unidadDeTrabajo.TCategoriasPlatillo.ModificarAsync(entidad);
                if (!resp.Success) return Result<ETCategoriasPlatillo>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETCategoriasPlatillo>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al modificar categoría de platillo: {Mensaje}", ex.Message);
                resultado.Error = "Error al modificar categoría de platillo : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETCategoriasPlatillo>>> ObtenerAsync(ETCategoriasPlatillo obDatos)
        {
            Result<IEnumerable<ETCategoriasPlatillo>> resultado = new Result<IEnumerable<ETCategoriasPlatillo>>();
            try
            {
                var resp = await _unidadDeTrabajo.TCategoriasPlatillo.BuscarAsync(c =>
                    (obDatos.Id == 0 || c.Id == obDatos.Id) &&
                    (string.IsNullOrEmpty(obDatos.Nombre) || c.Nombre.Contains(obDatos.Nombre)) &&
                    (string.IsNullOrEmpty(obDatos.Descripcion) || (c.Descripcion != null && c.Descripcion.Contains(obDatos.Descripcion)))
                );
                if (!resp.Success) return Result<IEnumerable<ETCategoriasPlatillo>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETCategoriasPlatillo>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener categorías de platillo: {Mensaje}", ex.Message);
                resultado.Error = "Error al obtener categorías de platillo : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }
    }
}
