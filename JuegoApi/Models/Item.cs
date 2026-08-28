using JuegoApi.Enums;

namespace JuegoApi.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public TipoItem Tipo { get; set; }
        public int BonoAtaque { get; set; }
        public int BonoDefensa { get; internal set; }
    }
}
