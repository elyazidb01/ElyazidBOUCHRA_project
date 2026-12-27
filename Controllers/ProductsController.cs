using ElyazidBOUCHRA_MVC.data;
using ElyazidBOUCHRA_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class ProductsController : Controller
{
    private readonly MyDbContext _db;
    public ProductsController(MyDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search, string? category)
    {
        var query = _db.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Title.Contains(search));

        if (!string.IsNullOrEmpty(category))
            query = query.Where(p => p.Category.Name == category);

        var vm = new ProductListViewModel
        {
            Search = search,
            Category = category,
            Categories = await _db.Products
                .Select(p => p.Category.Name).Distinct().OrderBy(c => c).ToListAsync(),
            Products = await query.Select(p => new ProductViewModel
            {
                Id = p.Id,
                Title = p.Title,
                Category = p.Category.Name,
                Price = p.Price,
                Thumbnail = p.Thumbnail,
                InStock = p.Stock > 0
            }).ToListAsync()
        };

        return View(vm);
    }
}