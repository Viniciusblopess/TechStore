using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechStore.Web.Data;
using TechStore.Web.Models;
using TechStore.Web.Models.ViewModels;

namespace TechStore.Web.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = Roles.Admin)]
public class ProductsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? q, bool showInactive = false)
    {
        var query = db.Products.Include(product => product.Category).AsQueryable();
        if (!showInactive) query = query.Where(product => product.IsActive);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(product => product.Name.Contains(q));

        ViewBag.Query = q;
        ViewBag.ShowInactive = showInactive;
        return View(await query.OrderBy(product => product.Name).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await LoadCategoriesAsync();
        return View(new ProductFormViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        await ValidateCategoryAsync(model.CategoryId);
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model.CategoryId);
            return View(model);
        }

        db.Products.Add(new Product
        {
            Name = model.Name.Trim(),
            Description = model.Description.Trim(),
            Price = model.Price,
            StockQuantity = model.StockQuantity,
            CategoryId = model.CategoryId,
            ImageUrl = CleanImageUrl(model.ImageUrl),
            IsActive = model.IsActive,
            CreatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
        TempData["Success"] = "Produto cadastrado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();
        await LoadCategoriesAsync(product.CategoryId);
        return View(ToViewModel(product));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        await ValidateCategoryAsync(model.CategoryId);
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model.CategoryId);
            return View(model);
        }

        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();
        product.Name = model.Name.Trim();
        product.Description = model.Description.Trim();
        product.Price = model.Price;
        product.StockQuantity = model.StockQuantity;
        product.CategoryId = model.CategoryId;
        product.ImageUrl = CleanImageUrl(model.ImageUrl);
        product.IsActive = model.IsActive;
        await db.SaveChangesAsync();

        TempData["Success"] = "Produto atualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var product = await db.Products.Include(item => item.Category).FirstOrDefaultAsync(item => item.Id == id);
        return product is null ? NotFound() : View(product);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();

        var hasSales = await db.OrderItems.AnyAsync(item => item.ProductId == id);
        if (hasSales)
        {
            product.IsActive = false;
            TempData["Success"] = "Produto inativado para preservar o histórico de vendas.";
        }
        else
        {
            db.Products.Remove(product);
            TempData["Success"] = "Produto excluído.";
        }

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategoriesAsync(int? selectedId = null)
    {
        ViewBag.Categories = new SelectList(
            await db.Categories.Where(category => category.IsActive).OrderBy(category => category.Name).ToListAsync(),
            "Id", "Name", selectedId);
    }

    private async Task ValidateCategoryAsync(int categoryId)
    {
        if (!await db.Categories.AnyAsync(category => category.Id == categoryId && category.IsActive))
            ModelState.AddModelError(nameof(ProductFormViewModel.CategoryId), "Selecione uma categoria ativa.");
    }

    private static string? CleanImageUrl(string? imageUrl) => string.IsNullOrWhiteSpace(imageUrl) ? null : imageUrl.Trim();

    private static ProductFormViewModel ToViewModel(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        StockQuantity = product.StockQuantity,
        CategoryId = product.CategoryId,
        ImageUrl = product.ImageUrl,
        IsActive = product.IsActive
    };
}
