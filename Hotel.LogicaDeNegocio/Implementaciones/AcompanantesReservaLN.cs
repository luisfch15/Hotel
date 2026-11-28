using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.InterfazAD;
using Hotel.Dominio.InterfazLN;
using Hotel.Utilitario;

namespace Hotel.LogicaDeNegocio.Implementaciones
{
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
                var entidad = _mapper.Map<AcompanantesReserva>(obDatos);
                var resp = await _unidadDeTrabajo.TAcompanantesReserva.EliminarAsync(entidad);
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

        public async Task<Result<ETAcompanantesReserva>> InsertarAsync(ETAcompanantesReserva obDatos)
        {
            Result<ETAcompanantesReserva> resultado = new Result<ETAcompanantesReserva>();
            try
            {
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

        public async Task<Result<ETAcompanantesReserva>> ModificarAsync(ETAcompanantesReserva obDatos)
        {
            Result<ETAcompanantesReserva> resultado = new Result<ETAcompanantesReserva>();
            try
            {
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
