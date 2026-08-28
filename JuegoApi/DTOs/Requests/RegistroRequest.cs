namespace JuegoApi.DTOs.Requests
{
    public class RegistroRequest
    {
        public required string Correo { get; set; }
        public required string Contrasena { get; set; }
        public required string Nombre { get; set; }
        public required int Tipo { get; set; }
    
    }
}
