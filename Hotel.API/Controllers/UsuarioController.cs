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
    /// Controlador REST para administración de usuarios, autenticación y cambio seguro de contraseña.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioLN _usuarioLN;
        private readonly ILogger<UsuarioController> _logger;

        public UsuarioController(IUsuarioLN usuarioLN, ILogger<UsuarioController> logger)
        {
            _usuarioLN = usuarioLN;
            _logger = logger;
        }

        [HttpGet("Listar")]
        public async Task<ActionResult<Result<IEnumerable<ETUsuario>>>> Listar()
        {
            var resultado = await _usuarioLN.ListarAsync();
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpGet("Buscar/{id:int}")]
        public async Task<ActionResult<Result<ETUsuario>>> Buscar(int id)
        {
            var obDatos = new ETUsuario { Id = id };
            var resultado = await _usuarioLN.BuscarAsync(obDatos);
            if (resultado.Success)
                return resultado.Data == null ? NotFound(resultado) : Ok(resultado);

            return BadRequest(resultado);
        }

        [HttpPost("Obtener")]
        public async Task<ActionResult<Result<IEnumerable<ETUsuario>>>> Obtener([FromBody] ETUsuario obDatos)
        {
            var resultado = await _usuarioLN.ObtenerAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpPost("Insertar")]
        public async Task<ActionResult<Result<ETUsuario>>> Insertar([FromBody] ETUsuario obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _usuarioLN.InsertarAsync(obDatos);
            if (resultado.Success)
                return CreatedAtAction(nameof(Buscar), new { id = resultado.Data?.Id }, resultado);

            return BadRequest(resultado);
        }

        [HttpPut("Modificar")]
        public async Task<ActionResult<Result<ETUsuario>>> Modificar([FromBody] ETUsuario obDatos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _usuarioLN.ModificarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        [HttpDelete("Eliminar/{id:int}")]
        public async Task<ActionResult<Result<bool>>> Eliminar(int id)
        {
            var obDatos = new ETUsuario { Id = id };
            var resultado = await _usuarioLN.EliminarAsync(obDatos);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        /// <summary>Valida credenciales en el servidor y devuelve el usuario autenticado sin exponer el hash.</summary>
        [HttpPost("Autenticar")]
        public async Task<ActionResult<Result<ETUsuario>>> Autenticar([FromBody] LoginRequestDTO solicitud)
        {
            if (solicitud == null)
                return BadRequest(Result<ETUsuario>.Fail("Solicitud de inicio de sesión inválida."));

            var resultado = await _usuarioLN.AutenticarAsync(solicitud.NombreUsuario, solicitud.Password);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }

        /// <summary>Verifica la contraseña actual y actualiza el hash SHA-256 del usuario.</summary>
        [HttpPost("CambiarPassword")]
        public async Task<ActionResult<Result<bool>>> CambiarPassword([FromBody] CambioPasswordDTO solicitud)
        {
            if (solicitud == null)
                return BadRequest(Result<bool>.Fail("Solicitud de cambio de contraseña inválida."));

            var resultado = await _usuarioLN.CambiarPasswordAsync(solicitud.UsuarioId, solicitud.PasswordActual, solicitud.PasswordNueva);
            return resultado.Success ? Ok(resultado) : BadRequest(resultado);
        }
    }
}
