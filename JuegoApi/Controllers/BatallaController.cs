using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using JuegoApi.DTOs.Response;
using JuegoApi.DTOs.Requests;
using JuegoApi.Servicios.Interfaces;

namespace JuegoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BatallaController : ControllerBase
    {
        private static readonly Random _random = new Random();
        private readonly ICombateServices _combateService;
        private readonly string _connectionString;

        public BatallaController(ICombateServices combateService, IConfiguration configuration)
        {
            _combateService = combateService;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpGet("Enemigo")]
        public async Task<IActionResult> GenerarEnemigo([FromQuery] int nivelJugador = 1)
        {

            int tierEnemigo = (nivelJugador / 10) + 1;

  
            int vidaBase = 5000;
            int ataqueBase = 50;
            int defensaBase = 20;
            int expBase = 15;
            int oroBase = 10;

            int vidaEscalada = vidaBase * tierEnemigo;
            int ataqueEscalado = ataqueBase * tierEnemigo;
            int defensaEscalada = defensaBase * tierEnemigo;

            int variacionVida = _random.Next(-200, 201);
            int vidaFinal = vidaEscalada + variacionVida;

            int experienciaFinal = (expBase * tierEnemigo) + _random.Next(0, 6);
            int oroFinal = (oroBase * tierEnemigo) + _random.Next(0, 6);

            string nombre = "Goblin";

            using (var conexion = new SqliteConnection(_connectionString))
            {
                await conexion.OpenAsync();
                using var cmd = conexion.CreateCommand();

                cmd.CommandText = "SELECT nombre FROM Enemigo ORDER BY RANDOM() LIMIT 1;";

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        nombre = reader.GetString(0);
                    }
                }
            }

            return Ok(new
            {
                tipo = "batalla",
                texto = nombre,
                exp = experienciaFinal,
                oro = oroFinal,
                vida = vidaFinal,
                ataque = ataqueEscalado,
                defensa = defensaEscalada
            });
        }

        [HttpPost]
        public async Task<ActionResult<ResultadoTurno>> RealizarTurno([FromBody] TurnoRequest request)
        {
            if (request == null || request.Enemigo == null || string.IsNullOrWhiteSpace(request.NombrePersonaje))
            {
                return BadRequest("Datos de batalla inválidos o falta el nombre del personaje.");
            }

            var jugadorCargado = new PersonajeRequest();
            int oroActual = 0;
            int expActual = 0;
            int expMaxActual = 100;
            int nivelActual = 1;
            string fechaUltimoCombate = "";
            string tipo = "";

            using (var conexion = new SqliteConnection(_connectionString))
            {
                await conexion.OpenAsync();
                using var cmd = conexion.CreateCommand();

                cmd.CommandText = @"
                SELECT p.fuerza, 
                       p.vida, 
                       p.agilidad as defensa_base,
                       p.oro,
                       p.experiencia,
                       p.experiencia_max,
                       p.nivel,
                       p.fecha_ultimo_combate,
                       IFNULL(c.poder, 0) as poder_arma,
                       IFNULL(c.defensa, 0) as defensa_armadura,
                       p.tipo
                FROM Personajes p
                LEFT JOIN Inventario inv ON p.nombre = inv.personaje_nombre AND inv.equipado = 1
                LEFT JOIN Catalogo_Objetos c ON inv.objeto_id = c.id_objeto
                WHERE p.nombre = $nombre;";

                cmd.Parameters.AddWithValue("$nombre", request.NombrePersonaje);

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        jugadorCargado.Fuerza = reader.GetInt32(0);
                        jugadorCargado.VidaActual = reader.GetInt32(1);
                        int defensaBase = reader.GetInt32(2);

                        oroActual = reader.GetInt32(3);
                        expActual = reader.GetInt32(4);
                        expMaxActual = reader.GetInt32(5);
                        nivelActual = reader.GetInt32(6);
                        fechaUltimoCombate = reader.IsDBNull(7) ? "" : reader.GetString(7);

                        int poderArma = Convert.ToInt32(reader["poder_arma"]);
                        int defensaArmadura = Convert.ToInt32(reader["defensa_armadura"]);

                        tipo = reader.IsDBNull(10) ? "" : reader.GetString(10);

                        jugadorCargado.Poder = jugadorCargado.Fuerza + poderArma;
                        jugadorCargado.Defensa = defensaBase + defensaArmadura;

                        if (jugadorCargado.VidaActual < 100)
                        {
                            bool debeCurarse = false;

                            if (string.IsNullOrWhiteSpace(fechaUltimoCombate))
                            {
                                debeCurarse = true;
                            }
                            else if (DateTime.TryParse(fechaUltimoCombate, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime ultimoCombate))
                            {
                                double minutosPasados = Math.Abs((DateTime.Now - ultimoCombate).TotalMinutes);
                                if (minutosPasados >= 5)
                                {
                                    debeCurarse = true;
                                }
                            }
                            else
                            {
                                debeCurarse = false;
                            }

                            if (debeCurarse)
                            {
                                jugadorCargado.VidaActual = 100;
                                Console.WriteLine("DEBUG: Curación activada porque pasó el tiempo suficiente.");
                            }
                        }
                    }
                    else
                    {
                        return NotFound($"No se encontró al personaje '{request.NombrePersonaje}'.");
                    }
                }
            } 

            if (tipo.Equals("Pacifista", StringComparison.OrdinalIgnoreCase))
            {
                return Ok(new ResultadoTurno
                {
                    Mensaje = "Has hecho un juramento de no violencia. La clase Pacifista no puede atacar.",
                    BatallaTerminada = true,
                    Victoria = false,
                    VidaRestanteJugador = jugadorCargado.VidaActual,
                    VidaRestanteEnemigo = request.Enemigo.Vida
                });
            }

            var turnoVerificado = new TurnoRequestComplete
            {
                Jugador = jugadorCargado,
                Enemigo = request.Enemigo
            };

            ResultadoTurno resultado;
            try
            {
                resultado = _combateService.ProcesarTurno(turnoVerificado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error en el Motor de Combate", detalle = ex.Message });
            }

            using (var conexionUpdate = new SqliteConnection(_connectionString))
            {
                await conexionUpdate.OpenAsync();
                using var cmdUpdate = conexionUpdate.CreateCommand();

                int nuevaVida = resultado.VidaRestanteJugador;
                if (nuevaVida < 0) nuevaVida = 0;

                if (resultado.BatallaTerminada && resultado.Victoria)
                {
                    oroActual += request.OroGanado;
                    expActual += request.ExpGanada;

                    resultado.OroObtenido = request.OroGanado;
                    resultado.ExpObtenida = request.ExpGanada;

                    if (expActual >= expMaxActual)
                    {
                        expActual -= expMaxActual;
                        nivelActual++;
                        expMaxActual += 150;
                        nuevaVida = 100;

                        resultado.SubioNivel = true;
                        resultado.NuevoNivel = nivelActual;
                        resultado.Mensaje += $" \n¡Felicidades! Subiste al nivel {nivelActual} y tu vida se restauró por completo.";
                    }
                    else
                    {
                        resultado.SubioNivel = false;
                        resultado.Mensaje += $" \nGanaste {request.OroGanado} de Oro y {request.ExpGanada} de EXP. Vida no restaurada (necesitas 5 min o subir de nivel).";
                    }

                    cmdUpdate.CommandText = @"
                    UPDATE Personajes 
                    SET oro = $oro, experiencia = $exp, experiencia_max = $expMax, nivel = $nivel, vida = $vida, fecha_ultimo_combate = $fecha
                    WHERE nombre = $nombre;";
                    cmdUpdate.Parameters.AddWithValue("$oro", oroActual);
                    cmdUpdate.Parameters.AddWithValue("$exp", expActual);
                    cmdUpdate.Parameters.AddWithValue("$expMax", expMaxActual);
                    cmdUpdate.Parameters.AddWithValue("$nivel", nivelActual);
                }
                else
                {
                    cmdUpdate.CommandText = @"
                    UPDATE Personajes 
                    SET vida = $vida, fecha_ultimo_combate = $fecha
                    WHERE nombre = $nombre;";
                }

                cmdUpdate.Parameters.AddWithValue("$vida", nuevaVida);
                cmdUpdate.Parameters.AddWithValue("$fecha", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmdUpdate.Parameters.AddWithValue("$nombre", request.NombrePersonaje);

                await cmdUpdate.ExecuteNonQueryAsync();
            }

            return Ok(resultado);
        }
    }
}