using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechStore.Web.Data;
using TechStore.Web.Models;
using TechStore.Web.Models.ViewModels;

namespace TechStore.Web.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = Roles.Admin)]
public class CategoriesController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(bool showInactive = false)
    {
        var query = db.Categories.Include(category => category.Products).AsQueryable();
        if (!showInactive) query = query.Where(category => category.IsActive);
        ViewBag.ShowInactive = showInactive;
        return View(await query.OrderBy(category => category.Name).ToListAsync());
    }

    public IActionResult Create() => View(new CategoryFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        await ValidateUniqueNameAsync(model.Name, null);
        if (!ModelState.IsValid) return View(model);

        db.Categories.Add(new Category
        {
            Name = model.Name.Trim(),
            Description = model.Description?.Trim(),
            IsActive = model.IsActive
        });
        await db.SaveChangesAsync();
        TempData["Success"] = "Categoria cadastrada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var category = await db.Categories.FindAsync(id);
        return category is null ? NotFound() : View(new CategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            IsActive = category.IsActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        await ValidateUniqueNameAsync(model.Name, id);
        if (!ModelState.IsValid) return View(model);

        var category = await db.Categories.FindAsync(id);
        if (category is null) return NotFound();
        category.Name = model.Name.Trim();
        category.Description = model.Description?.Trim();
        category.IsActive = model.IsActive;
        await db.SaveChangesAsync();
        TempData["Success"] = "Categoria atualizada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var category = await db.Categories.Include(item => item.Products).FirstOrDefaultAsync(item => item.Id == id);
        return category is null ? NotFound() : View(category);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await db.Categories.Include(item => item.Products).FirstOrDefaultAsync(item => item.Id == id);
        if (category is null) return NotFound();

        if (category.Products.Count > 0)
        {
            category.IsActive = false;
            foreach (var product in category.Products) product.IsActive = false;
            TempData["Success"] = "Categoria e produtos associados foram inativados para preservar o catálogo e o histórico.";
        }
        else
        {
            db.Categories.Remove(category);
            TempData["Success"] = "Categoria excluída.";
        }

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateUniqueNameAsync(string name, int? currentId)
    {
        var normalized = name.Trim().ToUpper();
        if (await db.Categories.AnyAsync(category => category.Name.ToUpper() == normalized && category.Id != currentId))
            ModelState.AddModelError(nameof(CategoryFormViewModel.Name), "Já existe uma categoria com esse nome.");
    }
}
