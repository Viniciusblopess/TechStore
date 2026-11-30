using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechStore.Web.Data;

namespace TechStore.Web.Controllers;

public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Categories = await db.Categories
            .Where(category => category.IsActive)
            .OrderBy(category => category.Name)
            .ToListAsync();

        var products = await db.Products
            .Include(product => product.Category)
            .Where(product => product.IsActive && product.StockQuantity > 0 && product.Category!.IsActive)
            .OrderByDescending(product => product.CreatedAt)
            .Take(8)
            .ToListAsync();

        return View(products);
    }

    [Route("Home/Error")]
    public IActionResult Error() => View();

    public IActionResult Privacy() => View();

    [Route("Home/StatusCode")]
    public IActionResult StatusCodePage(int code)
    {
        Response.StatusCode = code;
        return View("Error");
    }
}
