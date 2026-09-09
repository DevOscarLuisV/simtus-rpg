namespace JuegoApi.DTOs.Response
{
    public class ItemTienda
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public string Rareza { get; set; }
        public int Precio { get; set; }
        public int Poder { get; set; }
        public int Defensa { get; set; }
        public int GenerarVida { get; set; }
        public string? Descripcion { get; set; }
    }
}
