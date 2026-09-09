using JuegoApi.DTOs.Requests;
using JuegoApi.DTOs.Response;

namespace JuegoApi.Servicios.Interfaces
{
    public interface IBatallaServices
    {
        EnemigoResponse BuscarEnemigoBalanceado(string nombrePersonaje);
        ResultadoTurnoResponse ProcesarAtaque(TurnoRequest peticion);
    }
}