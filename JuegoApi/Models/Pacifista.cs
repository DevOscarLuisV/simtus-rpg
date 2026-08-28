namespace JuegoApi.Models
{
    public class Pacifista : Personaje
    {

        public Pacifista(string nombre) : base(nombre)
        {
            Fuerza = 0;
            Defensa = 0;
            Agilidad = 0;

        }

        public override void SubirNivel()
        {
            Nivel++;
            Fuerza = 0;
            Defensa = 0;
            Agilidad = 0;
        }

        public override int CalcularDaño()
        {
            int dano = Fuerza;
            return dano;
        }

        public override int ProbabilidadEsquivar()
        {
            int esquive = Defensa;
            return esquive;
        }
    }
}
