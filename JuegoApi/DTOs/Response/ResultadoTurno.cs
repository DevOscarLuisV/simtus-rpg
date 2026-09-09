namespace JuegoApi.DTOs.Response
{
    public class ResultadoTurnoResponse
    {
        public int VidaRestanteEnemigo { get; set; }
        public int VidaRestanteJugador { get; set; }
        public string Mensaje { get; set; }
        public bool BatallaTerminada { get; set; }
        public bool Victoria { get; set; }
        public int DanioAlEnemigo { get; set; }
        public int DanioAlJugador { get; set; }
        public bool EsquivoAtaque { get; set; }
        public bool SubioNivel { get; set; }
        public int NuevoNivel { get; set; }
        public int OroObtenido { get; set; }
        public int ExpObtenida { get; set; }
    }
}
