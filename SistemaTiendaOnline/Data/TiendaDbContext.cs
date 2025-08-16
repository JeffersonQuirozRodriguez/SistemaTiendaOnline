using Microsoft.EntityFrameworkCore;
using SistemaTiendaOnline.Models;

namespace SistemaTiendaOnline.Data
{
    public class TiendaDbContext : DbContext
    {
        public TiendaDbContext(DbContextOptions<TiendaDbContext> options) : base(options) { }

        public DbSet<Producto> productos { get; set; }
        public DbSet<Proveedor> proveedors { get; set; }
        public DbSet<Categoria> categorias { get; set; }
    }
}
