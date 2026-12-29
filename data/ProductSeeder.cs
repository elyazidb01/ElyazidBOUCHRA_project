namespace ElyazidBOUCHRA_MVC.data;

using System.Net.Http.Json;
using ElyazidBOUCHRA_MVC.entities;
using Microsoft.EntityFrameworkCore;

public static class ProductSeeder
{
    // Classes qui correspondent au JSON de l'API
    private record ApiResponse(List<ApiProduct> Products);
    private record ApiProduct(string Title, string Description, string Category,
                              decimal Price, int Stock, string Thumbnail);

    public static async Task SeedAsync(MyDbContext db)
    {
        if (await db.Products.AnyAsync()) return; // déjà importés

        using var http = new HttpClient();
        var data = await http.GetFromJsonAsync<ApiResponse>(
            "https://dummyjson.com/products?limit=100");
        if (data is null) return;

        var categories = await db.Categories.ToDictionaryAsync(
            c => c.Name, StringComparer.OrdinalIgnoreCase);

        foreach (var p in data.Products)
        {
            if (!categories.TryGetValue(p.Category, out var cat))
            {
                cat = new Category
                {
                    Name = p.Category,
                    Description = p.Category,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                categories[p.Category] = cat;
            }

            db.Products.Add(new Product
            {
                Name = p.Title,   // la colonne obligatoire qui manquait
                //Title = p.Title,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                Thumbnail = p.Thumbnail,
                Category = cat
            });
        }

        await db.SaveChangesAsync();
    }
}