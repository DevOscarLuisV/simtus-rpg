using JuegoApi.DTOs.Requests;
using JuegoApi.Enums;
using JuegoApi.Servicios.Implementations;
using JuegoApi.Servicios.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JuegoApi.Controllers
{
    [ApiController]
    [Route("api/personaje")]
    public class PersonajeController : ControllerBase
    {
        private readonly IPersonajeServices _personajeService;
        private readonly ICuentaServices _cuentaServices;


        public PersonajeController(IPersonajeServices personajeService, ICuentaServices cuentaServices)
        {
            _personajeService = personajeService;
            _cuentaServices = cuentaServices;
        }

        [HttpPost("registrar")]
        public IActionResult CrearPersonaje([FromBody] CrearPersonajeRequest peticion)
        {
            var resultado = _personajeService.CrearPersonaje(peticion);

            if (!resultado.Exito)
                return BadRequest(new { error = resultado.Mensaje });

            return Ok(new { mensaje = resultado.Mensaje });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginRequest peticion)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(peticion.Nombre) || string.IsNullOrWhiteSpace(peticion.Password))
                {
                    return BadRequest(new { error = "El nombre de usuario y la contraseña son obligatorios." });
                }

                var nombreLimpio = peticion.Nombre.Trim();

                var personaje = _cuentaServices.Login(nombreLimpio, peticion.Password);

                if (personaje == null)
                {
                    return Unauthorized(new { error = "Credenciales incorrectas o personaje no encontrado." });
                }
                return Ok(personaje);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { error = $"Error interno del servidor: {ex.Message}" });
            }
        }

        [HttpPut("guardar")]
        public async Task<IActionResult> GuardarPersonaje([FromBody] GuardarRequest peticion)
        {
            try
            {
                var resultado = await _personajeService.GuardarProgresoAsync(peticion);

                if (!resultado.Exito) return BadRequest(new { error = resultado.Mensaje });

                return Ok(new { mensaje = $"¡Progreso de {peticion.Nombre} guardado correctamente!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Error al intentar guardar: {ex.Message}" });
            }
        }

        [HttpPost("ganar-experiencia")]
        public IActionResult GanarExperiencia([FromBody] GanarExperienciaRequest peticion)
        {
            try
            {
                return Ok(new { mensaje = $"¡{peticion.Nombre} ha ganado {peticion.ExpGanada} puntos de experiencia!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Error al procesar la experiencia: {ex.Message}" });
            }
        }

        [HttpGet("{nombre}")]
        public async Task<IActionResult> ObtenerPersonaje(string nombre)
        {
            var personaje = _personajeService.ObtenerPersonaje(nombre);

            if (personaje == null)
                return NotFound(new { error = $"No se encontró el personaje '{nombre}'." });

            if (personaje.Vida < 100)
            {
                bool debeCurar = false;

                if (!string.IsNullOrEmpty(personaje.FechaUltimoCombate))
                {
                    if (DateTime.TryParse(personaje.FechaUltimoCombate, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime ultimoCombate))
                    {
                        double minutosPasados = Math.Abs((DateTime.Now - ultimoCombate).TotalMinutes);
                        if (minutosPasados >= 10)
                        {
                            debeCurar = true;
                        }
                    }
                }

                if (debeCurar)
                {
                    personaje.Vida = 100;

                    var requestGuardar = new GuardarRequest
                    {
                        Nombre = personaje.Nombre,
                        Vida = personaje.Vida,
                    };

                    await _personajeService.GuardarProgresoAsync(requestGuardar);
                }
            }

            return Ok(personaje);
        }
        [HttpPost("comida")]
        public IActionResult ConsumirComida([FromBody] ConsumirRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.PersonajeNombre))
            {
                return BadRequest("Faltan datos en la petición.");
            }
            var resultado = _personajeService.ConsumirComida(request);

            if (!resultado.Exito)
            {
                return BadRequest(new { error = resultado.Mensaje });
            }

            return Ok(new { mensaje = resultado.Mensaje });
        }

        [HttpPost("equipar")]
        public IActionResult Equipar([FromBody] EquiparRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.PersonajeNombre))
            {
                return BadRequest(new { error = "Faltan datos en la petición." });
            }

            var resultado = _personajeService.EquiparItem(request);

            if (!resultado.Exito)
            {
                return BadRequest(new { error = resultado.Mensaje });
            }

            return Ok(new { mensaje = resultado.Mensaje });
        }
    }
}