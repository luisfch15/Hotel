using AutoMapper;
using Microsoft.EntityFrameworkCore;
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
    /// <summary>
    /// Gestiona la lógica de negocio de los clientes del hotel, sus validaciones de identidad y restricciones de integridad.
    /// </summary>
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

        /// <summary>
        /// Normaliza y valida los datos obligatorios, tipo de documento, formato de correo, descuento y fecha de nacimiento del cliente.
        /// </summary>
        private static string? ValidarDatosCliente(ETCliente obDatos)
        {
            if (string.IsNullOrWhiteSpace(obDatos.NumeroDocumento) ||
                string.IsNullOrWhiteSpace(obDatos.Nombres) ||
                string.IsNullOrWhiteSpace(obDatos.Apellidos))
                return "La identificación, nombres y apellidos son obligatorios.";

            obDatos.TipoDocumento = string.IsNullOrWhiteSpace(obDatos.TipoDocumento) ? "Cédula" : obDatos.TipoDocumento.Trim();
            obDatos.NumeroDocumento = obDatos.NumeroDocumento.Trim();
            obDatos.Nombres = obDatos.Nombres.Trim();
            obDatos.Apellidos = obDatos.Apellidos.Trim();
            obDatos.Nacionalidad = string.IsNullOrWhiteSpace(obDatos.Nacionalidad) ? "Costarricense" : obDatos.Nacionalidad.Trim();
            obDatos.Email = (obDatos.Email ?? string.Empty).Trim();
            obDatos.Telefono = (obDatos.Telefono ?? string.Empty).Trim();
            obDatos.TelefonoEmergencia = string.IsNullOrWhiteSpace(obDatos.TelefonoEmergencia) ? null : obDatos.TelefonoEmergencia.Trim();
            obDatos.DireccionResidencia = string.IsNullOrWhiteSpace(obDatos.DireccionResidencia) ? null : obDatos.DireccionResidencia.Trim();
            obDatos.PreferenciasHabitacion = string.IsNullOrWhiteSpace(obDatos.PreferenciasHabitacion) ? null : obDatos.PreferenciasHabitacion.Trim();

            if (string.IsNullOrWhiteSpace(obDatos.Email) || !Regex.IsMatch(obDatos.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return "El formato del correo electrónico no es válido.";

            if (obDatos.TipoDocumento.Length > 20 || obDatos.NumeroDocumento.Length > 30)
                return "El tipo o número de documento excede el límite permitido (máx. 20 / 30 caracteres).";

            var tiposDocValidos = new[] { "Cédula", "Cedula", "Pasaporte", "DNI", "DIMEX", "Licencia" };
            if (!Array.Exists(tiposDocValidos, t => string.Equals(t, obDatos.TipoDocumento, StringComparison.OrdinalIgnoreCase)))
                return $"El tipo de documento '{obDatos.TipoDocumento}' no es válido. Valores permitidos: Cédula, Pasaporte, DNI, DIMEX o Licencia.";

            if (obDatos.Nombres.Length > 100 || obDatos.Apellidos.Length > 100)
                return "Nombres y apellidos no pueden exceder 100 caracteres.";

            if (obDatos.Nacionalidad.Length > 60 || obDatos.Email.Length > 150)
                return "La nacionalidad (máx. 60) o correo (máx. 150) exceden el límite permitido.";

            if (obDatos.Telefono.Length > 30 || (obDatos.TelefonoEmergencia != null && obDatos.TelefonoEmergencia.Length > 30))
                return "Los teléfonos no pueden exceder 30 caracteres.";

            if ((obDatos.DireccionResidencia != null && obDatos.DireccionResidencia.Length > 250) ||
                (obDatos.PreferenciasHabitacion != null && obDatos.PreferenciasHabitacion.Length > 250))
                return "La dirección o preferencias no pueden exceder 250 caracteres.";

            if (obDatos.PorcentajeDescuento < 0m || obDatos.PorcentajeDescuento > 100m)
                return "El porcentaje de descuento debe estar entre 0% y 100%.";

            if (obDatos.TotalFacturadoAcumulado < 0m)
                return "El total facturado acumulado no puede ser negativo.";

            if (obDatos.FechaNacimiento > DateOnly.FromDateTime(DateTime.Today))
                return "La fecha de nacimiento no puede ser futura.";

            return null;
        }

        /// <summary>
        /// Elimina un cliente únicamente si no tiene reservaciones, facturas ni cuenta de usuario vinculada.
        /// </summary>
        public async Task<Result<bool>> EliminarAsync(ETCliente obDatos)
        {
            Result<bool> resultado = new Result<bool>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<bool>.Fail("Debe indicar un identificador de cliente válido.");

                var existente = await _unidadDeTrabajo.TCliente.ObtenerEntidadAsync(c => c.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<bool>.Fail("El cliente no existe.");

                bool tieneReservas = await _unidadDeTrabajo.TReservacione.Consultar().AnyAsync(r => r.ClienteId == obDatos.Id);
                bool tieneFacturas = await _unidadDeTrabajo.TFactura.Consultar().AnyAsync(f => f.ClienteId == obDatos.Id);
                bool tieneUsuario = await _unidadDeTrabajo.TUsuario.Consultar().AnyAsync(u => u.ClienteId == obDatos.Id);

                if (tieneReservas || tieneFacturas || tieneUsuario)
                    return Result<bool>.Fail("No se puede eliminar este cliente porque tiene reservaciones, facturas o una cuenta de usuario asociada. Puedes desactivarlo.");

                var resp = await _unidadDeTrabajo.TCliente.EliminarAsync(existente.Data);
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

        /// <summary>
        /// Registra un cliente nuevo validando sus datos y evitando duplicados por documento o correo electrónico.
        /// </summary>
        public async Task<Result<ETCliente>> InsertarAsync(ETCliente obDatos)
        {
            Result<ETCliente> resultado = new Result<ETCliente>();
            try
            {
                var errorVal = ValidarDatosCliente(obDatos);
                if (errorVal != null)
                    return Result<ETCliente>.Fail(errorVal);

                bool duplicado = await _unidadDeTrabajo.TCliente.Consultar().AnyAsync(c =>
                    c.NumeroDocumento == obDatos.NumeroDocumento || c.Email == obDatos.Email);

                if (duplicado)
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

        /// <summary>
        /// Actualiza un cliente existente preservando su fecha de registro y validando unicidad de documento y correo.
        /// </summary>
        public async Task<Result<ETCliente>> ModificarAsync(ETCliente obDatos)
        {
            Result<ETCliente> resultado = new Result<ETCliente>();
            try
            {
                if (obDatos.Id <= 0)
                    return Result<ETCliente>.Fail("Debe indicar un identificador de cliente válido.");

                var errorVal = ValidarDatosCliente(obDatos);
                if (errorVal != null)
                    return Result<ETCliente>.Fail(errorVal);

                var existente = await _unidadDeTrabajo.TCliente.ObtenerEntidadAsync(c => c.Id == obDatos.Id);
                if (existente.Data == null)
                    return Result<ETCliente>.Fail("El cliente que intenta modificar no existe.");

                bool duplicado = await _unidadDeTrabajo.TCliente.Consultar().AnyAsync(c =>
                    c.Id != obDatos.Id && (c.NumeroDocumento == obDatos.NumeroDocumento || c.Email == obDatos.Email));

                if (duplicado)
                    return Result<ETCliente>.Fail("Otro cliente ya posee ese número de documento o correo electrónico.");

                if (obDatos.FechaRegistro == default)
                    obDatos.FechaRegistro = existente.Data.FechaRegistro;

                _unidadDeTrabajo.DiscardChanges();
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
