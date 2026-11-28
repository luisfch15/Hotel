using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.InterfazLN;
using Hotel.Utilitario;

namespace Hotel.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TemporadaController : ControllerBase
    {
        private readonly ITemporadaLN _temporadaLN;
        private readonly ILogger<TemporadaController> _logger;

        public TemporadaController(ITemporadaLN temporadaLN, ILogger<TemporadaController> logger)
        {
            _temporadaLN = temporadaLN;
            _logger = logger;
        }

        [HttpGet("Listar")]
        public async Task<ActionResult<Result<IEnumerable<ETTemporada>>>> Listar()
        {
            var resultado = await _temporadaLN.ListarAsync();
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpGet("Buscar/{id:int}")]
        public async Task<ActionResult<Result<ETTemporada>>> Buscar(int id)
        {
            var obDatos = new ETTemporada { Id = id };
            var resultado = await _temporadaLN.BuscarAsync(obDatos);
            if (resultado.Success)
                return resultado.Data == null ? NotFound(resultado) : Ok(resultado);

            return BadRequest(resultado);
        }

        [HttpPost("Obtener")]
        public async Task<ActionResult<Result<IEnumerable<ETTemporada>>>> Obtener([FromBody] ETTemporada obDatos)
        {
            var resultado = await _temporadaLN.ObtenerAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpPost("Insertar")]
        public async Task<ActionResult<Result<ETTemporada>>> Insertar([FromBody] ETTemporada obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _temporadaLN.InsertarAsync(obDatos);
            if (resultado.Success)
                return CreatedAtAction(nameof(Buscar), new { id = resultado.Data?.Id }, resultado);

            return BadRequest(resultado);
        }

        [HttpPut("Modificar")]
        public async Task<ActionResult<Result<ETTemporada>>> Modificar([FromBody] ETTemporada obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _temporadaLN.ModificarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpDelete("Eliminar/{id:int}")]
        public async Task<ActionResult<Result<bool>>> Eliminar(int id)
        {
            var obDatos = new ETTemporada { Id = id };
            var resultado = await _temporadaLN.EliminarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }
    }
}
