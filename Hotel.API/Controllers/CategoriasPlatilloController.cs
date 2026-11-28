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
    public class CategoriasPlatilloController : ControllerBase
    {
        private readonly ICategoriasPlatilloLN _categoriasLN;
        private readonly ILogger<CategoriasPlatilloController> _logger;

        public CategoriasPlatilloController(ICategoriasPlatilloLN categoriasLN, ILogger<CategoriasPlatilloController> logger)
        {
            _categoriasLN = categoriasLN;
            _logger = logger;
        }

        [HttpGet("Listar")]
        public async Task<ActionResult<Result<IEnumerable<ETCategoriasPlatillo>>>> Listar()
        {
            var resultado = await _categoriasLN.ListarAsync();
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpGet("Buscar/{id:int}")]
        public async Task<ActionResult<Result<ETCategoriasPlatillo>>> Buscar(int id)
        {
            var obDatos = new ETCategoriasPlatillo { Id = id };
            var resultado = await _categoriasLN.BuscarAsync(obDatos);
            if (resultado.Success)
                return resultado.Data == null ? NotFound(resultado) : Ok(resultado);

            return BadRequest(resultado);
        }

        [HttpPost("Obtener")]
        public async Task<ActionResult<Result<IEnumerable<ETCategoriasPlatillo>>>> Obtener([FromBody] ETCategoriasPlatillo obDatos)
        {
            var resultado = await _categoriasLN.ObtenerAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpPost("Insertar")]
        public async Task<ActionResult<Result<ETCategoriasPlatillo>>> Insertar([FromBody] ETCategoriasPlatillo obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _categoriasLN.InsertarAsync(obDatos);
            if (resultado.Success)
                return CreatedAtAction(nameof(Buscar), new { id = resultado.Data?.Id }, resultado);

            return BadRequest(resultado);
        }

        [HttpPut("Modificar")]
        public async Task<ActionResult<Result<ETCategoriasPlatillo>>> Modificar([FromBody] ETCategoriasPlatillo obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _categoriasLN.ModificarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpDelete("Eliminar/{id:int}")]
        public async Task<ActionResult<Result<bool>>> Eliminar(int id)
        {
            var obDatos = new ETCategoriasPlatillo { Id = id };
            var resultado = await _categoriasLN.EliminarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }
    }
}
