using JuegoApi.DTOs.Requests;
using JuegoApi.DTOs.Response;
using JuegoApi.Enums;
using JuegoApi.Models;
using JuegoApi.Servicios.Interfaces;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using System;

namespace JuegoApi.Servicios.Implementations
{
    public class PersonajeServices : IPersonajeServices
    {
        private readonly string _connectionString;

        public PersonajeServices(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no se encontró.");
        }

        public (bool Exito, string Mensaje) CrearPersonaje(CrearPersonajeRequest peticion)
        {
            if (string.IsNullOrWhiteSpace(peticion.Nombre))
                return (false, "El nombre del personaje no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(peticion.Clase))
                return (false, "Debes especificar una clase (Guerrero o Pacifista).");

            if (string.IsNullOrWhiteSpace(peticion.Password))
                return (false, "La contraseña no puede estar vacía.");

            Personaje nuevoPersonaje;

            // 2. Instanciación de clase
            if (peticion.Clase.ToLower() == "guerrero")
            {
                nuevoPersonaje = new Guerrero(peticion.Nombre);
            }
            else if (peticion.Clase.ToLower() == "pacifista")
            {
                nuevoPersonaje = new Pacifista(peticion.Nombre);
            }
            else
            {
                return (false, "La clase elegida no existe. Debe ser 'Guerrero' o 'Pacifista'.");
            }

            try
            {
                using (var conexion = new SqliteConnection(_connectionString))
                {
                    conexion.Open();

                    // 3. Verificación insensible a mayúsculas (LOWER)
                    var cmdCheck = conexion.CreateCommand();
                    cmdCheck.CommandText = "SELECT COUNT(1) FROM Personajes WHERE LOWER(nombre) = LOWER($nombre);";
                    cmdCheck.Parameters.AddWithValue("$nombre", peticion.Nombre);

                    if ((long)cmdCheck.ExecuteScalar() > 0)
                        return (false, $"El nombre '{peticion.Nombre}' ya está en uso.");

                    // 4. Uso de Transacción para garantizar que ambos INSERT ocurran juntos o ninguno
                    using (var transaccion = conexion.BeginTransaction())
                    {
                        try
                        {
                            string passwordHash = BCrypt.Net.BCrypt.HashPassword(peticion.Password);

                            var cmdInsertCuenta = conexion.CreateCommand();
                            cmdInsertCuenta.Transaction = transaccion; 
                            cmdInsertCuenta.CommandText = @"
                        INSERT INTO Cuentas (nombre, contrasena_hash) 
                        VALUES ($nombre, $password);
                        SELECT last_insert_rowid();";

                            cmdInsertCuenta.Parameters.AddWithValue("$nombre", peticion.Nombre);
                            cmdInsertCuenta.Parameters.AddWithValue("$password", peticion.Password);

                            long cuentaId = (long)cmdInsertCuenta.ExecuteScalar();

                            var cmdInsertPersonaje = conexion.CreateCommand();
                            cmdInsertPersonaje.Transaction = transaccion;
                            cmdInsertPersonaje.CommandText = @"
                        INSERT INTO Personajes (cuenta_id, nombre, tipo, pasos, nivel, experiencia, experiencia_max, vida, oro, fuerza, agilidad, defensa)  
                        VALUES ($cuentaId, $nombre, $tipo, $pasos, $nivel, $experiencia, $experienciaMax, $vida, $oro, $fuerza, $agilidad, $defensa);";

                            cmdInsertPersonaje.Parameters.AddWithValue("$cuentaId", cuentaId);
                            cmdInsertPersonaje.Parameters.AddWithValue("$nombre", nuevoPersonaje.Nombre);
                            cmdInsertPersonaje.Parameters.AddWithValue("$tipo", peticion.Clase);
                            cmdInsertPersonaje.Parameters.AddWithValue("$nivel", nuevoPersonaje.Nivel);
                            cmdInsertPersonaje.Parameters.AddWithValue("$experiencia", nuevoPersonaje.Experiencia);
                            cmdInsertPersonaje.Parameters.AddWithValue("$experienciaMax", nuevoPersonaje.ExperienciaMax);
                            cmdInsertPersonaje.Parameters.AddWithValue("$vida", nuevoPersonaje.Vida);
                            cmdInsertPersonaje.Parameters.AddWithValue("$oro", nuevoPersonaje.Oro);
                            cmdInsertPersonaje.Parameters.AddWithValue("$pasos", nuevoPersonaje.Pasos);
                            cmdInsertPersonaje.Parameters.AddWithValue("$fuerza", nuevoPersonaje.Fuerza);
                            cmdInsertPersonaje.Parameters.AddWithValue("$agilidad", nuevoPersonaje.Agilidad);
                            cmdInsertPersonaje.Parameters.AddWithValue("$defensa", nuevoPersonaje.Defensa);

                            cmdInsertPersonaje.ExecuteNonQuery();
                            transaccion.Commit();

                            return (true, $"¡{peticion.Clase} {peticion.Nombre} creado exitosamente!");
                        }
                        catch (Exception)
                        {
                            transaccion.Rollback();
                            throw; 
                        }
                    }
                }
            }
            catch (SqliteException ex)
            {
                return (false, $"Error en la base de datos: {ex.Message}");
            }
        }
        

        public PersonajeResponse? ObtenerPersonaje(string nombre)
        {
            try
            {
                using (var conexion = new SqliteConnection(_connectionString))
                {
                    conexion.Open();
                    var cmd = conexion.CreateCommand();

                    // La consulta SQL se mantiene igual
                    cmd.CommandText = @"
                SELECT 
                    p.id_personaje, p.nombre, p.nivel, p.experiencia, p.vida, p.oro, p.tipo, p.pasos, p.fuerza, p.agilidad, p.defensa, p.experiencia_max, 
                    c.contrasena_hash,
                    
                    arm.id_objeto, arm.nombre, arm.bono_ataque,
                    pec.id_objeto, pec.nombre, pec.bono_defensa,
                    ani.id_objeto, ani.nombre, ani.bono_ataque,

                    p.fecha_ultimo_combate
                    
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
                            // CORRECCIÓN: Uso de Convert.ToInt32() y .ToString() para evitar bloqueos por tipos de dato en SQLite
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
                                Experiencia_Max = reader.IsDBNull(11) ? 100 : Convert.ToInt32(reader[11]),
                                Password = reader.IsDBNull(12) ? string.Empty : reader[12].ToString()!,
                                FechaUltimoCombate = reader.IsDBNull(22) ? string.Empty : reader[22].ToString()!
                            };

                            if (!reader.IsDBNull(13))
                            {
                                response.ArmaEquipada = new Item
                                {
                                    Id = Convert.ToInt32(reader[13]),
                                    Nombre = reader.IsDBNull(14) ? string.Empty : reader[14].ToString()!,
                                    BonoAtaque = reader.IsDBNull(15) ? 0 : Convert.ToInt32(reader[15])
                                };
                            }

                            if (!reader.IsDBNull(16))
                            {
                                response.PecheraEquipada = new Item
                                {
                                    Id = Convert.ToInt32(reader[16]),
                                    Nombre = reader.IsDBNull(17) ? string.Empty : reader[17].ToString()!,
                                    BonoDefensa = reader.IsDBNull(18) ? 0 : Convert.ToInt32(reader[18])
                                };
                            }

                            if (!reader.IsDBNull(19))
                            {
                                response.AnilloEquipado = new Item
                                {
                                    Id = Convert.ToInt32(reader[19]),
                                    Nombre = reader.IsDBNull(20) ? string.Empty : reader[20].ToString()!,
                                    BonoAtaque = reader.IsDBNull(21) ? 0 : Convert.ToInt32(reader[21])
                                };
                            }

                            return response;
                        }
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR AL OBTENER PERSONAJE]: {ex.Message}");
                return null; // Si ves este error en tu consola de C#, avísame qué dice exactamente
            }
        }

