using System;
using System.Text.Json;
using Core.Entities;

namespace Infrastructure.Data;

public class StoreContextSeed
{
    public static async Task SeedAsync(StoreContext context)
    {
        if (!context.Products.Any())
        {
            // The seed files ship next to the app (see API.csproj); the ../ path keeps `dotnet run` from API/ working.
            var seedPath = Path.Combine(AppContext.BaseDirectory, "SeedData", "products.json");
            if (!File.Exists(seedPath))
            {
                seedPath = Path.Combine("..", "Infrastructure", "Data", "SeedData", "products.json");
            }

            var productsData = await File.ReadAllTextAsync(seedPath);

            var products = JsonSerializer.Deserialize<List<Product>>(productsData);

            if (products == null) return;

            context.Products.AddRange(products);

            await context.SaveChangesAsync();
        }
    }
}
