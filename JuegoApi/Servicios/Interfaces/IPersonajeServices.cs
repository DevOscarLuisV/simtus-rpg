using JuegoApi.DTOs.Requests;
using JuegoApi.DTOs.Response;
using System.Threading.Tasks;

namespace JuegoApi.Servicios.Interfaces
{
    public interface IPersonajeServices
    {
        (bool Exito, string Mensaje) CrearPersonaje(CrearPersonajeRequest peticion);
        PersonajeResponse? ObtenerPersonaje(string nombre);
        Task<(bool Exito, string Mensaje)> GuardarProgresoAsync(GuardarRequest peticion);
        (bool Exito, string Mensaje) ConsumirComida(ConsumirRequest request);
        (bool Exito, string Mensaje) EquiparItem(EquiparRequest request);
        
    }
}
