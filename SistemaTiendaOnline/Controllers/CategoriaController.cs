using Microsoft.AspNetCore.Mvc;
using SistemaTiendaOnline.Data;

namespace SistemaTiendaOnline.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : Controller
    {

        private readonly TiendaDbContext _dbContext;

        public CategoriaController(TiendaDbContext tiendaDbContext)
        {
            _dbContext = tiendaDbContext;
        }
        [HttpGet]
        public IActionResult GetAllCategorias() {
            var cateogrias = _dbContext.categorias.ToList();
            return Ok(cateogrias);
        }
        [HttpGet("{id:int}")]
        public IActionResult GetCategoriaById(int id) {
            var categoria = _dbContext.categorias.Find(id);
            if (categoria == null) { 
            return NotFound();
            }
            return Ok(categoria);
        }
    }
}
