using JuegoApi.DTOs.Requests;
using JuegoApi.DTOs.Response;
using JuegoApi.Servicios.Interfaces;
using Microsoft.Data.Sqlite;

namespace JuegoApi.Servicios.Implementations
{
    public class BatallaServices : IBatallaServices
    {
        private readonly string _connectionString;

        public BatallaServices(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no se encontró.");
        }

        public EnemigoResponse BuscarEnemigoBalanceado(string nombrePersonaje)
        {
            using (var conexion = new SqliteConnection(_connectionString))
            {
                conexion.Open();

                var cmdNivel = conexion.CreateCommand();
                cmdNivel.CommandText = "SELECT nivel FROM Personajes WHERE nombre = $nombre;";
                cmdNivel.Parameters.AddWithValue("$nombre", nombrePersonaje);
                var nivelObj = cmdNivel.ExecuteScalar();
                int nivelJugador = nivelObj != null ? Convert.ToInt32(nivelObj) : 1;

                var cmdEnemigo = conexion.CreateCommand();
                if (nivelJugador < 3)
                {
                    cmdEnemigo.CommandText = "SELECT id_enemigo, nombre, vida, ataque, defensa FROM Enemigo WHERE id_enemigo = 1;";
                }
                else
                {
                    cmdEnemigo.CommandText = "SELECT id_enemigo, nombre, vida, ataque, defensa FROM Enemigo ORDER BY RANDOM() LIMIT 1;";
                }

                int enemigoId = 1;
                string nombreEnemigo = "Goblin";
                int vidaEnemigo = 100;
                int ataqueEnemigo = 2;
                int defensaEnemigo = 3;

                using (var reader = cmdEnemigo.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        enemigoId = reader.IsDBNull(0) ? 1 : Convert.ToInt32(reader[0]);
                        nombreEnemigo = reader.IsDBNull(1) ? "Goblin" : reader.GetString(1);
                        vidaEnemigo = reader.IsDBNull(2) ? 100 : Convert.ToInt32(reader[2]);
                        ataqueEnemigo = reader.IsDBNull(3) ? 2 : Convert.ToInt32(reader[3]);
                        defensaEnemigo = reader.IsDBNull(4) ? 3 : Convert.ToInt32(reader[4]);
                    }
                }

                int oroCalculado = vidaEnemigo / 5;
                int expCalculada = vidaEnemigo / 2;

                return new EnemigoResponse
                {
                    Tipo = "Normal", 
                    Nombre = nombreEnemigo,
                    VidaMaxima = vidaEnemigo,
                    VidaActual = vidaEnemigo,
                    DañoBase = ataqueEnemigo,
                    ExpRecompensa = expCalculada,
                    OroRecompensa = oroCalculado
                };
            }
        }

        public ResultadoTurnoResponse ProcesarAtaque(TurnoRequest peticion)
        {
            using (var conexion = new SqliteConnection(_connectionString))
            {
                conexion.Open();

                var cmdJugador = conexion.CreateCommand();
                cmdJugador.CommandText = "SELECT fuerza, vida, nivel, experiencia, oro FROM Personajes WHERE nombre = $nombre;";
                cmdJugador.Parameters.AddWithValue("$nombre", peticion.NombrePersonaje);

                int fuerzaJugador = 10;
                int vidaJugadorActual = 100;
                int nivelJugador = 1;
                long expActual = 0;
                int oroActual = 0;

                using (var reader = cmdJugador.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        fuerzaJugador = reader.IsDBNull(0) ? 10 : Convert.ToInt32(reader[0]);
                        vidaJugadorActual = reader.IsDBNull(1) ? 100 : Convert.ToInt32(reader[1]);
                        nivelJugador = reader.IsDBNull(2) ? 1 : Convert.ToInt32(reader[2]);
                        expActual = reader.IsDBNull(3) ? 0 : Convert.ToInt64(reader[3]);
                        oroActual = reader.IsDBNull(4) ? 0 : Convert.ToInt32(reader[4]);
                    }
                    else
                    {
                        throw new Exception("El personaje no existe.");
                    }
                }

                int danioAlEnemigo = Math.Max(5, fuerzaJugador * 2 + new Random().Next(-3, 5));
                int nuevaVidaEnemigo = Math.Max(0, peticion.Enemigo.Vida - danioAlEnemigo);
                bool enemigoDerrotado = nuevaVidaEnemigo == 0;
                int nuevaVidaJugador = vidaJugadorActual;
                bool batallaTerminada = enemigoDerrotado;
                bool subioNivel = false;
                int nuevoNivel = nivelJugador;
                int oroObtenido = 0;
                int expObtenida = 0;

                if (!enemigoDerrotado)
                {
                    int danioAlJugador = Math.Max(2, peticion.Enemigo.Ataque - 5 + new Random().Next(-2, 3));
                    nuevaVidaJugador = Math.Max(0, vidaJugadorActual - danioAlJugador);

                    if (nuevaVidaJugador == 0)
                    {
                        batallaTerminada = true;
                    }
                }
                else
                {
                    oroObtenido = peticion.OroGanado;
                    expObtenida = peticion.ExpGanada;

                    expActual += expObtenida;
                    if (expActual >= nivelJugador * 100)
                    {
                        subioNivel = true;
                        nuevoNivel = nivelJugador + 1;
                    }

                    var cmdUpdatePer = conexion.CreateCommand();
                    cmdUpdatePer.CommandText = "UPDATE Personajes SET oro = oro + $oro, experiencia = experiencia + $exp, nivel = $nivel WHERE nombre = $nombre;";
                    cmdUpdatePer.Parameters.AddWithValue("$oro", oroObtenido);
                    cmdUpdatePer.Parameters.AddWithValue("$exp", expObtenida);
                    cmdUpdatePer.Parameters.AddWithValue("$nivel", nuevoNivel);
                    cmdUpdatePer.Parameters.AddWithValue("$nombre", peticion.NombrePersonaje);
                    cmdUpdatePer.ExecuteNonQuery();
                }

                var cmdVidaPer = conexion.CreateCommand();
                cmdVidaPer.CommandText = "UPDATE Personajes SET vida = $vida WHERE nombre = $nombre;";
                cmdVidaPer.Parameters.AddWithValue("$vida", nuevaVidaJugador);
                cmdVidaPer.Parameters.AddWithValue("$nombre", peticion.NombrePersonaje);
                cmdVidaPer.ExecuteNonQuery();

                return new ResultadoTurnoResponse
                {
                    VidaRestanteEnemigo = nuevaVidaEnemigo,
                    VidaRestanteJugador = nuevaVidaJugador,
                    DanioAlEnemigo = danioAlEnemigo,
                    Victoria = enemigoDerrotado,
                    OroObtenido = oroObtenido,
                    ExpObtenida = expObtenida,
                    SubioNivel = subioNivel,
                    NuevoNivel = nuevoNivel,
                    Mensaje = enemigoDerrotado ? "¡Has derrotado al enemigo!" : "El combate continúa..." 
                };
            }
        }
    }
}