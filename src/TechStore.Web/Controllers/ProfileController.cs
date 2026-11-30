using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechStore.Web.Models;
using TechStore.Web.Models.ViewModels;

namespace TechStore.Web.Controllers;

[Authorize(Roles = Roles.Customer)]
public class ProfileController(UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Challenge();

        return View(new ProfileViewModel
        {
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            CPF = user.CPF,
            PhoneNumber = user.PhoneNumber
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfileViewModel model)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Challenge();

        var cpf = new string(model.CPF.Where(char.IsDigit).ToArray());
        if (await userManager.Users.AnyAsync(other => other.CPF == cpf && other.Id != user.Id))
            ModelState.AddModelError(nameof(model.CPF), "Este CPF já está associado a outra conta.");

        if (!ModelState.IsValid) return View(model);

        user.FullName = model.FullName.Trim();
        user.CPF = cpf;
        user.PhoneNumber = model.PhoneNumber?.Trim();

        var email = model.Email.Trim();
        if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
        {
            var emailResult = await userManager.SetEmailAsync(user, email);
            if (!emailResult.Succeeded)
            {
                foreach (var error in emailResult.Errors) ModelState.AddModelError(nameof(model.Email), error.Description);
                return View(model);
            }
            await userManager.SetUserNameAsync(user, email);
        }

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            foreach (var error in updateResult.Errors) ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        TempData["Success"] = "Dados da conta atualizados.";
        return RedirectToAction(nameof(Index));
    }
}
