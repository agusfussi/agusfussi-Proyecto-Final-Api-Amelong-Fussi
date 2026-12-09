using ApiRestaurantes.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiRestaurantes.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Cada DbSet se guarda en la base como una tabla
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }
    }
}
