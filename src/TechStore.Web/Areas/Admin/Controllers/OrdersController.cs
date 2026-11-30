using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechStore.Web.Data;
using TechStore.Web.Models;
using TechStore.Web.Models.ViewModels;

namespace TechStore.Web.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = Roles.Admin)]
public class OrdersController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(OrderStatus? status)
    {
        var query = db.Orders.Include(order => order.Customer).AsQueryable();
        if (status.HasValue) query = query.Where(order => order.Status == status.Value);
        ViewBag.Statuses = Enum.GetValues<OrderStatus>();
        ViewBag.SelectedStatus = status;
        return View(await query.OrderByDescending(order => order.CreatedAt).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await db.Orders
            .Include(item => item.Customer)
            .Include(item => item.Items)
            .FirstOrDefaultAsync(item => item.Id == id);
        if (order is null) return NotFound();

        ViewBag.Statuses = Enum.GetValues<OrderStatus>();
        return View(order);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(UpdateOrderStatusViewModel model)
    {
        var order = await db.Orders.Include(item => item.Items).FirstOrDefaultAsync(item => item.Id == model.OrderId);
        if (order is null) return NotFound();
        if (!Enum.IsDefined(model.Status))
        {
            TempData["Error"] = "Status inválido.";
            return RedirectToAction(nameof(Details), new { id = model.OrderId });
        }
        if (order.Status == OrderStatus.Cancelado && model.Status != OrderStatus.Cancelado)
        {
            TempData["Error"] = "Um pedido cancelado não pode voltar ao fluxo de venda.";
            return RedirectToAction(nameof(Details), new { id = model.OrderId });
        }

        if (model.Status == OrderStatus.Cancelado && order.Status != OrderStatus.Cancelado)
        {
            foreach (var item in order.Items.Where(item => item.ProductId.HasValue))
            {
                var product = await db.Products.FindAsync(item.ProductId!.Value);
                if (product is not null) product.StockQuantity += item.Quantity;
            }
        }

        order.Status = model.Status;
        order.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        TempData["Success"] = "Status do pedido atualizado.";
        return RedirectToAction(nameof(Details), new { id = order.Id });
    }
}
