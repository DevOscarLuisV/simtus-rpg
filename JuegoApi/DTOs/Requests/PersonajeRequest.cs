using System;

namespace JuegoApi.DTOs.Requests
{
    public class PersonajeRequest
    {
        public int Fuerza { get; set; }
        public int Poder { get; set; }
        public int VidaActual { get; set; }
        public int Defensa { get; set; }

        public void ComprobarCuracionPorTiempo(string fechaUltimoCombate)
        {
            if (!string.IsNullOrEmpty(fechaUltimoCombate))
            {
                if (DateTime.TryParse(fechaUltimoCombate, out DateTime ultimoCombate))
                {
                    if ((DateTime.Now - ultimoCombate).TotalMinutes >= 5)
                    {
                        VidaActual = 100;
                    }
                }
            }
        }
    }
}