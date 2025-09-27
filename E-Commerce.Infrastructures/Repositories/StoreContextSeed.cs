using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructures.DBContext;
using System.Text.Json;
using ProductType = E_Commerce.Domain.Entities.ProductType;

namespace E_Commerce.Infrastructures.Repositories
{
    public static class StoreContextSeed
    {
        public static async Task SeedAsync(AppDbContext _appDbContext)
        {
            if (!_appDbContext.Brands.Any())
            {
                var brandsData = File.ReadAllText("../E-Commerce.Infrastructures/DataSeed/brands.json");
                var brands = JsonSerializer.Deserialize<List<Brand>>(brandsData);
                if (brands?.Count > 0)
                {
                    _appDbContext.Brands.AddRange(brands);
                    await _appDbContext.SaveChangesAsync();
                    Console.WriteLine($"Loaded {brands.Count} brands from JSON");
                }
            }

            if (!_appDbContext.Types.Any())
            {
                var typeData = File.ReadAllText("../E-Commerce.Infrastructures/DataSeed/types.json");
                var types = JsonSerializer.Deserialize<List<ProductType>>(typeData);
                if (types?.Count > 0)
                {
                    _appDbContext.Types.AddRange(types);
                    await _appDbContext.SaveChangesAsync(); 
                    Console.WriteLine($"Loaded {types.Count} types from JSON");
                }
            }
            if (_appDbContext.Products.Count() == 0)
            {
                var productsData = File.ReadAllText("../E-Commerce.Infrastructures/DataSeed/products.json");
                var products = JsonSerializer.Deserialize<List<Product>>(productsData);

                if (products?.Count > 0)
                {
                    _appDbContext.Products.AddRange(products);
                    await _appDbContext.SaveChangesAsync();
                    Console.WriteLine($"Loaded {products.Count} products from JSON");
                }
            }


        }

    }
}
