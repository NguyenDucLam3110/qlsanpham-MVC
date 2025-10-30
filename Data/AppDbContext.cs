using Microsoft.EntityFrameworkCore;
using ProductManagementMVC.Models;

namespace ProductManagementMVC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
    }
}