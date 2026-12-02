using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WebApplication1.Entities;

namespace WebApplication1.Data
{
    public static class StoreContextSeeding
    {
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        public static async Task SeedAsync(ApplicationDbContext dbContext, string contentRootPath)
        {
            var seedingPath = Path.Combine(contentRootPath, "Data", "Seeding");

            await SeedCategoriesAsync(dbContext, seedingPath);
            await SeedCustomersAsync(dbContext, seedingPath);
            await SeedOrdersAsync(dbContext, seedingPath);
        }

        private static async Task SeedCategoriesAsync(ApplicationDbContext dbContext, string seedingPath)
        {
            if (await dbContext.Categories.AnyAsync())
                return;

            var json = await File.ReadAllTextAsync(Path.Combine(seedingPath, "Categories.json"));
            var categories = JsonSerializer.Deserialize<List<Category>>(json, JsonOptions);

            if (categories is null || categories.Count == 0)
                return;

            await dbContext.Categories.AddRangeAsync(categories);
            await dbContext.SaveChangesAsync();
        }

        private static async Task SeedCustomersAsync(ApplicationDbContext dbContext, string seedingPath)
        {
            if (await dbContext.Customers.AnyAsync())
                return;

            var json = await File.ReadAllTextAsync(Path.Combine(seedingPath, "Customers.json"));
            var seeds = JsonSerializer.Deserialize<List<CustomerSeed>>(json, JsonOptions);

            if (seeds is null || seeds.Count == 0)
                return;

            dbContext.Customers.AddRange(seeds.Select(s => new Customer { Name = s.Name, Email = s.Email }));
            await dbContext.SaveChangesAsync();
        }

        private static async Task SeedOrdersAsync(ApplicationDbContext dbContext, string seedingPath)
        {
            if (await dbContext.Orders.AnyAsync())
                return;

            var json = await File.ReadAllTextAsync(Path.Combine(seedingPath, "Orders.json"));
            var seeds = JsonSerializer.Deserialize<List<OrderSeed>>(json, JsonOptions);

            if (seeds is null || seeds.Count == 0)
                return;

            // Map customer emails to their generated IDs, so the JSON doesn't depend on identity values.
            var customerIdsByEmail = (await dbContext.Customers.ToListAsync())
                .ToDictionary(c => c.Email, c => c.Id, StringComparer.OrdinalIgnoreCase);

            foreach (var seed in seeds)
            {
                if (!customerIdsByEmail.TryGetValue(seed.CustomerEmail, out var customerId))
                    continue;

                dbContext.Orders.Add(new Order { CustomerId = customerId, OrderDate = seed.OrderDate });
            }

            await dbContext.SaveChangesAsync();
        }
    }

    public sealed record CustomerSeed(string Name, string Email);

    public sealed record OrderSeed(string CustomerEmail, DateTime OrderDate);
}
