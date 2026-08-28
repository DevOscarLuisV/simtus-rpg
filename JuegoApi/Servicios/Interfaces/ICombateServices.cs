using JuegoApi.DTOs.Requests;
using JuegoApi.DTOs.Response;

namespace JuegoApi.Servicios.Interfaces
{
    public interface ICombateServices
    {
        ResultadoTurno ProcesarTurno(TurnoRequestComplete turno);
    }
}
