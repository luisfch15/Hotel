using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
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
    public class PlatilloController : ControllerBase
    {
        private readonly IPlatilloLN _platilloLN;
        private readonly ILogger<PlatilloController> _logger;

        public PlatilloController(IPlatilloLN platilloLN, ILogger<PlatilloController> logger)
        {
            _platilloLN = platilloLN;
            _logger = logger;
        }

        [HttpGet("Listar")]
        public async Task<ActionResult<Result<IEnumerable<ETPlatillo>>>> Listar()
        {
            var resultado = await _platilloLN.ListarAsync();
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpGet("Buscar/{id:int}")]
        public async Task<ActionResult<Result<ETPlatillo>>> Buscar(int id)
        {
            var obDatos = new ETPlatillo { Id = id };
            var resultado = await _platilloLN.BuscarAsync(obDatos);
            if (resultado.Success)
                return resultado.Data == null ? NotFound(resultado) : Ok(resultado);

            return BadRequest(resultado);
        }

        [HttpPost("Obtener")]
        public async Task<ActionResult<Result<IEnumerable<ETPlatillo>>>> Obtener([FromBody] ETPlatillo obDatos)
        {
            var resultado = await _platilloLN.ObtenerAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpPost("Insertar")]
        public async Task<ActionResult<Result<ETPlatillo>>> Insertar([FromBody] ETPlatillo obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _platilloLN.InsertarAsync(obDatos);
            if (resultado.Success)
                return CreatedAtAction(nameof(Buscar), new { id = resultado.Data?.Id }, resultado);

            return BadRequest(resultado);
        }

        [HttpPut("Modificar")]
        public async Task<ActionResult<Result<ETPlatillo>>> Modificar([FromBody] ETPlatillo obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _platilloLN.ModificarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpDelete("Eliminar/{id:int}")]
        public async Task<ActionResult<Result<bool>>> Eliminar(int id)
        {
            var obDatos = new ETPlatillo { Id = id };
            var resultado = await _platilloLN.EliminarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpGet("MasSolicitados")]
        public async Task<ActionResult<Result<IEnumerable<PlatilloMasSolicitadoDTO>>>> MasSolicitados([FromQuery] int top = 5)
        {
            var resultado = await _platilloLN.PlatillosMasSolicitadosAsync(top);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }
    }
}
