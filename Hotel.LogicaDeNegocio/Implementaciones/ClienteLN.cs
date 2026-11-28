using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.InterfazAD;
using Hotel.Dominio.InterfazLN;
using Hotel.Utilitario;

namespace Hotel.LogicaDeNegocio.Implementaciones
{
    public class ClienteLN : BaseLN<ClienteLN>, IClienteLN
    {
        public ClienteLN(
            IUnidadTrabajoEF unidadDeTrabajo,
            IMapper mapper,
            ILogger<ClienteLN> logger) : base(unidadDeTrabajo, mapper, logger)
        {
        }

        public async Task<Result<ETCliente>> BuscarAsync(ETCliente obDatos)
        {
            Result<ETCliente> resultado = new Result<ETCliente>();
            try
            {
                var resp = await _unidadDeTrabajo.TCliente.ObtenerEntidadAsync(c => c.Id == obDatos.Id);
                if (!resp.Success) return Result<ETCliente>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETCliente>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al buscar cliente: {Mensaje}", ex.Message);
                resultado.Error = "Error al buscar cliente : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<bool>> EliminarAsync(ETCliente obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                var entidad = _mapper.Map<Cliente>(obDatos);
                var resp = await _unidadDeTrabajo.TCliente.EliminarAsync(entidad);
                if (!resp.Success) return Result<bool>.Fail(resp.Error);
                resultado.Data = resp.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al eliminar cliente: {Mensaje}", ex.Message);
                resultado.Error = "Error al eliminar cliente : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<ETCliente>> InsertarAsync(ETCliente obDatos)
        {
            Result<ETCliente> resultado = new Result<ETCliente>();
            try
            {
                if (string.IsNullOrWhiteSpace(obDatos.NumeroDocumento) || string.IsNullOrWhiteSpace(obDatos.Nombres) || string.IsNullOrWhiteSpace(obDatos.Apellidos))
                    return Result<ETCliente>.Fail("La identificación, nombres y apellidos son obligatorios.");

                if (string.IsNullOrWhiteSpace(obDatos.Email) || !Regex.IsMatch(obDatos.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    return Result<ETCliente>.Fail("El formato del correo electrónico no es válido.");

                var duplicado = await _unidadDeTrabajo.TCliente.ObtenerEntidadAsync(c =>
                    c.NumeroDocumento == obDatos.NumeroDocumento || c.Email == obDatos.Email);

                if (duplicado.Data != null)
                    return Result<ETCliente>.Fail("Ya existe un cliente registrado con ese número de documento o correo electrónico.");

                if (obDatos.FechaRegistro == default)
                    obDatos.FechaRegistro = DateTime.Now;

                var entidad = _mapper.Map<Cliente>(obDatos);
                var resp = await _unidadDeTrabajo.TCliente.InsertarAsync(entidad);
                if (!resp.Success) return Result<ETCliente>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETCliente>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al insertar cliente: {Mensaje}", ex.Message);
                resultado.Error = "Error al insertar cliente : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETCliente>>> ListarAsync()
        {
            Result<IEnumerable<ETCliente>> resultado = new Result<IEnumerable<ETCliente>>();
            try
            {
                var resp = await _unidadDeTrabajo.TCliente.ListarAsync();
                if (!resp.Success) return Result<IEnumerable<ETCliente>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETCliente>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al listar clientes: {Mensaje}", ex.Message);
                resultado.Error = "Error al listar clientes : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<ETCliente>> ModificarAsync(ETCliente obDatos)
        {
            Result<ETCliente> resultado = new Result<ETCliente>();
            try
            {
                if (!string.IsNullOrWhiteSpace(obDatos.Email) && !Regex.IsMatch(obDatos.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    return Result<ETCliente>.Fail("El formato del correo electrónico no es válido.");

                var duplicado = await _unidadDeTrabajo.TCliente.ObtenerEntidadAsync(c =>
                    c.Id != obDatos.Id && (c.NumeroDocumento == obDatos.NumeroDocumento || c.Email == obDatos.Email));

                if (duplicado.Data != null)
                    return Result<ETCliente>.Fail("Otro cliente ya posee ese número de documento o correo electrónico.");

                var entidad = _mapper.Map<Cliente>(obDatos);
                var resp = await _unidadDeTrabajo.TCliente.ModificarAsync(entidad);
                if (!resp.Success) return Result<ETCliente>.Fail(resp.Error);
                resultado.Data = _mapper.Map<ETCliente>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al modificar cliente: {Mensaje}", ex.Message);
                resultado.Error = "Error al modificar cliente : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }

        public async Task<Result<IEnumerable<ETCliente>>> ObtenerAsync(ETCliente obDatos)
        {
            Result<IEnumerable<ETCliente>> resultado = new Result<IEnumerable<ETCliente>>();
            try
            {
                var resp = await _unidadDeTrabajo.TCliente.BuscarAsync(c =>
                    (obDatos.Id == 0 || c.Id == obDatos.Id) &&
                    (string.IsNullOrEmpty(obDatos.NumeroDocumento) || c.NumeroDocumento.Contains(obDatos.NumeroDocumento)) &&
                    (string.IsNullOrEmpty(obDatos.Nombres) || c.Nombres.Contains(obDatos.Nombres) || c.Apellidos.Contains(obDatos.Nombres)) &&
                    (string.IsNullOrEmpty(obDatos.Apellidos) || c.Apellidos.Contains(obDatos.Apellidos)) &&
                    (string.IsNullOrEmpty(obDatos.Email) || c.Email.Contains(obDatos.Email))
                );
                if (!resp.Success) return Result<IEnumerable<ETCliente>>.Fail(resp.Error);
                resultado.Data = _mapper.Map<IEnumerable<ETCliente>>(resp.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener clientes: {Mensaje}", ex.Message);
                resultado.Error = "Error al obtener clientes : " + ex.Message;
                resultado.Success = false;
            }
            return resultado;
        }
    }
}
