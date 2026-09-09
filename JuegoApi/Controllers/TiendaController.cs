using JuegoApi.DTOs.Requests;
using JuegoApi.Servicios.Implementations;
using JuegoApi.Servicios.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JuegoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TiendaController : ControllerBase
    {
        private readonly ITiendaServices _tiendaService;
        private readonly IPersonajeServices _personajeService;

        public TiendaController(ITiendaServices tiendaService, IPersonajeServices personajeService)
        {
            _tiendaService = tiendaService;
            _personajeService = personajeService;
        }

        [HttpGet("articulos")]
        public IActionResult ObtenerArticulos()
        {
            var articulos = _tiendaService.ObtenerArticulosTienda();

            if (articulos == null)
                return StatusCode(500, "Error interno al conectar con la tienda.");

            return Ok(articulos);
        }

        [HttpPost("comprar")]
        public IActionResult ComprarArticulo([FromBody] ComprarRequest peticion)
        {
            var resultado = _tiendaService.ComprarArticulo(peticion);

            if (!resultado.Exito)
            {
                return BadRequest(new { error = resultado.Mensaje });
            }

            return Ok(new { mensaje = resultado.Mensaje });
        }

        [HttpPost("reclamar-manzana/{nombre}")]
        public IActionResult ReclamarManzanaGratis(string nombre)
        {
            var resultado = _tiendaService.EntregarManzanaGratis(nombre);

            if (resultado.Exito)
            {
                return Ok(new { mensaje = resultado.Mensaje });
            }
            else
            {
                
                return BadRequest(new { error = resultado.Mensaje });
            }
        }
    }
}
