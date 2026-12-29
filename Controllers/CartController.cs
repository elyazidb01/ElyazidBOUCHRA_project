using System.Net.Http.Json;
using System.Security.Claims;
using ElyazidBOUCHRA_MVC.data;
using ElyazidBOUCHRA_MVC.entities;
using ElyazidBOUCHRA_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElyazidBOUCHRA_MVC.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly MyDbContext _db;
    private readonly IHttpClientFactory _httpFactory;

    public CartController(MyDbContext db, IHttpClientFactory httpFactory)
    {
        _db = db;
        _httpFactory = httpFactory;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var items = await _db.CartItems
            .Where(c => c.UserId == UserId)
            .Select(c => new CartItemViewModel
            {
                Id = c.Id,
                ProductId = c.ProductId,
                Title = c.Title,
                Price = c.Price,
                Thumbnail = c.Thumbnail,
                Quantity = c.Quantity
            })
            .ToListAsync();

        return View(new CartViewModel { Items = items });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId)
    {
        // Le prix vient toujours de l'API, jamais du formulaire (falsifiable)
        var client = _httpFactory.CreateClient("dummyjson");
        var response = await client.GetAsync($"products/{productId}");
        if (!response.IsSuccessStatusCode) return NotFound();

        var product = await response.Content.ReadFromJsonAsync<CartProductDto>();
        if (product is null) return NotFound();

        var item = await _db.CartItems
            .FirstOrDefaultAsync(c => c.UserId == UserId && c.ProductId == productId);

        if ((item?.Quantity ?? 0) >= product.Stock)
        {
            TempData["Message"] = "Stock insuffisant.";
            return RedirectToAction(nameof(Index));
        }

        if (item is null)
        {
            _db.CartItems.Add(new CartItem
            {
                UserId = UserId,
                ProductId = product.Id,
                Title = product.Title,
                Price = product.Price,
                Thumbnail = product.Thumbnail,
                Quantity = 1
            });
        }
        else
        {
            item.Quantity++;
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, int quantity)
    {
        // Filtrer par UserId : personne ne doit modifier le panier d'un autre
        var item = await _db.CartItems.FirstOrDefaultAsync(c => c.Id == id && c.UserId == UserId);
        if (item is null) return NotFound();

        if (quantity <= 0) _db.CartItems.Remove(item);
        else item.Quantity = Math.Min(quantity, 99);

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Remove(int id) => Update(id, 0);
}

public record CartProductDto(int Id, string Title, decimal Price, string Thumbnail, int Stock);