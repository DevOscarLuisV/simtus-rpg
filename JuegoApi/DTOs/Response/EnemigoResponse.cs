
namespace JuegoApi.DTOs.Response
{
    public class EnemigoResponse
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public string Nombre { get; set; }
        public int VidaMaxima { get; set; }
        public int VidaActual { get; set; }
        public int DañoBase { get; set; }
        public int Defensa { get; set; }
        public int ExpRecompensa { get; set; }
        public int OroRecompensa { get; set; }
    }
}