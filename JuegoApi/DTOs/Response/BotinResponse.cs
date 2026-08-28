namespace JuegoApi.DTOs.Response
{
    public class BotinResponse
    {
        public string Tipo { get; set; } = string.Empty;
        public string Mensaje { get; set; } = string.Empty;
        public string? Rareza { get; set; }
        public int Exp { get; set; }
        public int Oro { get; set; }
    }
}