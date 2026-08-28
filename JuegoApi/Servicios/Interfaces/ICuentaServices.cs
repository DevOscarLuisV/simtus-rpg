using JuegoApi.DTOs.Response;

namespace JuegoApi.Servicios.Interfaces
{
    public interface ICuentaServices
    {
        PersonajeResponse? Login(string correo, string password);
    }
}
