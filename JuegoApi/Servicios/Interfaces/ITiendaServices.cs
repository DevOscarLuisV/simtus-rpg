using JuegoApi.DTOs.Requests;
using JuegoApi.DTOs.Response;

namespace JuegoApi.Servicios.Interfaces
{
    public interface ITiendaServices
    {
        List<ItemTienda>? ObtenerArticulosTienda();
        (bool Exito, string Mensaje) ComprarArticulo(ComprarRequest peticion);
        (bool Exito, string Mensaje) EntregarManzanaGratis(string nombre);
    }
}
