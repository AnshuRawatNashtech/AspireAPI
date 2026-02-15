using Microsoft.EntityFrameworkCore;
using SimpleAPI.ApiService.Models;

namespace SimpleAPI.ApiService.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
       : base(options)
        {
        }

        public DbSet<Product> Items => Set<Product>();
    }
}
