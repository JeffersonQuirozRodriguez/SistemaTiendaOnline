using System.ComponentModel.DataAnnotations;

namespace SistemaTiendaOnline.Models
{
    public class Proveedor
    {
        [Key]
        public int ProveedorId { get; set; }
        public required string Nombre { get; set; }
        public int Telefono { get; set; }
        public string? Correo { get; set; }

        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
