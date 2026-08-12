using Microsoft.EntityFrameworkCore;
using MVCAppProject.Models;

namespace MVCAppProject.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }

        public DbSet<Product> Products { get; set; }
    }
}