        // 1. Agregamos 'async Task<...>' para que el servidor no se congele esperando a SQLite
        public async Task<(bool Exito, string Mensaje)> GuardarProgresoAsync(GuardarRequest peticion)
        {
            try
            {
                // --- 1. LÓGICA DE NEGOCIO ---
                // Creamos variables locales. NUNCA modificamos el objeto 'peticion' original.
                int nivelFinal = peticion.Nivel;
                int experienciaFinal = peticion.Experiencia;
                int experienciaMaxFinal = peticion.Experiencia_Max;
                int vidaFinal = peticion.Vida;
                bool subioDeNivel = false;

                while (experienciaFinal >= experienciaMaxFinal)
                {
                    experienciaFinal -= experienciaMaxFinal;
                    nivelFinal += 1;
                    experienciaMaxFinal += 150;
                    vidaFinal = 100;
                    subioDeNivel = true;
                }

                if (subioDeNivel)
                {
                    // Nota: En producción esto se cambiaría por un _logger.LogInformation(...)
                    Console.WriteLine($"[NIVEL UP] {peticion.Nombre} alcanzó el nivel {nivelFinal}. Vida restaurada.");
                }

                // --- 2. ACCESO A DATOS ---
                using (var conexion = new SqliteConnection(_connectionString))
                {
                    await conexion.OpenAsync(); // Abrimos conexión de forma asíncrona

                    string sql = @"
                UPDATE Personajes 
                SET Nivel = @Nivel,
                    Oro = @Oro,
                    Experiencia = @Experiencia,
                    Experiencia_Max = @ExperienciaMax,
                    Pasos = @Pasos,
                    Fuerza = @Fuerza,
                    Agilidad = @Agilidad,
                    Defensa = @Defensa,
                    Vida = @Vida
                WHERE LOWER(TRIM(Nombre)) = LOWER(TRIM(@Nombre))";

                    using (var comando = new SqliteCommand(sql, conexion))
                    {
                        // Pasamos los valores procesados en la lógica de negocio
                        comando.Parameters.AddWithValue("@Nombre", peticion.Nombre);
                        comando.Parameters.AddWithValue("@Nivel", nivelFinal);
                        comando.Parameters.AddWithValue("@Oro", peticion.Oro);
                        comando.Parameters.AddWithValue("@Experiencia", experienciaFinal);
                        comando.Parameters.AddWithValue("@ExperienciaMax", experienciaMaxFinal);
                        comando.Parameters.AddWithValue("@Pasos", peticion.Pasos);
                        comando.Parameters.AddWithValue("@Fuerza", peticion.Fuerza);
                        comando.Parameters.AddWithValue("@Agilidad", peticion.Agilidad);
                        comando.Parameters.AddWithValue("@Defensa", peticion.Defensa);
                        comando.Parameters.AddWithValue("@Vida", vidaFinal);

                        // Ejecutamos de forma asíncrona
                        int filasAfectadas = await comando.ExecuteNonQueryAsync();

                        if (filasAfectadas > 0)
                        {
                            return (true, "Progreso guardado exitosamente.");
                        }
                        else
                        {
                            return (false, $"No se encontró el personaje '{peticion.Nombre}' para actualizar.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Nota: En producción esto se cambiaría por un _logger.LogError(...)
                Console.WriteLine($"[ERROR DB] GuardarProgreso: {ex.Message}");
                return (false, "Error interno al procesar el guardado de la partida.");
            }
        }


        public (bool Exito, string Mensaje) ConsumirComida(ConsumirRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.PersonajeNombre) || request.ItemId <= 0)
                return (false, "Datos inválidos para consumir el objeto.");

            using (var conexion = new SqliteConnection(_connectionString))
            {
                conexion.Open();

                using (var transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        var cmd = conexion.CreateCommand();
                        cmd.Transaction = transaccion;

                        cmd.CommandText = @"
                    SELECT i.cantidad, c.vida 
                    FROM Inventario i
                    JOIN Catalogo_Objetos c ON i.objeto_id = c.id_objeto
                    WHERE i.id = $itemId AND i.personaje_nombre = $nombre;";

                        cmd.Parameters.AddWithValue("$itemId", request.ItemId);
                        cmd.Parameters.AddWithValue("$nombre", request.PersonajeNombre);

                        int cantidadActual = 0;
                        int vidaACurar = 0;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cantidadActual = reader.GetInt32(0);
                                vidaACurar = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                            }
                            else
                            {
                                transaccion.Rollback();
                                return (false, "No tienes este objeto en tu inventario.");
                            }
                        }

                        if (vidaACurar > 0)
                        {
                            var cmdCurar = conexion.CreateCommand();
                            cmdCurar.Transaction = transaccion;
                            cmdCurar.CommandText = "UPDATE Personajes SET vida = vida + $vidaACurar WHERE nombre = $nombre;";
                            cmdCurar.Parameters.AddWithValue("$vidaACurar", vidaACurar);
                            cmdCurar.Parameters.AddWithValue("$nombre", request.PersonajeNombre);
                            cmdCurar.ExecuteNonQuery();
                        }

                        if (cantidadActual > 1)
                        {
                            var cmdRestar = conexion.CreateCommand();
                            cmdRestar.Transaction = transaccion;
                            cmdRestar.CommandText = "UPDATE Inventario SET cantidad = cantidad - 1 WHERE id = $itemId;";
                            cmdRestar.Parameters.AddWithValue("$itemId", request.ItemId);
                            cmdRestar.ExecuteNonQuery();
                        }
                        else
                        {
                            var cmdBorrar = conexion.CreateCommand();
                            cmdBorrar.Transaction = transaccion;
                            cmdBorrar.CommandText = "DELETE FROM Inventario WHERE id = $itemId;";
                            cmdBorrar.Parameters.AddWithValue("$itemId", request.ItemId);
                            cmdBorrar.ExecuteNonQuery();
                        }

                        transaccion.Commit();
                        return (true, $"¡Ñam! Objeto consumido. Recuperaste {vidaACurar} puntos de vida.");
                    }
                    catch (SqliteException ex)
                    {
                        transaccion.Rollback();
                        return (false, $"Error al consumir: {ex.Message}");
                    }
                }

            }
        }

        public (bool Exito, string Mensaje) EquiparItem(EquiparRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.PersonajeNombre) || request.ItemId <= 0)
                return (false, "Datos inválidos para equipar el objeto.");

            using (var conexion = new SqliteConnection(_connectionString))
            {
                conexion.Open();

                using (var transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        // 1. Obtener la información del objeto desde el Inventario y el Catálogo
                        var cmdCheck = conexion.CreateCommand();
                        cmdCheck.Transaction = transaccion;

                        cmdCheck.CommandText = @"
                            SELECT c.id_objeto, c.tipo, c.nombre 
                            FROM Inventario i
                            JOIN Catalogo_Objetos c ON i.objeto_id = c.id_objeto
                            WHERE i.id = $itemId AND i.personaje_nombre = $nombre;";

                        cmdCheck.Parameters.AddWithValue("$itemId", request.ItemId);
                        cmdCheck.Parameters.AddWithValue("$nombre", request.PersonajeNombre);

                        int idObjeto = 0;
                        int tipoObjeto = -1;
                        string nombreObjeto = "";

                        using (var reader = cmdCheck.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                idObjeto = reader.GetInt32(0);
                                tipoObjeto = reader.GetInt32(1);
                                nombreObjeto = reader.GetString(2);
                            }
                            else
                            {
                                transaccion.Rollback();
                                return (false, "El objeto no existe en tu inventario.");
                            }
                        }

                        // 2. Validar que no sea un objeto consumible
                        if (tipoObjeto == (int)TipoItem.Consumible)
                        {
                            transaccion.Rollback();
                            return (false, "No puedes equipar un objeto consumible.");
                        }

                        // 3. Determinar qué columna de la tabla Personajes vamos a actualizar
                        // 3. Determinar qué columna de la tabla Personajes vamos a actualizar
                        string columnaUpdate = "";

                        // Ajusta estos números según los ID o valores que uses para 'tipo' en tu Catalogo_Objetos
                        if (tipoObjeto == 1) // Supongamos que 1 = Arma
                        {
                            columnaUpdate = "arma_equipada_id";
                        }
                        else if (tipoObjeto == 2) // Supongamos que 2 = Pechera
                        {
                            columnaUpdate = "pechera_equipada_id";
                        }
                        else if (tipoObjeto == 3) // Supongamos que 3 = Anillo
                        {
                            columnaUpdate = "anillo_equipado_id";
                        }
                        else
                        {
                            transaccion.Rollback();
                            return (false, "Este tipo de objeto no se puede equipar.");
                        }

                        // 4. Actualizar SOLO la columna correspondiente
                        var cmdEquipar = conexion.CreateCommand();
                        cmdEquipar.Transaction = transaccion;

                        // NOTA: Se inyecta 'columnaUpdate' directamente en el string porque los nombres de 
                        // columnas no se pueden pasar como parámetros ($) en SQLite.
                        cmdEquipar.CommandText = $@"
                            UPDATE Personajes 
                            SET {columnaUpdate} = $idObjeto 
                            WHERE LOWER(TRIM(nombre)) = LOWER(TRIM($nombre));";

                        cmdEquipar.Parameters.AddWithValue("$idObjeto", idObjeto);
                        cmdEquipar.Parameters.AddWithValue("$nombre", request.PersonajeNombre);

                        cmdEquipar.ExecuteNonQuery();

                        transaccion.Commit();
                        return (true, $"¡Has equipado {nombreObjeto} correctamente!");
                    }
                    catch (SqliteException ex)
                    {
                        transaccion.Rollback();
                        return (false, $"Error al equipar: {ex.Message}");
                    }
                }
            }
        }
    }
}