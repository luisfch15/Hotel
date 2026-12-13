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
    /// <summary>
    /// Controlador REST para reservaciones, operaciones de Check-In/Check-Out, saldo pendiente y resumen de ocupación.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ReservacioneController : ControllerBase
    {
        private readonly IReservacioneLN _reservacioneLN;
        private readonly ILogger<ReservacioneController> _logger;

        public ReservacioneController(IReservacioneLN reservacioneLN, ILogger<ReservacioneController> logger)
        {
            _reservacioneLN = reservacioneLN;
            _logger = logger;
        }

        [HttpGet("Listar")]
        public async Task<ActionResult<Result<IEnumerable<ETReservacione>>>> Listar()
        {
            var resultado = await _reservacioneLN.ListarAsync();
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpGet("Buscar/{id:int}")]
        public async Task<ActionResult<Result<ETReservacione>>> Buscar(int id)
        {
            var obDatos = new ETReservacione { Id = id };
            var resultado = await _reservacioneLN.BuscarAsync(obDatos);
            if (resultado.Success)
                return resultado.Data == null ? NotFound(resultado) : Ok(resultado);

            return BadRequest(resultado);
        }

        [HttpPost("Obtener")]
        public async Task<ActionResult<Result<IEnumerable<ETReservacione>>>> Obtener([FromBody] ETReservacione obDatos)
        {
            var resultado = await _reservacioneLN.ObtenerAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpPost("Insertar")]
        public async Task<ActionResult<Result<ETReservacione>>> Insertar([FromBody] ETReservacione obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _reservacioneLN.InsertarAsync(obDatos);
            if (resultado.Success)
                return CreatedAtAction(nameof(Buscar), new { id = resultado.Data?.Id }, resultado);

            return BadRequest(resultado);
        }

        [HttpPut("Modificar")]
        public async Task<ActionResult<Result<ETReservacione>>> Modificar([FromBody] ETReservacione obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _reservacioneLN.ModificarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpDelete("Eliminar/{id:int}")]
        public async Task<ActionResult<Result<bool>>> Eliminar(int id)
        {
            var obDatos = new ETReservacione { Id = id };
            var resultado = await _reservacioneLN.EliminarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        /// <summary>Registra el ingreso del huésped y marca la habitación como Ocupada.</summary>
        [HttpPost("CheckIn/{id:int}")]
        public async Task<ActionResult<Result<ETReservacione>>> CheckIn(int id, [FromQuery] string? codigoLlaveMagnetica = null)
        {
            var resultado = await _reservacioneLN.RegistrarCheckInAsync(id, codigoLlaveMagnetica);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        /// <summary>Cierra la estadía aplicando ajustes autorizados y pasa la habitación a En Limpieza.</summary>
        [HttpPost("CheckOut/{id:int}")]
        public async Task<ActionResult<Result<ETReservacione>>> CheckOut(
            int id,
            [FromQuery] bool inspeccionOk = true,
            [FromQuery] decimal ajustesAutorizados = 0m,
            [FromQuery] string? observacionesCheckOut = null)
        {
            var resultado = await _reservacioneLN.RegistrarCheckOutAsync(id, inspeccionOk, ajustesAutorizados, observacionesCheckOut);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpGet("ResumenOcupacion")]
        public async Task<ActionResult<Result<IEnumerable<ResumenOcupacionMesDTO>>>> ResumenOcupacion([FromQuery] int? anio = null)
        {
            var resultado = await _reservacioneLN.ResumenOcupacionPorMesAsync(anio);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpGet("SaldoPendiente/{id:int}")]
        public async Task<ActionResult<Result<decimal>>> SaldoPendiente(int id)
        {
            var resultado = await _reservacioneLN.ConsultarSaldoPendienteAsync(id);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }
    }
}
