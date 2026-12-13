using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using Hotel.Dominio.EntidadesTipadas;
using Hotel.Dominio.InterfazLN;
using Hotel.Utilitario;

namespace Hotel.API.Controllers
{
    /// <summary>
    /// Controlador REST para pedidos del restaurante (Salón y Room Service) y seguimiento de cocina.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosRestauranteController : ControllerBase
    {
        private readonly IPedidosRestauranteLN _pedidosLN;
        private readonly ILogger<PedidosRestauranteController> _logger;

        public PedidosRestauranteController(IPedidosRestauranteLN pedidosLN, ILogger<PedidosRestauranteController> logger)
        {
            _pedidosLN = pedidosLN;
            _logger = logger;
        }

        [HttpGet("Listar")]
        public async Task<ActionResult<Result<IEnumerable<ETPedidosRestaurante>>>> Listar()
        {
            var resultado = await _pedidosLN.ListarAsync();
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpGet("Buscar/{id:int}")]
        public async Task<ActionResult<Result<ETPedidosRestaurante>>> Buscar(int id)
        {
            var obDatos = new ETPedidosRestaurante { Id = id };
            var resultado = await _pedidosLN.BuscarAsync(obDatos);
            if (resultado.Success)
                return resultado.Data == null ? NotFound(resultado) : Ok(resultado);

            return BadRequest(resultado);
        }

        [HttpPost("Obtener")]
        public async Task<ActionResult<Result<IEnumerable<ETPedidosRestaurante>>>> Obtener([FromBody] ETPedidosRestaurante obDatos)
        {
            var resultado = await _pedidosLN.ObtenerAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpPost("Insertar")]
        public async Task<ActionResult<Result<ETPedidosRestaurante>>> Insertar([FromBody] ETPedidosRestaurante obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _pedidosLN.InsertarAsync(obDatos);
            if (resultado.Success)
                return CreatedAtAction(nameof(Buscar), new { id = resultado.Data?.Id }, resultado);

            return BadRequest(resultado);
        }

        [HttpPut("Modificar")]
        public async Task<ActionResult<Result<ETPedidosRestaurante>>> Modificar([FromBody] ETPedidosRestaurante obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _pedidosLN.ModificarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpDelete("Eliminar/{id:int}")]
        public async Task<ActionResult<Result<bool>>> Eliminar(int id)
        {
            var obDatos = new ETPedidosRestaurante { Id = id };
            var resultado = await _pedidosLN.EliminarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        /// <summary>Actualiza el estado operativo del pedido y revierte el folio si se cancela.</summary>
        [HttpPut("CambiarEstado/{id:int}")]
        public async Task<ActionResult<Result<ETPedidosRestaurante>>> CambiarEstado(int id, [FromQuery] string nuevoEstado)
        {
            var resultado = await _pedidosLN.CambiarEstadoPedidoAsync(id, nuevoEstado);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }
    }
}
