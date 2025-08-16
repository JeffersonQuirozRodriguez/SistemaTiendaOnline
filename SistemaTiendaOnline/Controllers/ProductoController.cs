using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaTiendaOnline.Data;
using SistemaTiendaOnline.DTOs;
using SistemaTiendaOnline.Models;

namespace SistemaTiendaOnline.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : Controller
    {
        private readonly TiendaDbContext _dbContext;

        public ProductoController(TiendaDbContext tiendaDbContext)
        {
            _dbContext = tiendaDbContext;
        }

        [HttpGet]
        public IActionResult GetAllProducts() {
            var product = _dbContext.productos.Include(l => l.Categoria).ToList();
            return Ok(product);
        }
        [HttpGet("{id:int}")]
        public IActionResult GetProductById(int id)
        {
            var product = _dbContext.productos.Include(l => l.Categoria).FirstOrDefault(p => p.ProductoId == id);
            return Ok(product);
        }

        [HttpPost]
        public IActionResult CreateProduct([FromBody] ProductoDTO productoDTO) {
            if (productoDTO == null) {
                return NotFound();
            }
            //validar que la categoria existe
            var categoria = _dbContext.categorias.Find(productoDTO.CategoriaId);
            if (categoria == null) {
                return NotFound("No se ha encontrado la categoria");
            }
            var producto = new Producto()
            {
                Nombre = productoDTO.Nombre,
                Precio = productoDTO.Precio,
                Stock = productoDTO.Stock,
                CategoriaId = productoDTO.CategoriaId
            };
            _dbContext.productos.Add(producto);
            _dbContext.SaveChanges();
            return Ok(producto);
        }
        [HttpPut("{id:int}")]
        public IActionResult EditProduct(int id, ProductoDTO productoDTO) {

            var producto = _dbContext.productos.Find(id);
            if (producto == null) {
                return NotFound();
            }
            var categoria = _dbContext.categorias.Find(productoDTO.CategoriaId);
            if (categoria == null) {
                return NotFound();
            }
            producto.Nombre = productoDTO.Nombre;
            producto.Precio = productoDTO.Precio;
            producto.Categoria = categoria;

            _dbContext.productos.Update(producto);
            _dbContext.SaveChanges();
            return Ok(productoDTO);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteProduct(int id) {
            var producto = _dbContext.productos.Find(id);
            if (producto == null) { return NotFound(); }
            _dbContext.productos.Remove(producto);
            _dbContext.SaveChanges();
            return Ok();
        }

    }
}
