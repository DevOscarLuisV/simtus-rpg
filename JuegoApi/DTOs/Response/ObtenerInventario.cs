namespace JuegoApi.DTOs.Response
{
    public class ObtenerInventario
    {
        public int Id { get; set; }
        public string ItemNombre { get; set; } = string.Empty;
        public int Tipo { get; set; }
        public string Rareza { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public int Poder { get; set; }
        public int Defensa { get; set; }
        public int GenerarVida { get; set; }
        public bool Equipado { get; set; }
    }
}