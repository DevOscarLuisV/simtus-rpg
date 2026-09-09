namespace JuegoApi.DTOs.Requests
{
    public class ComprarRequest
    {
        public string PersonajeNombre { get; set; } = string.Empty;
        public int ItemId { get; set; }
        public required string ItemNombre { get; set; }
    }
}
