
namespace JuegoApi.DTOs.Requests
{
    public class TurnoRequest
    {
        public string NombrePersonaje { get; set; }
        public EnemigoRequest Enemigo { get; set; }
        public int OroGanado { get; set; }
        public int ExpGanada { get; set; }
    }
}
