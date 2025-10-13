using Fridge_Web_API.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Fridge_Web_API.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Fridge> Fridges => Set<Fridge>();
        public DbSet<FridgeModel> FridgeModels => Set<FridgeModel>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<FridgeProduct> FridgeProducts => Set<FridgeProduct>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var models = new List<FridgeModel>
            {
                new FridgeModel { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Samsung CoolX", Year = 2022, Description = "Energy efficient fridge" },
                new FridgeModel { Id = Guid.Parse("11111111-1111-1111-1111-111111111112"), Name = "LG SmartChill", Year = 2021, Description = "WiFi connected smart fridge" },
                new FridgeModel { Id = Guid.Parse("11111111-1111-1111-1111-111111111113"), Name = "Bosch IcePro", Year = 2023, Description = "Top freezer model" },
                new FridgeModel { Id = Guid.Parse("11111111-1111-1111-1111-111111111114"), Name = "Whirlpool FrostFree", Year = 2020, Description = "No frost technology" },
                new FridgeModel { Id = Guid.Parse("11111111-1111-1111-1111-111111111115"), Name = "Haier FreshLine", Year = 2022, Description = "Budget model" }
            };

            var products = new List<Product>()
            {
                new Product { Id = Guid.Parse("22222222-2222-2222-2222-222222222221"), Name = "Milk", DefaultQuantity = 2 },
                new Product { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Eggs", DefaultQuantity = 12 },
                new Product { Id = Guid.Parse("22222222-2222-2222-2222-222222222223"), Name = "Butter", DefaultQuantity = 1 },
                new Product { Id = Guid.Parse("22222222-2222-2222-2222-222222222224"), Name = "Cheese", DefaultQuantity = 2 },
                new Product { Id = Guid.Parse("22222222-2222-2222-2222-222222222225"), Name = "Juice", DefaultQuantity = 3 }
            };

            var fridges = new List<Fridge>
            {
                new Fridge { Id = Guid.Parse("33333333-3333-3333-3333-333333333331"), Name = "Fridge #1", OwnerName = "Owner 1", ModelId = models[0].Id, CreatedAt = new DateTime(2024, 01, 01) },
                new Fridge { Id = Guid.Parse("33333333-3333-3333-3333-333333333332"), Name = "Fridge #2", OwnerName = "Owner 2", ModelId = models[1].Id, CreatedAt = new DateTime(2024, 01, 01) },
                new Fridge { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "Fridge #3", OwnerName = "Owner 3", ModelId = models[2].Id, CreatedAt = new DateTime(2024, 01, 01) },
                new Fridge { Id = Guid.Parse("33333333-3333-3333-3333-333333333334"), Name = "Fridge #4", OwnerName = "Owner 4", ModelId = models[3].Id, CreatedAt = new DateTime(2024, 01, 01) },
                new Fridge { Id = Guid.Parse("33333333-3333-3333-3333-333333333335"), Name = "Fridge #5", OwnerName = "Owner 5", ModelId = models[4].Id, CreatedAt = new DateTime(2024, 01, 01) },
                new Fridge { Id = Guid.Parse("33333333-3333-3333-3333-333333333336"), Name = "Fridge #6", OwnerName = "Owner 6", ModelId = models[0].Id, CreatedAt = new DateTime(2024, 01, 01) },
                new Fridge { Id = Guid.Parse("33333333-3333-3333-3333-333333333337"), Name = "Fridge #7", OwnerName = "Owner 7", ModelId = models[1].Id, CreatedAt = new DateTime(2024, 01, 01) },
                new Fridge { Id = Guid.Parse("33333333-3333-3333-3333-333333333338"), Name = "Fridge #8", OwnerName = "Owner 8", ModelId = models[2].Id, CreatedAt = new DateTime(2024, 01, 01) },
                new Fridge { Id = Guid.Parse("33333333-3333-3333-3333-333333333339"), Name = "Fridge #9", OwnerName = "Owner 9", ModelId = models[3].Id, CreatedAt = new DateTime(2024, 01, 01) },
                new Fridge { Id = Guid.Parse("33333333-3333-3333-3333-333333333340"), Name = "Fridge #10", OwnerName = "Owner 10", ModelId = models[4].Id, CreatedAt = new DateTime(2024, 01, 01) }
            };

            var fridgeProducts = new List<FridgeProduct>
            {
                new FridgeProduct { Id = Guid.Parse("44444444-4444-4444-4444-444444444401"), FridgeId = fridges[0].Id, ProductId = products[0].Id, Quantity = 2 },
                new FridgeProduct { Id = Guid.Parse("44444444-4444-4444-4444-444444444402"), FridgeId = fridges[0].Id, ProductId = products[1].Id, Quantity = 5 },
                new FridgeProduct { Id = Guid.Parse("44444444-4444-4444-4444-444444444403"), FridgeId = fridges[1].Id, ProductId = products[2].Id, Quantity = 1 },
                new FridgeProduct { Id = Guid.Parse("44444444-4444-4444-4444-444444444404"), FridgeId = fridges[2].Id, ProductId = products[3].Id, Quantity = 3 },
                new FridgeProduct { Id = Guid.Parse("44444444-4444-4444-4444-444444444405"), FridgeId = fridges[3].Id, ProductId = products[4].Id, Quantity = 2 },
                new FridgeProduct { Id = Guid.Parse("44444444-4444-4444-4444-444444444406"), FridgeId = fridges[4].Id, ProductId = products[0].Id, Quantity = 4 },
                new FridgeProduct { Id = Guid.Parse("44444444-4444-4444-4444-444444444407"), FridgeId = fridges[5].Id, ProductId = products[1].Id, Quantity = 6 },
                new FridgeProduct { Id = Guid.Parse("44444444-4444-4444-4444-444444444408"), FridgeId = fridges[6].Id, ProductId = products[2].Id, Quantity = 2 },
                new FridgeProduct { Id = Guid.Parse("44444444-4444-4444-4444-444444444409"), FridgeId = fridges[7].Id, ProductId = products[3].Id, Quantity = 5 },
                new FridgeProduct { Id = Guid.Parse("44444444-4444-4444-4444-444444444410"), FridgeId = fridges[8].Id, ProductId = products[4].Id, Quantity = 1 }
            };

            builder.Entity<FridgeModel>().HasData(models);
            builder.Entity<Product>().HasData(products);
            builder.Entity<Fridge>().HasData(fridges);
            builder.Entity<FridgeProduct>().HasData(fridgeProducts);
        }
    }

    public class AppUser : IdentityUser
    {

    }
}
