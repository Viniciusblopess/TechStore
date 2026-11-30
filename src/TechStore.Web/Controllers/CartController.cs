using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechStore.Web.Data;
using TechStore.Web.Models;
using TechStore.Web.Models.ViewModels;
using TechStore.Web.Services;

namespace TechStore.Web.Controllers;

public class CartController(
    ApplicationDbContext db,
    CartService cart,
    UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var ids = cart.GetItems();
        var productIds = ids.Keys.ToArray();
        var products = await db.Products
            .Where(product => productIds.Contains(product.Id) && product.IsActive)
            .ToDictionaryAsync(product => product.Id);

        var lines = ids
            .Where(entry => products.ContainsKey(entry.Key))
            .Select(entry =>
            {
                var product = products[entry.Key];
                return new CartLineViewModel
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ImageUrl = product.ImageUrl,
                    Quantity = entry.Value,
                    StockQuantity = product.StockQuantity,
                    UnitPrice = product.Price
                };
            })
            .ToList();

        ViewBag.HasUnavailableItems = lines.Count != ids.Count;
        return View(new CartPageViewModel { Items = lines });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int id, int quantity = 1)
    {
        var product = await db.Products.FirstOrDefaultAsync(item => item.Id == id && item.IsActive);
        if (product is null)
        {
            TempData["Error"] = "Este produto não está mais disponível.";
            return RedirectToAction("Index", "Products");
        }
        if (product.StockQuantity < 1)
        {
            TempData["Error"] = "Este produto está sem estoque no momento.";
            return RedirectToAction("Details", "Products", new { id });
        }

        var items = cart.GetItems();
        var current = items.GetValueOrDefault(id);
        items[id] = Math.Clamp(current + Math.Max(quantity, 1), 1, product.StockQuantity);
        cart.Save(items);
        TempData["Success"] = "Produto adicionado ao carrinho.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(Dictionary<int, int> quantities)
    {
        var updated = new Dictionary<int, int>();
        foreach (var (productId, requestedQuantity) in quantities)
        {
            var product = await db.Products.FirstOrDefaultAsync(item => item.Id == productId && item.IsActive);
            if (product is null || product.StockQuantity == 0) continue;
            updated[productId] = Math.Clamp(requestedQuantity, 1, product.StockQuantity);
        }

        cart.Save(updated);
        TempData["Success"] = "Carrinho atualizado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Remove(int id)
    {
        var items = cart.GetItems();
        items.Remove(id);
        cart.Save(items);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet, Authorize(Roles = Roles.Customer)]
    public async Task<IActionResult> Checkout()
    {
        if (cart.GetItems().Count == 0)
        {
            TempData["Error"] = "Adicione pelo menos um produto antes de finalizar o pedido.";
            return RedirectToAction(nameof(Index));
        }
        await LoadCartForCheckoutAsync();
        return View(new CheckoutViewModel());
    }

    [HttpPost, Authorize(Roles = Roles.Customer), ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var quantities = cart.GetItems();
        if (quantities.Count == 0)
        {
            TempData["Error"] = "O carrinho está vazio.";
            return RedirectToAction(nameof(Index));
        }
        if (!ModelState.IsValid)
        {
            await LoadCartForCheckoutAsync();
            return View(model);
        }

        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var productIds = quantities.Keys.ToArray();
        var products = await db.Products
            .Where(product => productIds.Contains(product.Id) && product.IsActive)
            .ToListAsync();

        if (products.Count != quantities.Count)
        {
            await transaction.RollbackAsync();
            ModelState.AddModelError(string.Empty, "Um ou mais produtos deixaram de estar disponíveis. Revise o carrinho.");
            await LoadCartForCheckoutAsync();
            return View(model);
        }

        var unavailable = products.FirstOrDefault(product => quantities[product.Id] > product.StockQuantity);
        if (unavailable is not null)
        {
            await transaction.RollbackAsync();
            ModelState.AddModelError(string.Empty, $"Estoque insuficiente para {unavailable.Name}. Ajuste a quantidade no carrinho.");
            await LoadCartForCheckoutAsync();
            return View(model);
        }

        var user = await userManager.GetUserAsync(User);
        if (user is null) return Challenge();

        var order = new Order
        {
            CustomerId = user.Id,
            ShippingAddress = model.ShippingAddress.Trim(),
            Status = OrderStatus.AguardandoPagamento,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Items = products.Select(product => new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = quantities[product.Id],
                UnitPrice = product.Price
            }).ToList()
        };

        foreach (var product in products)
            product.StockQuantity -= quantities[product.Id];
        order.Total = order.Items.Sum(item => item.UnitPrice * item.Quantity);

        db.Orders.Add(order);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        cart.Clear();

        TempData["Success"] = $"Pedido #{order.Id} registrado com sucesso.";
        return RedirectToAction("Details", "Orders", new { id = order.Id });
    }

    private async Task LoadCartForCheckoutAsync()
    {
        var ids = cart.GetItems();
        var productIds = ids.Keys.ToArray();
        var products = await db.Products
            .Where(product => productIds.Contains(product.Id) && product.IsActive)
            .ToDictionaryAsync(product => product.Id);
        ViewBag.Cart = new CartPageViewModel
        {
            Items = ids.Where(entry => products.ContainsKey(entry.Key)).Select(entry =>
            {
                var product = products[entry.Key];
                return new CartLineViewModel
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = entry.Value,
                    StockQuantity = product.StockQuantity,
                    UnitPrice = product.Price
                };
            }).ToList()
        };
    }
}
