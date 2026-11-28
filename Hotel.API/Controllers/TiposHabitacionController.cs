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
    public class TiposHabitacionController : ControllerBase
    {
        private readonly ITiposHabitacionLN _tiposHabitacionLN;
        private readonly ILogger<TiposHabitacionController> _logger;

        public TiposHabitacionController(ITiposHabitacionLN tiposHabitacionLN, ILogger<TiposHabitacionController> logger)
        {
            _tiposHabitacionLN = tiposHabitacionLN;
            _logger = logger;
        }

        [HttpGet("Listar")]
        public async Task<ActionResult<Result<IEnumerable<ETTiposHabitacion>>>> Listar()
        {
            var resultado = await _tiposHabitacionLN.ListarAsync();
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpGet("Buscar/{id:int}")]
        public async Task<ActionResult<Result<ETTiposHabitacion>>> Buscar(int id)
        {
            var obDatos = new ETTiposHabitacion { Id = id };
            var resultado = await _tiposHabitacionLN.BuscarAsync(obDatos);
            if (resultado.Success)
                return resultado.Data == null ? NotFound(resultado) : Ok(resultado);

            return BadRequest(resultado);
        }

        [HttpPost("Obtener")]
        public async Task<ActionResult<Result<IEnumerable<ETTiposHabitacion>>>> Obtener([FromBody] ETTiposHabitacion obDatos)
        {
            var resultado = await _tiposHabitacionLN.ObtenerAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpPost("Insertar")]
        public async Task<ActionResult<Result<ETTiposHabitacion>>> Insertar([FromBody] ETTiposHabitacion obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _tiposHabitacionLN.InsertarAsync(obDatos);
            if (resultado.Success)
                return CreatedAtAction(nameof(Buscar), new { id = resultado.Data?.Id }, resultado);

            return BadRequest(resultado);
        }

        [HttpPut("Modificar")]
        public async Task<ActionResult<Result<ETTiposHabitacion>>> Modificar([FromBody] ETTiposHabitacion obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _tiposHabitacionLN.ModificarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpDelete("Eliminar/{id:int}")]
        public async Task<ActionResult<Result<bool>>> Eliminar(int id)
        {
            var obDatos = new ETTiposHabitacion { Id = id };
            var resultado = await _tiposHabitacionLN.EliminarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }
    }
}
