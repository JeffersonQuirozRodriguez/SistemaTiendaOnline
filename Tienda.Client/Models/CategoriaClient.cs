using System.Text.Json.Serialization;

namespace Tienda.Client.Models
{
    public class CategoriaClient
    {
        [JsonPropertyName("categoriaId")]
        public int CategoriaId { get; set; }

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [JsonPropertyName("descripcion")]
        public string Descripcion { get; set; }
    }
}
