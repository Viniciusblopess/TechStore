using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechStore.Web.Data;

namespace TechStore.Web.Controllers;

public class ProductsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? q, int? categoryId, decimal? minPrice, decimal? maxPrice, bool inStock = false)
    {
        var query = db.Products
            .Include(product => product.Category)
            .Where(product => product.IsActive && product.Category!.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(product => product.Name.Contains(q) || product.Description.Contains(q));
        if (categoryId.HasValue)
            query = query.Where(product => product.CategoryId == categoryId.Value);
        if (minPrice.HasValue)
            query = query.Where(product => product.Price >= minPrice.Value);
        if (maxPrice.HasValue)
            query = query.Where(product => product.Price <= maxPrice.Value);
        if (inStock)
            query = query.Where(product => product.StockQuantity > 0);

        ViewBag.Categories = new SelectList(
            await db.Categories.Where(category => category.IsActive).OrderBy(category => category.Name).ToListAsync(),
            "Id", "Name", categoryId);
        ViewBag.Query = q;
        ViewBag.CategoryId = categoryId;
        ViewBag.MinPrice = minPrice;
        ViewBag.MaxPrice = maxPrice;
        ViewBag.InStock = inStock;

        return View(await query.OrderBy(product => product.Name).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await db.Products
            .Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.Id == id && item.IsActive && item.Category!.IsActive);

        return product is null ? NotFound() : View(product);
    }
}
