using JuegoApi.DTOs.Requests;
using JuegoApi.DTOs.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;

namespace JuegoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BotinController : ControllerBase
    {
        private static readonly Random _random = new Random();
        private readonly string _connectionString;

        private const int MAX_PROBABILIDAD = 601;
        private const int PROB_SMS = 390;
        private const int PROB_ORO = 100;
        private const int PROB_ITEM = 60;
        
        

        public BotinController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpGet]
        public async Task<IActionResult> GenerarBotinAsync(string clase)
        {
            try
            {
                int probabilidad = _random.Next(1, MAX_PROBABILIDAD);

                if (probabilidad <= PROB_ITEM) return await GenerarItem();
                else if (probabilidad <= PROB_ORO) return GenerarOro();
                //else if (probabilidad <= PROB_SMS) return GenerarSms();
                else return await GenerarEventoVacio();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Hubo un problema al generar el botín", detalle = ex.Message });
            }
        }

        private IActionResult GenerarOro()
        {
            int oroEncontrado = _random.Next(5, 26);

            var respuesta = new BotinResponse
            {
                Tipo = "evento",
                Mensaje = $"¡Has encontrado una bolsa con {oroEncontrado} monedas de oro en el suelo!",
                Exp = _random.Next(3, 8),
                Oro = oroEncontrado,
                Rareza = null
            };

            return Ok(respuesta);
        }

        private async Task<IActionResult> GenerarItem()
        {
            string rareza = "Comun";
            int tiradaRareza = _random.Next(1, 601);

            if (tiradaRareza > 550) rareza = "Celestial";
            else if (tiradaRareza > 480) rareza = "Legendario";
            else if (tiradaRareza > 380) rareza = "Epico";
            else if (tiradaRareza > 280) rareza = "Raro";
            else if (tiradaRareza > 180) rareza = "Poco Comun";

            string nombreObjeto = "Desconocido";

            using (var conexion = new SqliteConnection(_connectionString))
            {
                await conexion.OpenAsync();
                using var cmd = conexion.CreateCommand();

                cmd.CommandText = "SELECT Nombre FROM Catalogo_Objetos WHERE LOWER(Rareza) = LOWER($rareza) ORDER BY RANDOM() LIMIT 1;";
                cmd.Parameters.AddWithValue("$rareza", rareza);

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        nombreObjeto = reader.GetString(0);
                    }
                }
            }

            var respuesta = new BotinResponse
            {
                Tipo = "item",
                Mensaje = nombreObjeto,
                Rareza = rareza,
                Exp = _random.Next(10, 26),
                Oro = _random.Next(0, 11)
            };

            return Ok(respuesta);
        }

        private async Task<IActionResult> GenerarEventoVacio()
        {
            string textoMensaje = "Caminas Tranquilo..";
            int experienciaGanada = 2;

            using (var conexion = new SqliteConnection(_connectionString))
            {
                await conexion.OpenAsync();
                using var cmd = conexion.CreateCommand();

                cmd.CommandText = "SELECT mensaje, exp FROM Mensaje ORDER BY RANDOM() LIMIT 1;";

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        textoMensaje = reader.GetString(0);

                        if (!reader.IsDBNull(1))
                        {
                            experienciaGanada = reader.GetInt32(1);
                        }
                    }
                }
            }

            var respuesta = new BotinResponse
            {
                Tipo = "evento",
                Mensaje = textoMensaje,
                Exp = experienciaGanada,
                Oro = 0,
                Rareza = null
            };

            return Ok(respuesta);
        }
    }
}