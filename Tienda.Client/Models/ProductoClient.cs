using System.Text.Json.Serialization;

namespace Tienda.Client.Models
{
    public class ProductoClient
    {
        [JsonPropertyName("productoId")]
        public int ProductoId { get; set; }
        [JsonPropertyName("nombre")]
        public required string Nombre { get; set; } = string.Empty;
        [JsonPropertyName("precio")]
        public double Precio { get; set; }
        [JsonPropertyName("stock")]
        public int Stock { get; set; }
        //Relacion Muchos a uno desde el lado del producto
        [JsonPropertyName("categoriaId")]
        public int CategoriaId { get; set; }
        // Para mostrar el nombre de la categoría
        [JsonPropertyName("categoria")]
        public CategoriaClient? Categoria { get; set; }
    }
}
