namespace JuegoApi.DTOs.Requests
{
    public class CrearPersonajeRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string Clase { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; 
    }
} 