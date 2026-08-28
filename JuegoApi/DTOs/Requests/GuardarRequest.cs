namespace JuegoApi.DTOs.Requests
{
    public class GuardarRequest
    {
        public required string Nombre { get; set; }
        public int Nivel { get; set; }
        public int Oro { get; set; }
        public int Experiencia { get; set; }
        public int Experiencia_Max { get; set; }
        public int Pasos { get; set; }
        public int Fuerza { get; set; }
        public int Agilidad { get; set; }
        public int Defensa { get; set; }
        public int Vida { get; set; }
    }
}
