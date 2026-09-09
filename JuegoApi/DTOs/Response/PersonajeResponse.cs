using JuegoApi.Models;

namespace JuegoApi.DTOs.Response
{
    public class PersonajeResponse
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public required string Tipo { get; set; }
        public int Nivel { get; set; }
        public int Experiencia { get; set; }
        public int Vida { get; set; }
        public int Pasos { get; set; }
        public int Oro { get; set; }
        public int Fuerza { get; set; }
        public int Agilidad { get; set; }
        public int Defensa { get; set; }
        public int Experiencia_Max { get; set; }
        public string UltimaManzanaGratis { get; set; }

        public Item? ArmaEquipada { get; set; }
        public Item? PecheraEquipada { get; set; }
        public Item? AnilloEquipado { get; set; }
    }
}