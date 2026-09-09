using JuegoApi.DTOs.Requests;
using JuegoApi.DTOs.Response;
using JuegoApi.Servicios.Interfaces;
using Microsoft.Data.Sqlite;
using System.Globalization;

namespace JuegoApi.Servicios.Implementations
{
    public class TiendaServices : ITiendaServices
    {

        private readonly string _connectionString;

        public TiendaServices(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no se encontró.");
        }
        public List<ItemTienda>? ObtenerArticulosTienda()
        {
            try
            {
                using (var conexion = new SqliteConnection(_connectionString))
                {
                    conexion.Open();
                    var cmd = conexion.CreateCommand();
                    cmd.CommandText = @"
                    SELECT 
                        Id, 
                        Nombre, 
                        Tipo, 
                        Rareza, 
                        Precio, 
                        Poder, 
                        Defensa, 
                        GenerarVida, 
                        Descripcion 
                    FROM Tienda;";

                    var articulos = new List<ItemTienda>();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                           
                            articulos.Add(new ItemTienda
                            {
                                Id = Convert.ToInt32(reader[0]),
                                Nombre = reader.GetString(1),
                                Tipo = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                Rareza = reader.IsDBNull(3) ? "Común" : reader.GetString(3),
                                Precio = reader.IsDBNull(4) ? 0 : Convert.ToInt32(reader[4]),
                                Poder = reader.IsDBNull(5) ? 0 : Convert.ToInt32(reader[5]),
                                Defensa = reader.IsDBNull(6) ? 0 : Convert.ToInt32(reader[6]),
                                GenerarVida = reader.IsDBNull(7) ? 0 : Convert.ToInt32(reader[7]),
                                Descripcion = reader.IsDBNull(8) ? null : reader.GetString(8)
                            });
                        }
                    }
                    return articulos;
                }
            }
            catch (Exception ex) 
            {
                Console.WriteLine($"Error al consultar la Tienda: {ex.Message}");
                return new List<ItemTienda>(); 
            }
        }

        public (bool Exito, string Mensaje) ComprarArticulo(ComprarRequest peticion)
        {
            if (string.IsNullOrEmpty(peticion.PersonajeNombre) || string.IsNullOrEmpty(peticion.ItemNombre))
                return (false, "Datos de compra inválidos.");

            using (var conexion = new SqliteConnection(_connectionString))
            {
                conexion.Open();

                using (var transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        var cmdItem = conexion.CreateCommand();
                        cmdItem.Transaction = transaccion;
                        cmdItem.CommandText = "SELECT Precio FROM Tienda WHERE Nombre = $item;";
                        cmdItem.Parameters.AddWithValue("$item", peticion.ItemNombre);
                        var precioObj = cmdItem.ExecuteScalar();

                        if (precioObj == null)
                            return (false, $"El artículo '{peticion.ItemNombre}' no está disponible en la tienda.");

                        int precio = Convert.ToInt32(precioObj);

                        var cmdOro = conexion.CreateCommand();
                        cmdOro.Transaction = transaccion;
                        cmdOro.CommandText = "SELECT oro FROM Personajes WHERE nombre = $nombre;";
                        cmdOro.Parameters.AddWithValue("$nombre", peticion.PersonajeNombre);
                        var oroObj = cmdOro.ExecuteScalar();

                        if (oroObj == null)
                            return (false, $"El personaje '{peticion.PersonajeNombre}' no existe.");

                        int oroActual = Convert.ToInt32(oroObj);

                        if (oroActual < precio)
                            return (false, $"No tienes suficiente oro. Cuesta {precio}🪙 y tienes {oroActual}🪙.");

                        var cmdCobrar = conexion.CreateCommand();
                        cmdCobrar.Transaction = transaccion;
                        cmdCobrar.CommandText = "UPDATE Personajes SET oro = oro - $precio WHERE nombre = $nombre;";
                        cmdCobrar.Parameters.AddWithValue("$precio", precio);
                        cmdCobrar.Parameters.AddWithValue("$nombre", peticion.PersonajeNombre);
                        cmdCobrar.ExecuteNonQuery();

                        var cmdValidarItem = conexion.CreateCommand();
                        cmdValidarItem.Transaction = transaccion;
                        cmdValidarItem.CommandText = "SELECT id_objeto FROM Catalogo_Objetos WHERE nombre = $item;";
                        cmdValidarItem.Parameters.AddWithValue("$item", peticion.ItemNombre);
                        var objetoIdResult = cmdValidarItem.ExecuteScalar();

                        if (objetoIdResult == null)
                        {
                            transaccion.Rollback();
                            return (false, $"El objeto '{peticion.ItemNombre}' no existe en el catálogo.");
                        }

                        long objetoId = Convert.ToInt64(objetoIdResult);

                        var cmdCheck = conexion.CreateCommand();
                        cmdCheck.Transaction = transaccion;
                        cmdCheck.CommandText = "SELECT cantidad FROM Inventario WHERE personaje_nombre = $nombre AND objeto_id = $objetoId;";
                        cmdCheck.Parameters.AddWithValue("$nombre", peticion.PersonajeNombre);
                        cmdCheck.Parameters.AddWithValue("$objetoId", objetoId);
                        var resultadoCheck = cmdCheck.ExecuteScalar();

                        if (resultadoCheck != null)
                        {
                            int cantidadActual = Convert.ToInt32(resultadoCheck);
                            var cmdUpdate = conexion.CreateCommand();
                            cmdUpdate.Transaction = transaccion;
                            cmdUpdate.CommandText = "UPDATE Inventario SET cantidad = $nuevaCantidad WHERE personaje_nombre = $nombre AND objeto_id = $objetoId;";
                            cmdUpdate.Parameters.AddWithValue("$nuevaCantidad", cantidadActual + 1);
                            cmdUpdate.Parameters.AddWithValue("$nombre", peticion.PersonajeNombre);
                            cmdUpdate.Parameters.AddWithValue("$objetoId", objetoId);
                            cmdUpdate.ExecuteNonQuery();
                        }
                        else
                        {
                            var cmdInsert = conexion.CreateCommand();
                            cmdInsert.Transaction = transaccion;
                            cmdInsert.CommandText = @"INSERT INTO Inventario (personaje_nombre, objeto_id, cantidad, equipado) 
                                               VALUES ($nombre, $objetoId, 1, 0);";
                            cmdInsert.Parameters.AddWithValue("$nombre", peticion.PersonajeNombre);
                            cmdInsert.Parameters.AddWithValue("$objetoId", objetoId);
                            cmdInsert.ExecuteNonQuery();
                        }

                        transaccion.Commit();
                        return (true, $"¡Has comprado {peticion.ItemNombre} con éxito!");
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();
                        return (false, $"Error en la transacción: {ex.Message}");
                    }
                }
            }
        }

        public (bool Exito, string Mensaje) EntregarManzanaGratis(string nombre)
        {
            string fechaActual = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();

                    using (var transaction = connection.BeginTransaction())
                    {

                        var cmdValidarTiempo = connection.CreateCommand();
                        cmdValidarTiempo.Transaction = transaction;
                        cmdValidarTiempo.CommandText = "SELECT ultima_manzana_gratis FROM Personajes WHERE nombre = $nombre;";
                        cmdValidarTiempo.Parameters.AddWithValue("$nombre", nombre);

                        var ultimaManzanaResult = cmdValidarTiempo.ExecuteScalar();
                        if (ultimaManzanaResult != null && ultimaManzanaResult != DBNull.Value)
                        {
                            DateTime fechaUltimaManzana;

                            if (DateTime.TryParseExact(ultimaManzanaResult.ToString(), "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaUltimaManzana))
                            {
                                TimeSpan diferencia = DateTime.Now - fechaUltimaManzana;
                                int minutosCooldown = 20;

                                if (diferencia.TotalMinutes < minutosCooldown && diferencia.TotalMinutes >= 0)
                                {
                                    TimeSpan tiempoFaltante = TimeSpan.FromMinutes(minutosCooldown) - diferencia;

                                    int minutosMostrar = (int)tiempoFaltante.TotalMinutes;
                                    int segundosMostrar = tiempoFaltante.Seconds;

                                    return (false, $"Aún no. Vuelve en {minutosMostrar}m y {segundosMostrar}s.");
                                }
                            }
                        }

                        var cmdValidarItem = connection.CreateCommand();
                        cmdValidarItem.Transaction = transaction;
                        cmdValidarItem.CommandText = "SELECT id_objeto FROM Catalogo_Objetos WHERE nombre = 'Manzana';";
                        var objetoIdResult = cmdValidarItem.ExecuteScalar();

                        if (objetoIdResult == null)
                        {
                            return (false, "El objeto 'Manzana' no existe en el catálogo de la base de datos.");
                        }

                        long objetoId = Convert.ToInt64(objetoIdResult);

                        string queryVerificar = @"
                    SELECT cantidad 
                    FROM Inventario 
                    WHERE personaje_nombre = $nombre AND objeto_id = $objetoId;";

                        bool tieneManzanas = false;
                        using (var cmdVerificar = connection.CreateCommand())
                        {
                            cmdVerificar.Transaction = transaction;
                            cmdVerificar.CommandText = queryVerificar;
                            cmdVerificar.Parameters.AddWithValue("$nombre", nombre);
                            cmdVerificar.Parameters.AddWithValue("$objetoId", objetoId);
                            var result = cmdVerificar.ExecuteScalar();

                            if (result != null)
                            {
                                tieneManzanas = true;
                            }
                        }

                        using (var cmdInv = connection.CreateCommand())
                        {
                            cmdInv.Transaction = transaction;
                            if (tieneManzanas)
                            {
                                cmdInv.CommandText = @"
                            UPDATE Inventario 
                            SET cantidad = IFNULL(cantidad, 0) + 1 
                            WHERE personaje_nombre = $nombre AND objeto_id = $objetoId;";
                            }
                            else
                            {
                                cmdInv.CommandText = @"
                            INSERT INTO Inventario (personaje_nombre, objeto_id, cantidad, equipado) 
                            VALUES ($nombre, $objetoId, 1, 0);";
                            }
                            cmdInv.Parameters.AddWithValue("$nombre", nombre);
                            cmdInv.Parameters.AddWithValue("$objetoId", objetoId);
                            cmdInv.ExecuteNonQuery();
                        }

                        string queryPersonaje = @"
                    UPDATE Personajes 
                    SET ultima_manzana_gratis = $fecha 
                    WHERE nombre = $nombre;";

                        using (var cmdPer = connection.CreateCommand())
                        {
                            cmdPer.Transaction = transaction;
                            cmdPer.CommandText = queryPersonaje;
                            cmdPer.Parameters.AddWithValue("$fecha", fechaActual);
                            cmdPer.Parameters.AddWithValue("$nombre", nombre);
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
