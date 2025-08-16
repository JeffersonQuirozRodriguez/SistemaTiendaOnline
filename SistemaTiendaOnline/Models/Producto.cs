using System.ComponentModel.DataAnnotations;

namespace SistemaTiendaOnline.Models
{
    public class Producto
    {
        [Key]
        public int ProductoId { get; set; }
        public required string Nombre { get; set; }
        public double Precio { get; set; }
        public int Stock { get; set; }
        //Relacion Muchos a uno desde el lado del producto
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
        //Muchos productos pueden estar asociados a muchos Proveedores (relación muchos a muchos).
        public ICollection<Proveedor> Proveedores { get; set; } = new List<Proveedor>();
    }
}
