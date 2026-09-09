using JuegoApi.DTOs.Requests;
using JuegoApi.DTOs.Response;
using System.Collections.Generic;

namespace JuegoApi.Servicios.Interfaces
{
    public interface IInventarioServices
    {
        (bool Exito, string Mensaje) AgregarItem(AgregarItemRequest peticion);

        List<DTOs.Response.ObtenerInventario>? ObtenerInventarioPersonaje(string personajeNombre);

        (bool Exito, string Mensaje) EquiparItem(EquiparRequest request);
        (bool Exito, string Mensaje) DesequiparItem(EquiparRequest request);

        
    }
}