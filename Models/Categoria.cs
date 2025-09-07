namespace RestauranteApp.Models
{
    public class Categoria
    {
        public int Id { get; set; } = 0;
        public string Nombre { get; set; } = string.Empty;
        public override string ToString() => Nombre;
    }
}
