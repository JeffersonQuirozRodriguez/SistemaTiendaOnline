using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Tienda.Client.Models;

namespace Tienda.Client.Controllers
{
    public class ProductController : Controller
    {
        private readonly HttpClient httpClient;

        public ProductController(IHttpClientFactory httpClientFactory) {
            httpClient = httpClientFactory.CreateClient();
            httpClient.BaseAddress = new Uri("http://localhost:5295/api");
        }
        public async Task<IActionResult> Indice()
        {
            var reponse = await httpClient.GetAsync("api/Producto");
            if (reponse.IsSuccessStatusCode) {
                var content = await reponse.Content.ReadAsStringAsync();
                var producto = JsonSerializer.Deserialize<IEnumerable<ProductoClient>>(content);
                return View("Indice",producto);
            }
            return View(new List<ProductoClient>());
        }

        public async Task<IActionResult> Create() {
            var response = await httpClient.GetAsync("api/Categoria");
            var categorias = new List<CategoriaClient>();

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                categorias = JsonSerializer.Deserialize<List<CategoriaClient>>(content) ?? new List<CategoriaClient>();
            }

            ViewBag.Categorias = categorias; // Pasamos la lista a la vista
            //Si se te acaba el tiempo del examen entonces solo return View() y quitale el async a este
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductoClient productoClient) {
            if (ModelState.IsValid) { 
                var json = JsonSerializer.Serialize(productoClient);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var reponse = await httpClient.PostAsync("api/Producto", content);
                if (reponse.IsSuccessStatusCode) {
                    return RedirectToAction("Indice");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, ("Error al crear producto"));
                }
            }
            return View(productoClient);
        }

        public async Task<IActionResult> Edit(int id)
        {
            // Obtener el producto
            var responseProduct = await httpClient.GetAsync($"api/Producto/{id}");
            if (!responseProduct.IsSuccessStatusCode) return NotFound();

            var contentProduct = await responseProduct.Content.ReadAsStringAsync();
            var producto = JsonSerializer.Deserialize<ProductoClient>(contentProduct, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            // Obtener las categorías
            var responseCategories = await httpClient.GetAsync("api/Categoria");
            var categorias = new List<CategoriaClient>();
            if (responseCategories.IsSuccessStatusCode)
            {
                var contentCategories = await responseCategories.Content.ReadAsStringAsync();
                categorias = JsonSerializer.Deserialize<List<CategoriaClient>>(contentCategories, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<CategoriaClient>();
            }

            ViewBag.Categorias = categorias;
            return View(producto);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(ProductoClient productoClient)
        {
            if (ModelState.IsValid)
            {
                var json = JsonSerializer.Serialize(productoClient);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await httpClient.PutAsync($"api/Producto/{productoClient.ProductoId}", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Indice");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Error al actualizar el producto");
                }
            }

            // Si hay error, recargar las categorías para el dropdown
            var responseCategories = await httpClient.GetAsync("api/Categoria");
            var categorias = new List<CategoriaClient>();
            if (responseCategories.IsSuccessStatusCode)
            {
                var contentCategories = await responseCategories.Content.ReadAsStringAsync();
                categorias = JsonSerializer.Deserialize<List<CategoriaClient>>(contentCategories, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<CategoriaClient>();
            }
            ViewBag.Categorias = categorias;

            return View(productoClient);
        }

        public async Task<IActionResult> Delete(int id)
        {
            // Obtener el producto desde la API
            var response = await httpClient.GetAsync($"api/Producto/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var content = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(content)) return NotFound();

            var producto = JsonSerializer.Deserialize<ProductoClient>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return View(producto);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await httpClient.DeleteAsync($"api/Producto/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Indice");
            }

            ModelState.AddModelError(string.Empty, "Error al eliminar el producto");
            return RedirectToAction("Indice");
        }

    }
}
