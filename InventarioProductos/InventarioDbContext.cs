using Microsoft.EntityFrameworkCore;

namespace InventarioProductos
{
    public class InventarioDbContext : DbContext
    {
        public DbSet<Productos> Productos => Set<Productos>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=(localdb)\\mssqllocaldb;Database=InventarioProductosDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
    }
}