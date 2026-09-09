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

                    var cmdCheck = conexion.CreateCommand();
                    cmdCheck.CommandText = "SELECT COUNT(1) FROM Personajes WHERE LOWER(nombre) = LOWER($nombre);";
                    cmdCheck.Parameters.AddWithValue("$nombre", peticion.Nombre);

                    if ((long)cmdCheck.ExecuteScalar() > 0)
                        return (false, $"El nombre '{peticion.Nombre}' ya está en uso.");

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
                            cmdInsertCuenta.Parameters.AddWithValue("$password", passwordHash);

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
                                UltimaManzanaGratis = reader.IsDBNull(22) ? string.Empty : reader[22].ToString()!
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
                return null;
            }
        }


        public async Task<(bool Exito, string Mensaje)> GuardarProgresoAsync(GuardarRequest peticion)
        {
            try
            {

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
                    Console.WriteLine($"[NIVEL UP] {peticion.Nombre} alcanzó el nivel {nivelFinal}. Vida restaurada.");
                }

                using (var conexion = new SqliteConnection(_connectionString))
                {
                    await conexion.OpenAsync(); 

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

                        if (tipoObjeto == (int)TipoItem.Consumible)
                        {
                            transaccion.Rollback();
                            return (false, "No puedes equipar un objeto consumible.");
                        }

                        string columnaUpdate = "";

                        if (tipoObjeto == 1) 
                        {
                            columnaUpdate = "arma_equipada_id";
                        }
                        else if (tipoObjeto == 2) 
                        {
                            columnaUpdate = "pechera_equipada_id";
                        }
                        else if (tipoObjeto == 3) 
                        {
                            columnaUpdate = "anillo_equipado_id";
                        }
                        else
                        {
                            transaccion.Rollback();
                            return (false, "Este tipo de objeto no se puede equipar.");
                        }

                        var cmdEquipar = conexion.CreateCommand();
                        cmdEquipar.Transaction = transaccion;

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

        public (bool Exito, string Mensaje) EntregarManzanaGratis(string nombre)
        {
            string fechaActual = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();

                    using (var transaction = connection.BeginTransaction())
                    {
                       
                        string queryVerificar = @"
                    SELECT Cantidad 
                    FROM Inventario 
                    WHERE Nombre = @nombre AND ItemNombre = 'Manzana';";

                        bool tieneManzanas = false;
                        using (var cmdVerificar = new SqliteCommand(queryVerificar, connection, transaction))
                        {
                            cmdVerificar.Parameters.AddWithValue("@nombre", nombre);
                            var result = cmdVerificar.ExecuteScalar();
                            if (result != null)
                            {
                                tieneManzanas = true;
                            }
                        }

                        string queryInventario;
                        if (tieneManzanas)
                        {
                            queryInventario = @"
                        UPDATE Inventario 
                        SET Cantidad = Cantidad + 1 
                        WHERE PersonajeNombre = @nombre AND ItemNombre = 'Manzana';";
                        }
                        else
                        {

                            queryInventario = @"
                        INSERT INTO Inventario (PersonajeNombre, ItemNombre, Cantidad) 
                        VALUES (@nombre, 'Manzana', 1);";
                        }

                        using (var cmdInv = new SqliteCommand(queryInventario, connection, transaction))
                        {
                            cmdInv.Parameters.AddWithValue("@nombre", nombre);
                            cmdInv.ExecuteNonQuery();
                        }

                        string queryPersonaje = @"
                    UPDATE Personajes 
                    SET ultima_manzana_gratis = @fecha 
                    WHERE Nombre = @nombre;";

                        using (var cmdPer = new SqliteCommand(queryPersonaje, connection, transaction))
                        {
                            cmdPer.Parameters.AddWithValue("@fecha", fechaActual);
                            cmdPer.Parameters.AddWithValue("@nombre", nombre);
                            cmdPer.ExecuteNonQuery();
                        }

                        transaction.Commit();
                  
                        return (true, "¡Has reclamado tu manzana gratis!");
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error al entregar manzana: {ex.Message}");
            }
        }
    }
}