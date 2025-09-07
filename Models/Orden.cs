using System.Collections.Generic;
using System.Linq;
namespace RestauranteApp.Models
{
    public class Orden
    {
        public List<DetalleOrden> Detalles { get; set; } = new List<DetalleOrden>();
        public decimal Total => Detalles.Sum(d => d.Subtotal);
    }
}