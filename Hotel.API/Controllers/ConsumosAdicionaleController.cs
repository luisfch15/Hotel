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
    public class ConsumosAdicionaleController : ControllerBase
    {
        private readonly IConsumosAdicionaleLN _consumosLN;
        private readonly ILogger<ConsumosAdicionaleController> _logger;

        public ConsumosAdicionaleController(IConsumosAdicionaleLN consumosLN, ILogger<ConsumosAdicionaleController> logger)
        {
            _consumosLN = consumosLN;
            _logger = logger;
        }

        [HttpGet("Listar")]
        public async Task<ActionResult<Result<IEnumerable<ETConsumosAdicionale>>>> Listar()
        {
            var resultado = await _consumosLN.ListarAsync();
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpGet("Buscar/{id:int}")]
        public async Task<ActionResult<Result<ETConsumosAdicionale>>> Buscar(int id)
        {
            var obDatos = new ETConsumosAdicionale { Id = id };
            var resultado = await _consumosLN.BuscarAsync(obDatos);
            if (resultado.Success)
                return resultado.Data == null ? NotFound(resultado) : Ok(resultado);

            return BadRequest(resultado);
        }

        [HttpPost("Obtener")]
        public async Task<ActionResult<Result<IEnumerable<ETConsumosAdicionale>>>> Obtener([FromBody] ETConsumosAdicionale obDatos)
        {
            var resultado = await _consumosLN.ObtenerAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpPost("Insertar")]
        public async Task<ActionResult<Result<ETConsumosAdicionale>>> Insertar([FromBody] ETConsumosAdicionale obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _consumosLN.InsertarAsync(obDatos);
            if (resultado.Success)
                return CreatedAtAction(nameof(Buscar), new { id = resultado.Data?.Id }, resultado);

            return BadRequest(resultado);
        }

        [HttpPut("Modificar")]
        public async Task<ActionResult<Result<ETConsumosAdicionale>>> Modificar([FromBody] ETConsumosAdicionale obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _consumosLN.ModificarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpDelete("Eliminar/{id:int}")]
        public async Task<ActionResult<Result<bool>>> Eliminar(int id)
        {
            var obDatos = new ETConsumosAdicionale { Id = id };
            var resultado = await _consumosLN.EliminarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }
    }
}
