using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using JuegoApi.DTOs.Requests;
using JuegoApi.DTOs.Response;
using JuegoApi.Servicios.Interfaces;

namespace JuegoApi.Servicios.Implementations
{
    public class InventarioServices : IInventarioServices
    {
        private readonly string _connectionString;

        public InventarioServices(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no se encontró.");
        }

        public (bool Exito, string Mensaje) AgregarItem(AgregarItemRequest peticion)
        {
            if (string.IsNullOrEmpty(peticion.PersonajeNombre))
                return (false, "El nombre del personaje está vacío.");

            if (peticion.ItemNombre == "Desconocido")
                return (true, "Objeto desconocido ignorado. No se guarda en BD.");

            try
            {
                using (var conexion = new SqliteConnection(_connectionString))
                {
                    conexion.Open();

                    using (var pragmaCmd = conexion.CreateCommand())
                    {
                        pragmaCmd.CommandText = "PRAGMA foreign_keys = ON;";
                        pragmaCmd.ExecuteNonQuery();
                    }

                    var cmdValidarPj = conexion.CreateCommand();
                    cmdValidarPj.CommandText = "SELECT COUNT(1) FROM Personajes WHERE nombre = $nombre;";
                    cmdValidarPj.Parameters.AddWithValue("$nombre", peticion.PersonajeNombre);

                    if (Convert.ToInt64(cmdValidarPj.ExecuteScalar()) == 0)
                        return (false, $"El personaje '{peticion.PersonajeNombre}' no existe.");

                    var cmdValidarItem = conexion.CreateCommand();
                    cmdValidarItem.CommandText = "SELECT id_objeto FROM Catalogo_Objetos WHERE nombre = $item;";
                    cmdValidarItem.Parameters.AddWithValue("$item", peticion.ItemNombre);
                    var objetoIdResult = cmdValidarItem.ExecuteScalar();

                    if (objetoIdResult == null)
                        return (false, $"El objeto '{peticion.ItemNombre}' no existe en el catálogo.");

                    long objetoId = Convert.ToInt64(objetoIdResult);

                    var cmdCheck = conexion.CreateCommand();
                    cmdCheck.CommandText = "SELECT cantidad FROM Inventario WHERE personaje_nombre = $nombre AND objeto_id = $objetoId;";
                    cmdCheck.Parameters.AddWithValue("$nombre", peticion.PersonajeNombre);
                    cmdCheck.Parameters.AddWithValue("$objetoId", objetoId);
                    var resultado = cmdCheck.ExecuteScalar();

                    if (resultado != null)
                    {
                        int cantidadActual = Convert.ToInt32(resultado);
                        var cmdUpdate = conexion.CreateCommand();
                        cmdUpdate.CommandText = "UPDATE Inventario SET cantidad = $nuevaCantidad WHERE personaje_nombre = $nombre AND objeto_id = $objetoId;";
                        cmdUpdate.Parameters.AddWithValue("$nuevaCantidad", cantidadActual + 1);
                        cmdUpdate.Parameters.AddWithValue("$nombre", peticion.PersonajeNombre);
                        cmdUpdate.Parameters.AddWithValue("$objetoId", objetoId);
                        cmdUpdate.ExecuteNonQuery();

                        return (true, $"Se ha añadido otro(a) {peticion.ItemNombre} a tu inventario.");
                    }
                    else
                    {
                        var cmdInsert = conexion.CreateCommand();
                        cmdInsert.CommandText = @"INSERT INTO Inventario (personaje_nombre, objeto_id, cantidad, equipado) 
                                                  VALUES ($nombre, $objetoId, 1, 0);";
                        cmdInsert.Parameters.AddWithValue("$nombre", peticion.PersonajeNombre);
                        cmdInsert.Parameters.AddWithValue("$objetoId", objetoId);
                        cmdInsert.ExecuteNonQuery();

                        return (true, $"¡Nuevo objeto descubierto! {peticion.ItemNombre} guardado en el inventario.");
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error en la DB: {ex.Message}");
            }
        }

        public List<ObtenerInventario>? ObtenerInventarioPersonaje(string personajeNombre)
        {
            try
            {
                using (var conexion = new SqliteConnection(_connectionString))
                {
                    conexion.Open();
                    var cmd = conexion.CreateCommand();
                    cmd.CommandText = @"
                    SELECT 
                        i.id, 
                        c.nombre as itemNombre, 
                        c.tipo,
                        c.rareza, 
                        i.cantidad, 
                        c.poder, 
                        c.defensa, 
                        c.vida,
                        i.equipado 
                    FROM Inventario i
                    JOIN Catalogo_Objetos c ON i.objeto_id = c.id_objeto
                    WHERE i.personaje_nombre = $nombre;";

                    cmd.Parameters.AddWithValue("$nombre", personajeNombre);
                    var inventario = new List<ObtenerInventario>();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            inventario.Add(new ObtenerInventario
                            {
                                Id = Convert.ToInt32(reader[0]),
                                ItemNombre = reader.GetString(1),
                                Tipo = reader.IsDBNull(2) ? 0 : Convert.ToInt32(reader[2]),
                                Rareza = reader.IsDBNull(3) ? "Común" : reader.GetString(3),
                                Cantidad = Convert.ToInt32(reader[4]),
                                Poder = reader.IsDBNull(5) ? 0 : Convert.ToInt32(reader[5]),
                                Defensa = reader.IsDBNull(6) ? 0 : Convert.ToInt32(reader[6]),
                                GenerarVida = reader.IsDBNull(7) ? 0 : Convert.ToInt32(reader[7]),
                                Equipado = !reader.IsDBNull(8) && (Convert.ToInt32(reader[8]) == 1)
                            });
                        }
                    }
                    return inventario;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en Inventario: {ex.Message}");
                return new List<ObtenerInventario>();
            }
        }

        public (bool Exito, string Mensaje) EquiparItem(EquiparRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.PersonajeNombre) || request.ItemId <= 0)
                return (false, "Datos de equipamiento inválidos.");

