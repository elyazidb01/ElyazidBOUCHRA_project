using ElyazidBOUCHRA_MVC.data;
using ElyazidBOUCHRA_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class HomeController : Controller
{
    private readonly MyDbContext _db;
    public HomeController(MyDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var vm = new HomeViewModel
        {
            Categories = await _db.Products
                .Select(p => p.Category.Name).Distinct().OrderBy(c => c).ToListAsync(),

            Featured = await _db.Products
                .AsNoTracking()
                .OrderByDescending(p => p.Id)
                .Take(8)
                .Select(p => new ProductViewModel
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