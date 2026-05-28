using Microsoft.EntityFrameworkCore;
using ProductCrudApp.Models;

namespace ProductCrudApp.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Product> Products => Set<Product>();
    }
}
