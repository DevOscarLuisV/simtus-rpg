using JuegoApi.Models;

namespace JuegoApi.Models
{
    public abstract class Personaje
    {
        public int Vida { get; set; }
        public string Nombre { get; set; }
        public int Nivel { get; set; }
        public int Pasos { get; set; }
        public int Oro { get; set; }
        public int Fuerza { get; set; }
        public int Agilidad { get; set; }
        public int Defensa { get; set; }
        public int Experiencia { get; set; }
        public int ExperienciaMax { get; set; }

        public int? ArmaEquipadaId { get; set; }
        public Item ArmaEquipada { get; set; }

        public int? PecheraEquipadaId { get; set; }
        public Item PecheraEquipada { get; set; }

        public int? AnilloEquipadoId { get; set; }
        public Item AnilloEquipado { get; set; }

        public Personaje(string nombre)
        {
            Nombre = nombre;
            Vida = 100;
            Nivel = 1;
            Oro = 0;
            Experiencia = 0;
            ExperienciaMax = 100;
            Pasos = 0;

        }

        public abstract void SubirNivel();

        public abstract int CalcularDaño();

        public abstract int ProbabilidadEsquivar();
        }
}
