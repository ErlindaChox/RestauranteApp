using RestauranteApp.Models;

namespace RestauranteApp.Models
{
    public class Platillo
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public Categoria Categoria { get; set; } = new Categoria();
        public decimal Precio { get; set; }
        public override string ToString() => $" {Nombre} (Q{Precio})";
    }
}