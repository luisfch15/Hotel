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
    /// Gestiona la lógica de negocio de los acompañantes asociados a una reservación.
    /// </summary>
    public class AcompanantesReservaLN : BaseLN<AcompanantesReservaLN>, IAcompanantesReservaLN
    {
        public AcompanantesReservaLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<AcompanantesReservaLN> logger) : base(unidadDeTrabajo, mapper, logger)
        {
        }

        public async Task<Result<ETAcompanantesReserva>> BuscarAsync(ETAcompanantesReserva obDatos)
        {
            Result<ETAcompanantesReserva> resultado = new Result<ETAcompanantesReserva>();
            try
            {
                var resp = await _unidadDeTrabajo.TAcompanantesReserva.ObtenerEntidadAsync(a => a.Id == obDatos.Id);
                if (!resp.Success) return Result<ETAcompanantesReserva>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETAcompanantesReserva>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al buscar acompañante: {Mensaje}", ex.Message);
                resultado.Error = "Error al buscar acompañante : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<bool>> EliminarAsync(ETAcompanantesReserva obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<bool>.Fail("Debe indicar un identificador de acompañante válido.");

                var existente = await _unidadDeTrabajo.TAcompanantesReserva.ObtenerEntidadAsync(a => a.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<bool>.Fail("El acompañante no existe.");

                var resp = await _unidadDeTrabajo.TAcompanantesReserva.EliminarAsync(existente.Data);
                if (!resp.Success) return Result<bool>.Fail(resp.Error);
                resultado.Data = resp.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar acompañante: {Mensaje}", ex.Message);
                resultado.Error = "Error al eliminar acompañante : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Registra un acompañante validando campos obligatorios, estado vigente de la reservación y documento único por reservación.
        /// </summary>
        public async Task<Result<ETAcompanantesReserva>> InsertarAsync(ETAcompanantesReserva obDatos)
        {
            Result<ETAcompanantesReserva> resultado = new Result<ETAcompanantesReserva>();
            try
            {
                if (obDatos.ReservacionId <= 0)
                    return Result<ETAcompanantesReserva>.Fail("Debe indicar una reservación válida.");

                if (string.IsNullOrWhiteSpace(obDatos.TipoDocumento) ||
                    string.IsNullOrWhiteSpace(obDatos.NumeroDocumento) ||
                    string.IsNullOrWhiteSpace(obDatos.Nombres) ||
                    string.IsNullOrWhiteSpace(obDatos.Apellidos))
                {
                    return Result<ETAcompanantesReserva>.Fail("Tipo de documento, número de documento, nombres y apellidos son obligatorios.");
                }

                obDatos.TipoDocumento = obDatos.TipoDocumento.Trim();
                obDatos.NumeroDocumento = obDatos.NumeroDocumento.Trim();
                obDatos.Nombres = obDatos.Nombres.Trim();
                obDatos.Apellidos = obDatos.Apellidos.Trim();

                if (obDatos.TipoDocumento.Length > 20 || obDatos.NumeroDocumento.Length > 30 ||
                    obDatos.Nombres.Length > 100 || obDatos.Apellidos.Length > 100)
                {
                    return Result<ETAcompanantesReserva>.Fail("Uno o más campos del acompañante exceden la longitud máxima permitida.");
                }

                var resResp = await _unidadDeTrabajo.TReservacione.ObtenerEntidadAsync(r => r.Id == obDatos.ReservacionId);
                if (resResp.Data == null)
                    return Result<ETAcompanantesReserva>.Fail("La reservación asociada no existe.");

                if (string.Equals(resResp.Data.Estado, "Cancelada", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(resResp.Data.Estado, "Completada", StringComparison.OrdinalIgnoreCase))
                {
                    return Result<ETAcompanantesReserva>.Fail($"No se pueden agregar acompañantes a una reservación en estado '{resResp.Data.Estado}'.");
                }

                bool docDup = await _unidadDeTrabajo.TAcompanantesReserva.Consultar()
                    .AnyAsync(a => a.ReservacionId == obDatos.ReservacionId && a.NumeroDocumento == obDatos.NumeroDocumento);
                if (docDup)
                    return Result<ETAcompanantesReserva>.Fail($"Ya existe un acompañante con documento '{obDatos.NumeroDocumento}' en esta reservación.");

                var entidad = _mapper.Map<AcompanantesReserva>(obDatos);
                var resp = await _unidadDeTrabajo.TAcompanantesReserva.InsertarAsync(entidad);
                if (!resp.Success) return Result<ETAcompanantesReserva>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETAcompanantesReserva>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al insertar acompañante: {Mensaje}", ex.Message);
                resultado.Error = "Error al insertar acompañante : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETAcompanantesReserva>>> ListarAsync()
        {
            Result<IEnumerable<ETAcompanantesReserva>> resultado = new Result<IEnumerable<ETAcompanantesReserva>>();
            try
            {
                var resp = await _unidadDeTrabajo.TAcompanantesReserva.ListarAsync();
                if (!resp.Success) return Result<IEnumerable<ETAcompanantesReserva>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETAcompanantesReserva>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al listar acompañantes: {Mensaje}", ex.Message);
                resultado.Error = "Error al listar acompañantes : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        /// <summary>
        /// Modifica los datos de un acompañante verificando que el número de documento no se duplique en la misma reservación.
        /// </summary>
        public async Task<Result<ETAcompanantesReserva>> ModificarAsync(ETAcompanantesReserva obDatos)
        {
            Result<ETAcompanantesReserva> resultado = new Result<ETAcompanantesReserva>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<ETAcompanantesReserva>.Fail("Debe indicar un identificador de acompañante válido.");

                var existente = await _unidadDeTrabajo.TAcompanantesReserva.ObtenerEntidadAsync(a => a.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<ETAcompanantesReserva>.Fail("El acompañante que intenta modificar no existe.");

                if (string.IsNullOrWhiteSpace(obDatos.TipoDocumento) ||
                    string.IsNullOrWhiteSpace(obDatos.NumeroDocumento) ||
                    string.IsNullOrWhiteSpace(obDatos.Nombres) ||
                    string.IsNullOrWhiteSpace(obDatos.Apellidos))
                {
                    return Result<ETAcompanantesReserva>.Fail("Tipo de documento, número de documento, nombres y apellidos son obligatorios.");
                }

                obDatos.TipoDocumento = obDatos.TipoDocumento.Trim();
                obDatos.NumeroDocumento = obDatos.NumeroDocumento.Trim();
                obDatos.Nombres = obDatos.Nombres.Trim();
                obDatos.Apellidos = obDatos.Apellidos.Trim();

                if (obDatos.TipoDocumento.Length > 20 || obDatos.NumeroDocumento.Length > 30 ||
                    obDatos.Nombres.Length > 100 || obDatos.Apellidos.Length > 100)
                {
                    return Result<ETAcompanantesReserva>.Fail("Uno o más campos del acompañante exceden la longitud máxima permitida.");
                }

                bool docDup = await _unidadDeTrabajo.TAcompanantesReserva.Consultar()
                    .AnyAsync(a => a.Id != obDatos.Id && a.ReservacionId == obDatos.ReservacionId && a.NumeroDocumento == obDatos.NumeroDocumento);
                if (docDup)
                    return Result<ETAcompanantesReserva>.Fail($"Ya existe otro acompañante con documento '{obDatos.NumeroDocumento}' en esta reservación.");

                _unidadDeTrabajo.DiscardChanges();
                var entidad = _mapper.Map<AcompanantesReserva>(obDatos);
                var resp = await _unidadDeTrabajo.TAcompanantesReserva.ModificarAsync(entidad);
                if (!resp.Success) return Result<ETAcompanantesReserva>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETAcompanantesReserva>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al modificar acompañante: {Mensaje}", ex.Message);
                resultado.Error = "Error al modificar acompañante : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETAcompanantesReserva>>> ObtenerAsync(ETAcompanantesReserva obDatos)
        {
            Result<IEnumerable<ETAcompanantesReserva>> resultado = new Result<IEnumerable<ETAcompanantesReserva>>();
            try
            {
                var resp = await _unidadDeTrabajo.TAcompanantesReserva.BuscarAsync(a =>
                    (obDatos.Id == 0 || a.Id == obDatos.Id) &&
                    (obDatos.ReservacionId == 0 || a.ReservacionId == obDatos.ReservacionId) &&
                    (string.IsNullOrEmpty(obDatos.NumeroDocumento) || a.NumeroDocumento.Contains(obDatos.NumeroDocumento)) &&
                    (string.IsNullOrEmpty(obDatos.Nombres) || a.Nombres.Contains(obDatos.Nombres))
                );
                if (!resp.Success) return Result<IEnumerable<ETAcompanantesReserva>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETAcompanantesReserva>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener acompañantes: {Mensaje}", ex.Message);
                resultado.Error = "Error al obtener acompañantes : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }
    }
}
