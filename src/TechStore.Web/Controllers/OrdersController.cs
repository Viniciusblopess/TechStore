using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechStore.Web.Data;
using TechStore.Web.Models;

namespace TechStore.Web.Controllers;

[Authorize(Roles = Roles.Customer)]
public class OrdersController(ApplicationDbContext db, UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Challenge();

        var orders = await db.Orders
            .Where(order => order.CustomerId == user.Id)
            .OrderByDescending(order => order.CreatedAt)
            .ToListAsync();
        return View(orders);
    }

    public async Task<IActionResult> Details(int id)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Challenge();

        var order = await db.Orders
            .Include(item => item.Items)
            .FirstOrDefaultAsync(item => item.Id == id && item.CustomerId == user.Id);
        return order is null ? NotFound() : View(order);
    }
}
