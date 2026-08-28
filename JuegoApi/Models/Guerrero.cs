namespace JuegoApi.Models
{
    public class Guerrero : Personaje
    {

        public Guerrero(string nombre) : base(nombre)
        {
            Fuerza = 4;
            Defensa = 3;
            Agilidad = 1;
        }

        public override void SubirNivel()
        {
            Nivel++;
            Fuerza += 1; 
            Defensa += 1;
            Agilidad += 1; 
        }

        public override int CalcularDaño()
        {
            int dano = (Fuerza * 2) + (Agilidad / 2);

            dano += ArmaEquipada?.BonoAtaque ?? 0;

            dano += AnilloEquipado?.BonoAtaque ?? 0;
            return dano;
        }

        public override int ProbabilidadEsquivar()
        {
            int esquive = (Defensa * 2) + (Agilidad / 2);
            return esquive;
        }
    }
}
