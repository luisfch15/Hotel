using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.InterfazLN;
using Hotel.Utilitario;

namespace Hotel.API.Controllers
{
    /// <summary>
    /// Controlador REST para el catálogo de habitaciones y consultas de disponibilidad por fechas.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class HabitacioneController : ControllerBase
    {
        private readonly IHabitacioneLN _habitacioneLN;
        private readonly ILogger<HabitacioneController> _logger;

        public HabitacioneController(IHabitacioneLN habitacioneLN, ILogger<HabitacioneController> logger)
        {
            _habitacioneLN = habitacioneLN;
            _logger = logger;
        }

        [HttpGet("Listar")]
        public async Task<ActionResult<Result<IEnumerable<ETHabitacione>>>> Listar()
        {
            var resultado = await _habitacioneLN.ListarAsync();
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpGet("Buscar/{id:int}")]
        public async Task<ActionResult<Result<ETHabitacione>>> Buscar(int id)
        {
            var obDatos = new ETHabitacione { Id = id };
            var resultado = await _habitacioneLN.BuscarAsync(obDatos);
            if (resultado.Success)
                return resultado.Data == null ? NotFound(resultado) : Ok(resultado);

            return BadRequest(resultado);
        }

        [HttpPost("Obtener")]
        public async Task<ActionResult<Result<IEnumerable<ETHabitacione>>>> Obtener([FromBody] ETHabitacione obDatos)
        {
            var resultado = await _habitacioneLN.ObtenerAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpPost("Insertar")]
        public async Task<ActionResult<Result<ETHabitacione>>> Insertar([FromBody] ETHabitacione obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _habitacioneLN.InsertarAsync(obDatos);
            if (resultado.Success)
                return CreatedAtAction(nameof(Buscar), new { id = resultado.Data?.Id }, resultado);

            return BadRequest(resultado);
        }

        [HttpPut("Modificar")]
        public async Task<ActionResult<Result<ETHabitacione>>> Modificar([FromBody] ETHabitacione obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _habitacioneLN.ModificarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpDelete("Eliminar/{id:int}")]
        public async Task<ActionResult<Result<bool>>> Eliminar(int id)
        {
            var obDatos = new ETHabitacione { Id = id };
            var resultado = await _habitacioneLN.EliminarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        /// <summary>Consulta habitaciones activas disponibles en un rango de fechas sin traslapes.</summary>
        [HttpGet("Disponibles")]
        public async Task<ActionResult<Result<IEnumerable<ETHabitacione>>>> Disponibles(
            [FromQuery] DateTime fechaEntrada,
            [FromQuery] DateTime fechaSalida,
            [FromQuery] int cantidadHuespedes = 1,
            [FromQuery] int? tipoHabitacionId = null)
        {
            var resultado = await _habitacioneLN.ConsultarDisponiblesAsync(fechaEntrada, fechaSalida, cantidadHuespedes, tipoHabitacionId);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpGet("OrdenadasPorTarifaYCapacidad")]
        public async Task<ActionResult<Result<IEnumerable<ETHabitacione>>>> OrdenadasPorTarifaYCapacidad()
        {
            var resultado = await _habitacioneLN.OrdenarPorTarifaYCapacidadAsync();
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }
    }
}
