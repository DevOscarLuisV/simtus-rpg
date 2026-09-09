using JuegoApi.DTOs.Requests;
using JuegoApi.DTOs.Response;
using JuegoApi.Enums;
using JuegoApi.Models;
using JuegoApi.Servicios.Implementations;
using JuegoApi.Servicios.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace JuegoApi.Controllers
{
    [ApiController]
    [Route("api/personaje")]
    public class PersonajeController : ControllerBase
    {
        private readonly IPersonajeServices _personajeServices;
        private readonly ICuentaServices _cuentaServices;
        private readonly string _connectionString;


        public PersonajeController(IPersonajeServices personajeService, ICuentaServices cuentaServices, IConfiguration configuration)
        {
            _personajeServices = personajeService;
            _cuentaServices = cuentaServices;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpPost("registrar")]
        public IActionResult CrearPersonaje([FromBody] CrearPersonajeRequest peticion)
        {
            var resultado = _personajeServices.CrearPersonaje(peticion);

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
                var resultado = await _personajeServices.GuardarProgresoAsync(peticion);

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

        [HttpPost("comida")]
        public IActionResult ConsumirComida([FromBody] ConsumirRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.PersonajeNombre))
            {
                return BadRequest("Faltan datos en la petición.");
            }
            var resultado = _personajeServices.ConsumirComida(request);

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

            var resultado = _personajeServices.EquiparItem(request);

            if (!resultado.Exito)
            {
                return BadRequest(new { error = resultado.Mensaje });
            }

            return Ok(new { mensaje = resultado.Mensaje });
        }

        [HttpGet("{nombre}")]
        public async Task<IActionResult> ObtenerPersonajePorNombre(string nombre)
        {
            try
            {
                using (var conexion = new SqliteConnection(_connectionString))
                {
                    await conexion.OpenAsync();
                    using var cmd = conexion.CreateCommand();

                    cmd.CommandText = "SELECT * FROM Personajes WHERE nombre = @nombre LIMIT 1;";
                    cmd.Parameters.AddWithValue("@nombre", nombre);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return Ok(new
                            {
                                Nombre = reader["nombre"].ToString(),
                                Nivel = Convert.ToInt32(reader["nivel"]),
                                Oro = Convert.ToInt32(reader["oro"]),
                                Experiencia = Convert.ToInt32(reader["experiencia"]),
                                Experiencia_Max = Convert.ToInt32(reader["experiencia_max"]),
                                Pasos = Convert.ToInt32(reader["pasos"]),
                                Tipo = reader["tipo"] != DBNull.Value ? reader["tipo"].ToString() : "Guerrero",
                                Fuerza = Convert.ToInt32(reader["fuerza"]),
                                Agilidad = Convert.ToInt32(reader["agilidad"]),
                                Defensa = Convert.ToInt32(reader["defensa"]),
                                Vida = Convert.ToInt32(reader["vida"])
                            });
                        }
                        else
                        {
                            return NotFound(new { error = "Personaje no encontrado" });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Error al buscar personaje: {ex.Message}" });
            }
        }

        [HttpGet("Clasificacion")]
        public async Task<IActionResult> ObtenerClasificacion()
        {
            var ranking = new List<object>();

            using (var conexion = new SqliteConnection(_connectionString))
            {
                await conexion.OpenAsync();
                using var cmd = conexion.CreateCommand();

             
                cmd.CommandText = @"
            SELECT nombre, nivel, oro, pasos, tipo
            FROM Personajes 
            ORDER BY nivel DESC, pasos DESC 
            LIMIT 10;";

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        ranking.Add(new
                        {
                            nombre = reader.GetString(0),
                            nivel = reader.GetInt32(1),
                            oro = reader.GetInt32(2),
                            pasos = reader.GetInt32(3),
                            tipo = reader.IsDBNull(4) ? "Aventurero" : reader.GetString(4)
                        });
                    }
                }
            }

            return Ok(ranking);
        }
    }
}