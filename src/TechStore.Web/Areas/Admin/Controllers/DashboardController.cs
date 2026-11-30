using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechStore.Web.Data;
using TechStore.Web.Models;

namespace TechStore.Web.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = Roles.Admin)]
public class DashboardController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.ProductCount = await db.Products.CountAsync(product => product.IsActive);
        ViewBag.LowStockCount = await db.Products.CountAsync(product => product.IsActive && product.StockQuantity <= 5);
        ViewBag.PendingOrderCount = await db.Orders.CountAsync(order => order.Status == OrderStatus.AguardandoPagamento);
        var sales = await db.Orders
            .Where(order => order.Status != OrderStatus.Cancelado)
            .Select(order => order.Total)
            .ToListAsync();
        ViewBag.SalesTotal = sales.Sum();

        return View(await db.Orders
            .Include(order => order.Customer)
            .OrderByDescending(order => order.CreatedAt)
            .Take(8)
            .ToListAsync());
    }
}
