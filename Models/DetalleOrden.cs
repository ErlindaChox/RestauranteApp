namespace RestauranteApp.Models
{
    public class DetalleOrden
    {
        public Platillo Platillo { get; set; } = new Platillo();
        public int Cantidad { get; set; }
        public decimal Subtotal => (Platillo?.Precio ?? 0m) * Cantidad;
    }
}
