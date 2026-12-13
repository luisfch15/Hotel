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
    /// Gestiona los tipos de habitación, sus tarifas base por noche, recargos y capacidades de alojamiento.
    /// </summary>
    public class TiposHabitacionLN : BaseLN<TiposHabitacionLN>, ITiposHabitacionLN
    {
        public TiposHabitacionLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<TiposHabitacionLN> logger) : base(unidadDeTrabajo, mapper, logger)
        {
        }

        public async Task<Result<ETTiposHabitacion>> BuscarAsync(ETTiposHabitacion obDatos)
        {
            Result<ETTiposHabitacion> resultado = new Result<ETTiposHabitacion>();
            try
            {
                var resp = await _unidadDeTrabajo.TTiposHabitacion.ObtenerEntidadAsync(t => t.Id == obDatos.Id);
                if (!resp.Success) return Result<ETTiposHabitacion>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETTiposHabitacion>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al buscar tipo de habitación: {Mensaje}", ex.Message);
                resultado.Error = "Error al buscar tipo de habitación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        private static string? ValidarDatosTipo(ETTiposHabitacion obDatos)
        {
            if (string.IsNullOrWhiteSpace(obDatos.Nombre))
                return "El nombre del tipo de habitación es obligatorio.";

            obDatos.Nombre = obDatos.Nombre.Trim();
            obDatos.Descripcion = string.IsNullOrWhiteSpace(obDatos.Descripcion) ? null : obDatos.Descripcion.Trim();

            if (obDatos.Nombre.Length > 60)
                return "El nombre del tipo de habitación no puede exceder 60 caracteres.";

            if (obDatos.Descripcion != null && obDatos.Descripcion.Length > 300)
                return "La descripción no puede exceder 300 caracteres.";

            if (obDatos.PrecioBasePorNoche <= 0m)
                return "El precio base por noche debe ser mayor a cero.";

            if (obDatos.RecargoPersonaExtra < 0m)
                return "El recargo por persona extra no puede ser negativo.";

            if (obDatos.CapacidadAdultos <= 0)
                return "La capacidad de adultos debe ser mayor a cero.";

            if (obDatos.CapacidadNinos < 0)
                return "La capacidad de niños no puede ser negativa.";

            return null;
        }

        /// <summary>
        /// Elimina un tipo de habitación siempre que no existan habitaciones asociadas a él.
        /// </summary>
        public async Task<Result<bool>> EliminarAsync(ETTiposHabitacion obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<bool>.Fail("Debe indicar un identificador de tipo de habitación válido.");

                var existente = await _unidadDeTrabajo.TTiposHabitacion.ObtenerEntidadAsync(t => t.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<bool>.Fail("El tipo de habitación no existe.");

                bool tieneHabitaciones = await _unidadDeTrabajo.THabitacione.Consultar()
                    .AnyAsync(h => h.TipoHabitacionId == obDatos.Id);
                if (tieneHabitaciones)
                    return Result<bool>.Fail("No se puede eliminar este tipo de habitación porque tiene habitaciones asociadas. Puedes desactivarlo.");

                var resp = await _unidadDeTrabajo.TTiposHabitacion.EliminarAsync(existente.Data);
                if (!resp.Success) return Result<bool>.Fail(resp.Error);
                resultado.Data = resp.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar tipo de habitación: {Mensaje}", ex.Message);
                resultado.Error = "Error al eliminar tipo de habitación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Crea un tipo de habitación validando tarifas, capacidades y unicidad del nombre.
        /// </summary>
        public async Task<Result<ETTiposHabitacion>> InsertarAsync(ETTiposHabitacion obDatos)
        {
            Result<ETTiposHabitacion> resultado = new Result<ETTiposHabitacion>();
            try
            {
                var errorVal = ValidarDatosTipo(obDatos);
                if (errorVal != null)
                    return Result<ETTiposHabitacion>.Fail(errorVal);

                bool dup = await _unidadDeTrabajo.TTiposHabitacion.Consultar()
                    .AnyAsync(t => t.Nombre == obDatos.Nombre);
                if (dup)
                    return Result<ETTiposHabitacion>.Fail($"Ya existe un tipo de habitación llamado '{obDatos.Nombre}'.");

                var entidad = _mapper.Map<TiposHabitacion>(obDatos);
                var resp = await _unidadDeTrabajo.TTiposHabitacion.InsertarAsync(entidad);
                if (!resp.Success) return Result<ETTiposHabitacion>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETTiposHabitacion>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al insertar tipo de habitación: {Mensaje}", ex.Message);
                resultado.Error = "Error al insertar tipo de habitación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETTiposHabitacion>>> ListarAsync()
        {
            Result<IEnumerable<ETTiposHabitacion>> resultado = new Result<IEnumerable<ETTiposHabitacion>>();
            try
            {
                var resp = await _unidadDeTrabajo.TTiposHabitacion.ListarAsync();
                if (!resp.Success) return Result<IEnumerable<ETTiposHabitacion>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETTiposHabitacion>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al listar tipos de habitación: {Mensaje}", ex.Message);
                resultado.Error = "Error al listar tipos de habitación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Modifica un tipo de habitación verificando validez de tarifas, capacidades y que el nombre no se duplique.
        /// </summary>
        public async Task<Result<ETTiposHabitacion>> ModificarAsync(ETTiposHabitacion obDatos)
        {
            Result<ETTiposHabitacion> resultado = new Result<ETTiposHabitacion>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<ETTiposHabitacion>.Fail("Debe indicar un identificador de tipo de habitación válido.");

                var errorVal = ValidarDatosTipo(obDatos);
                if (errorVal != null)
                    return Result<ETTiposHabitacion>.Fail(errorVal);

                var existente = await _unidadDeTrabajo.TTiposHabitacion.ObtenerEntidadAsync(t => t.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<ETTiposHabitacion>.Fail("El tipo de habitación que intenta modificar no existe.");

                bool dup = await _unidadDeTrabajo.TTiposHabitacion.Consultar()
                    .AnyAsync(t => t.Id != obDatos.Id && t.Nombre == obDatos.Nombre);
                if (dup)
                    return Result<ETTiposHabitacion>.Fail($"Ya existe otro tipo de habitación llamado '{obDatos.Nombre}'.");

                _unidadDeTrabajo.DiscardChanges();
                var entidad = _mapper.Map<TiposHabitacion>(obDatos);
                var resp = await _unidadDeTrabajo.TTiposHabitacion.ModificarAsync(entidad);
                if (!resp.Success) return Result<ETTiposHabitacion>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETTiposHabitacion>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al modificar tipo de habitación: {Mensaje}", ex.Message);
                resultado.Error = "Error al modificar tipo de habitación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETTiposHabitacion>>> ObtenerAsync(ETTiposHabitacion obDatos)
        {
            Result<IEnumerable<ETTiposHabitacion>> resultado = new Result<IEnumerable<ETTiposHabitacion>>();
            try
            {
                var resp = await _unidadDeTrabajo.TTiposHabitacion.BuscarAsync(t =>
                    (obDatos.Id == 0 || t.Id == obDatos.Id) &&
                    (string.IsNullOrEmpty(obDatos.Nombre) || t.Nombre.Contains(obDatos.Nombre))
                );
                if (!resp.Success) return Result<IEnumerable<ETTiposHabitacion>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETTiposHabitacion>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener tipos de habitación: {Mensaje}", ex.Message);
                resultado.Error = "Error al obtener tipos de habitación : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }
    }
}
