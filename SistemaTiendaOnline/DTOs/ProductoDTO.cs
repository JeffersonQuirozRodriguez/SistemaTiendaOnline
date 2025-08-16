using SistemaTiendaOnline.Models;

namespace SistemaTiendaOnline.DTOs
{
    public class ProductoDTO
    {
        public required string Nombre { get; set; }
        public double Precio { get; set; }
        public int Stock { get; set; }
        //Relacion Muchos a uno desde el lado del producto
        public int CategoriaId { get; set; }

    }
}
