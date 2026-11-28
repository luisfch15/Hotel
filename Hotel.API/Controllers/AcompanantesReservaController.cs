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
    public class AcompanantesReservaController : ControllerBase
    {
        private readonly IAcompanantesReservaLN _acompanantesLN;
        private readonly ILogger<AcompanantesReservaController> _logger;

        public AcompanantesReservaController(IAcompanantesReservaLN acompanantesLN, ILogger<AcompanantesReservaController> logger)
        {
            _acompanantesLN = acompanantesLN;
            _logger = logger;
        }

        [HttpGet("Listar")]
        public async Task<ActionResult<Result<IEnumerable<ETAcompanantesReserva>>>> Listar()
        {
            var resultado = await _acompanantesLN.ListarAsync();
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpGet("Buscar/{id:int}")]
        public async Task<ActionResult<Result<ETAcompanantesReserva>>> Buscar(int id)
        {
            var obDatos = new ETAcompanantesReserva { Id = id };
            var resultado = await _acompanantesLN.BuscarAsync(obDatos);
            if (resultado.Success)
                return resultado.Data == null ? NotFound(resultado) : Ok(resultado);

            return BadRequest(resultado);
        }

        [HttpPost("Obtener")]
        public async Task<ActionResult<Result<IEnumerable<ETAcompanantesReserva>>>> Obtener([FromBody] ETAcompanantesReserva obDatos)
        {
            var resultado = await _acompanantesLN.ObtenerAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpPost("Insertar")]
        public async Task<ActionResult<Result<ETAcompanantesReserva>>> Insertar([FromBody] ETAcompanantesReserva obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _acompanantesLN.InsertarAsync(obDatos);
            if (resultado.Success)
                return CreatedAtAction(nameof(Buscar), new { id = resultado.Data?.Id }, resultado);

            return BadRequest(resultado);
        }

        [HttpPut("Modificar")]
        public async Task<ActionResult<Result<ETAcompanantesReserva>>> Modificar([FromBody] ETAcompanantesReserva obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _acompanantesLN.ModificarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpDelete("Eliminar/{id:int}")]
        public async Task<ActionResult<Result<bool>>> Eliminar(int id)
        {
            var obDatos = new ETAcompanantesReserva { Id = id };
            var resultado = await _acompanantesLN.EliminarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }
    }
}
