using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Hotel.Dominio.DTO;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.InterfazLN;
using Hotel.Utilitario;

namespace Hotel.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PagoController : ControllerBase
    {
        private readonly IPagoLN _pagoLN;
        private readonly ILogger<PagoController> _logger;

        public PagoController(IPagoLN pagoLN, ILogger<PagoController> logger)
        {
            _pagoLN = pagoLN;
            _logger = logger;
        }

        [HttpGet("Listar")]
        public async Task<ActionResult<Result<IEnumerable<ETPago>>>> Listar()
        {
            var resultado = await _pagoLN.ListarAsync();
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpGet("Buscar/{id:int}")]
        public async Task<ActionResult<Result<ETPago>>> Buscar(int id)
        {
            var obDatos = new ETPago { Id = id };
            var resultado = await _pagoLN.BuscarAsync(obDatos);
            if (resultado.Success)
                return resultado.Data == null ? NotFound(resultado) : Ok(resultado);

            return BadRequest(resultado);
        }

        [HttpPost("Obtener")]
        public async Task<ActionResult<Result<IEnumerable<ETPago>>>> Obtener([FromBody] ETPago obDatos)
        {
            var resultado = await _pagoLN.ObtenerAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpPost("Insertar")]
        public async Task<ActionResult<Result<ETPago>>> Insertar([FromBody] ETPago obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _pagoLN.InsertarAsync(obDatos);
            if (resultado.Success)
                return CreatedAtAction(nameof(Buscar), new { id = resultado.Data?.Id }, resultado);

            return BadRequest(resultado);
        }

        [HttpPut("Modificar")]
        public async Task<ActionResult<Result<ETPago>>> Modificar([FromBody] ETPago obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _pagoLN.ModificarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpDelete("Eliminar/{id:int}")]
        public async Task<ActionResult<Result<bool>>> Eliminar(int id)
        {
            var obDatos = new ETPago { Id = id };
            var resultado = await _pagoLN.EliminarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpGet("IngresosPorPeriodo")]
        public async Task<ActionResult<Result<IEnumerable<IngresoPeriodoDTO>>>> IngresosPorPeriodo(
            [FromQuery] DateTime? fechaInicio = null,
            [FromQuery] DateTime? fechaFin = null)
        {
            var resultado = await _pagoLN.IngresosPorPeriodoAsync(fechaInicio, fechaFin);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }
    }
}
