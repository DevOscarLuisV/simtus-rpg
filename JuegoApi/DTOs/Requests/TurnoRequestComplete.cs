namespace JuegoApi.DTOs.Requests
{
    public class TurnoRequestComplete
    {
        public PersonajeRequest Jugador { get; set; }
        public EnemigoRequest Enemigo { get; set; }
    }
}
