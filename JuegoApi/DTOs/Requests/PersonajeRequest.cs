using System;

namespace JuegoApi.DTOs.Requests
{
    public class PersonajeRequest
    {
        public int Fuerza { get; set; }
        public int Poder { get; set; }
        public int VidaActual { get; set; }
        public int Defensa { get; set; }
    }
}