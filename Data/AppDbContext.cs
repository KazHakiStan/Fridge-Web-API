using Fridge_Web_API.Model;
using Microsoft.EntityFrameworkCore;

namespace Fridge_Web_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Fridge> Fridges => Set<Fridge>();
        public DbSet<FridgeModel> FridgeModels => Set<FridgeModel>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<FridgeProduct> FridgeProducts => Set<FridgeProduct>();
    }
}
