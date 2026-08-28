namespace JuegoApi.DTOs.Requests
{
    public class LoginRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
