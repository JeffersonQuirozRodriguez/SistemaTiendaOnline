using System.ComponentModel.DataAnnotations;

namespace SistemaTiendaOnline.Models
{
    public class Categoria
    {
        [Key]
        public int CategoriaId { get; set; }
        public required string Nombre { get; set; }
        public required string Descripcion {get; set; }
        //Relacion Uno a Muchos
        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