            using (var conexion = new SqliteConnection(_connectionString))
            {
                conexion.Open();
                using (var transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        var cmdInfo = conexion.CreateCommand();
                        cmdInfo.Transaction = transaccion;
                        cmdInfo.CommandText = @"
                        SELECT c.tipo, c.id_objeto 
                        FROM Inventario i
                        JOIN Catalogo_Objetos c ON i.objeto_id = c.id_objeto
                        WHERE i.id = $itemId AND i.personaje_nombre = $nombre;";

                        cmdInfo.Parameters.AddWithValue("$itemId", request.ItemId);
                        cmdInfo.Parameters.AddWithValue("$nombre", request.PersonajeNombre);

                        int tipoObjeto = 0;
                        int idObjetoCatalogo = 0;

                        using (var reader = cmdInfo.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                tipoObjeto = Convert.ToInt32(reader[0]);
                                idObjetoCatalogo = Convert.ToInt32(reader[1]);
                            }
                            else
                            {
                                transaccion.Rollback();
                                return (false, "No se encontró el ítem especificado en tu inventario.");
                            }
                        }

                        string columnaPj = tipoObjeto switch
                        {
                            1 => "arma_equipada_id",
                            2 => "pechera_equipada_id",
                            3 => "anillo_equipado_id",
                            _ => null
                        };

                        if (columnaPj == null)
                        {
                            transaccion.Rollback();
                            return (false, $"Este objeto no se puede equipar. Tipo: {tipoObjeto}");
                        }

                        var cmdDeseq = conexion.CreateCommand();
                        cmdDeseq.Transaction = transaccion;
                        cmdDeseq.CommandText = @"
                        UPDATE Inventario SET equipado = 0 
                        WHERE personaje_nombre = $nombre AND equipado = 1 
                        AND objeto_id IN (SELECT id_objeto FROM Catalogo_Objetos WHERE tipo = $tipo);";
                        cmdDeseq.Parameters.AddWithValue("$nombre", request.PersonajeNombre);
                        cmdDeseq.Parameters.AddWithValue("$tipo", tipoObjeto);
                        cmdDeseq.ExecuteNonQuery();

                        var cmdEq = conexion.CreateCommand();
                        cmdEq.Transaction = transaccion;
                        cmdEq.CommandText = "UPDATE Inventario SET equipado = 1 WHERE id = $itemId;";
                        cmdEq.Parameters.AddWithValue("$itemId", request.ItemId);
                        cmdEq.ExecuteNonQuery();

                        var cmdPj = conexion.CreateCommand();
                        cmdPj.Transaction = transaccion;
                        cmdPj.CommandText = $"UPDATE Personajes SET {columnaPj} = $idObjeto WHERE nombre = $nombre;";
                        cmdPj.Parameters.AddWithValue("$idObjeto", idObjetoCatalogo);
                        cmdPj.Parameters.AddWithValue("$nombre", request.PersonajeNombre);
                        cmdPj.ExecuteNonQuery();

                        transaccion.Commit();
                        return (true, "¡Has equipado el objeto con éxito!");
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();
                        return (false, $"Error de Base de Datos: {ex.Message}");
                    }
                }
            }
        }

        public (bool Exito, string Mensaje) DesequiparItem(EquiparRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.PersonajeNombre) || request.ItemId <= 0)
                return (false, "Datos de desequipamiento inválidos.");

            using (var conexion = new SqliteConnection(_connectionString))
            {
                conexion.Open();
                using (var transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        var cmdInfo = conexion.CreateCommand();
                        cmdInfo.Transaction = transaccion;
                        cmdInfo.CommandText = @"
                        SELECT c.tipo 
                        FROM Inventario i
                        JOIN Catalogo_Objetos c ON i.objeto_id = c.id_objeto
                        WHERE i.id = $itemId AND i.personaje_nombre = $nombre;";
                        cmdInfo.Parameters.AddWithValue("$itemId", request.ItemId);
                        cmdInfo.Parameters.AddWithValue("$nombre", request.PersonajeNombre);

                        var result = cmdInfo.ExecuteScalar();
                        if (result == null)
                        {
                            transaccion.Rollback();
                            return (false, "No se encontró el ítem a desequipar.");
                        }

                        int tipoObjeto = Convert.ToInt32(result);
                        string columnaPj = tipoObjeto switch
                        {
                            1 => "arma_equipada_id",
                            2 => "pechera_equipada_id",
                            3 => "anillo_equipado_id",
                            _ => null
                        };

                        var cmdInv = conexion.CreateCommand();
                        cmdInv.Transaction = transaccion;
                        cmdInv.CommandText = "UPDATE Inventario SET equipado = 0 WHERE id = $itemId AND personaje_nombre = $nombre;";
                        cmdInv.Parameters.AddWithValue("$itemId", request.ItemId);
                        cmdInv.Parameters.AddWithValue("$nombre", request.PersonajeNombre);
                        cmdInv.ExecuteNonQuery();

                        if (columnaPj != null)
                        {
                            var cmdPj = conexion.CreateCommand();
                            cmdPj.Transaction = transaccion;
                            cmdPj.CommandText = $"UPDATE Personajes SET {columnaPj} = NULL WHERE nombre = $nombre;";
                            cmdPj.Parameters.AddWithValue("$nombre", request.PersonajeNombre);
                            cmdPj.ExecuteNonQuery();
                        }

                        transaccion.Commit();
                        return (true, "¡Objeto desequipado con éxito!");
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();
                        return (false, $"Error al desequipar: {ex.Message}");
                    }
                }
            }
        }
    }
}