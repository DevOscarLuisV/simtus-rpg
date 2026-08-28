using JuegoApi.DTOs.Requests;
using JuegoApi.Servicios.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JuegoApi.Controllers
{
    [ApiController]
    [Route("api/personaje")]
    public class InventarioController : ControllerBase
    {
        private readonly IInventarioServices _inventarioService;

        public InventarioController(IInventarioServices inventarioService)
        {
            _inventarioService = inventarioService;
        }

        [HttpGet("inventario/{nombre}")]
        public IActionResult ObtenerInventario(string nombre)
        {
            var inventario = _inventarioService.ObtenerInventarioPersonaje(nombre);

            if (inventario == null)
                return StatusCode(500, new { error = "Error al cargar el inventario de la base de datos." });

            return Ok(inventario);
        }

        [HttpPost("inventario/agregar")]
        public IActionResult AgregarItemInventario([FromBody] AgregarItemRequest peticion)
        {
            var resultado = _inventarioService.AgregarItem(peticion);

            if (!resultado.Exito)
                return BadRequest(new { error = resultado.Mensaje });

            return Ok(new { mensaje = resultado.Mensaje });
        }

      
        [HttpPost("inventario/equipar")]
        public IActionResult EquiparItem([FromBody] EquiparRequest request)
        {
            var resultado = _inventarioService.EquiparItem(request);

            if (!resultado.Exito)
                return BadRequest(new { error = resultado.Mensaje });

            return Ok(new { mensaje = resultado.Mensaje });
        }

        [HttpPost("inventario/desequipar")]
        public IActionResult DesequiparItem([FromBody] EquiparRequest request)
        {
            var resultado = _inventarioService.DesequiparItem(request);

            if (!resultado.Exito)
                return BadRequest(new { error = resultado.Mensaje });

            return Ok(new { mensaje = resultado.Mensaje });
        }
    }
}