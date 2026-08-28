using JuegoApi.DTOs.Response;
using JuegoApi.Models;
using JuegoApi.Servicios.Interfaces;
using Microsoft.Data.Sqlite;

namespace JuegoApi.Servicios.Implementations
{
    public class CuentaServices : ICuentaServices
    {
        private readonly string _connectionString;

        public CuentaServices(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no se encontró.");
        }

        public PersonajeResponse? Login(string nombre, string password)
        {
            using (var conexion = new SqliteConnection(_connectionString))
            {
                conexion.Open();
                var cmd = conexion.CreateCommand();

                // CONSULTA CORREGIDA: Sin pedir bono_ataque ni bono_defensa
                cmd.CommandText = @"
                SELECT 
                    p.id_personaje, p.nombre, p.nivel, p.experiencia, p.vida, p.oro, p.tipo, p.pasos, p.fuerza, p.agilidad, p.defensa, p.experiencia_max, 
                    c.contrasena_hash,
                    arm.id_objeto, arm.nombre,
                    pec.id_objeto, pec.nombre,
                    ani.id_objeto, ani.nombre
                FROM Personajes p
                LEFT JOIN Cuentas c ON p.cuenta_id = c.id_cuenta
                LEFT JOIN Catalogo_Objetos arm ON p.arma_equipada_id = arm.id_objeto
                LEFT JOIN Catalogo_Objetos pec ON p.pechera_equipada_id = pec.id_objeto
                LEFT JOIN Catalogo_Objetos ani ON p.anillo_equipado_id = ani.id_objeto
                WHERE LOWER(TRIM(p.nombre)) = LOWER(TRIM($nombre));";

                cmd.Parameters.AddWithValue("$nombre", nombre ?? string.Empty);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string hashAlmacenado = reader.IsDBNull(12) ? string.Empty : reader[12].ToString()!;

                        if (password != hashAlmacenado) return null;

                        var response = new PersonajeResponse
                        {
                            Id = reader.IsDBNull(0) ? 0 : Convert.ToInt32(reader[0]),
                            Nombre = reader.IsDBNull(1) ? string.Empty : reader[1].ToString()!,
                            Nivel = reader.IsDBNull(2) ? 1 : Convert.ToInt32(reader[2]),
                            Experiencia = reader.IsDBNull(3) ? 0 : Convert.ToInt32(reader[3]),
                            Vida = reader.IsDBNull(4) ? 100 : Convert.ToInt32(reader[4]),
                            Oro = reader.IsDBNull(5) ? 0 : Convert.ToInt32(reader[5]),
                            Tipo = reader.IsDBNull(6) ? "Desconocida" : reader[6].ToString()!,
                            Pasos = reader.IsDBNull(7) ? 0 : Convert.ToInt32(reader[7]),
                            Fuerza = reader.IsDBNull(8) ? 0 : Convert.ToInt32(reader[8]),
                            Agilidad = reader.IsDBNull(9) ? 0 : Convert.ToInt32(reader[9]),
                            Defensa = reader.IsDBNull(10) ? 0 : Convert.ToInt32(reader[10]),
                            Experiencia_Max = reader.IsDBNull(11) ? 100 : Convert.ToInt32(reader[11])
                        };

                        // LOS ÍNDICES CAMBIAN PORQUE QUITAMOS COLUMNAS DEL SELECT
                        if (!reader.IsDBNull(13))
                        {
                            response.ArmaEquipada = new Item
                            {
                                Id = Convert.ToInt32(reader[13]),
                                Nombre = reader[14].ToString()!
                            };
                        }
                        if (!reader.IsDBNull(15))
                        {
                            response.PecheraEquipada = new Item
                            {
                                Id = Convert.ToInt32(reader[15]),
                                Nombre = reader[16].ToString()!
                            };
                        }
                        if (!reader.IsDBNull(17))
                        {
                            response.AnilloEquipado = new Item
                            {
                                Id = Convert.ToInt32(reader[17]),
                                Nombre = reader[18].ToString()!
                            };
                        }

                        return response;
                    }
                    return null;
                }
            }

        }
    }
}