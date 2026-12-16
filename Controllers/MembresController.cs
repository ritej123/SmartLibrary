using BiblioApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioApp.Controllers;

[Authorize(Roles = "Admin")]
public class MembresController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public MembresController(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.OrderBy(user => user.Email).ToListAsync();
        var membres = new List<MembreListItemViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            membres.Add(new MembreListItemViewModel
            {
                UserId = user.Id,
                Email = user.Email ?? user.UserName ?? string.Empty,
                Role = string.Join(", ", roles),
                IsLockedOut = await _userManager.IsLockedOutAsync(user)
            });
        }

        return View(membres);
    }

    public async Task<IActionResult> Create()
    {
        await ChargerRolesAsync();
        return View(new MembreCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MembreCreateViewModel model)
    {
        if (!await RoleExisteAsync(model.Role))
            ModelState.AddModelError(nameof(model.Role), "Sélectionnez un rôle valide.");

        if (await _userManager.FindByEmailAsync(model.Email) is not null)
            ModelState.AddModelError(nameof(model.Email), "Cette adresse e-mail est déjà utilisée.");

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Veuillez corriger les erreurs du formulaire.";
            await ChargerRolesAsync();
            return View(model);
        }

        var user = new IdentityUser
        {
            UserName = model.Email,
            Email = model.Email,
            EmailConfirmed = true,
            LockoutEnabled = true
        };

        var createResult = await _userManager.CreateAsync(user, model.Password);
        if (!createResult.Succeeded)
        {
            AjouterErreurs(createResult);
            TempData["ErrorMessage"] = string.Join(" ", createResult.Errors.Select(error => error.Description));
            await ChargerRolesAsync();
            return View(model);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, model.Role);
        if (!roleResult.Succeeded)
        {
            var deleteResult = await _userManager.DeleteAsync(user);
            var errors = roleResult.Errors.Select(error => error.Description).ToList();
            if (!deleteResult.Succeeded)
                errors.AddRange(deleteResult.Errors.Select(error => $"Nettoyage du compte échoué : {error.Description}"));
            TempData["ErrorMessage"] = string.Join(" ", errors);
            await ChargerRolesAsync();
            return View(model);
        }

        TempData["SuccessMessage"] = "Le compte a été créé.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
            return NotFound();

        var roles = await _userManager.GetRolesAsync(user);
        await ChargerRolesAsync();
        return View(new MembreEditViewModel
        {
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            Role = roles.FirstOrDefault() ?? string.Empty
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MembreEditViewModel model)
    {
        if (!await RoleExisteAsync(model.Role))
            ModelState.AddModelError(nameof(model.Role), "Sélectionnez un rôle valide.");

        var user = await _userManager.FindByIdAsync(model.UserId);
        if (user is null)
            return NotFound();

        var existingUser = await _userManager.FindByEmailAsync(model.Email);
        if (existingUser is not null && existingUser.Id != user.Id)
            ModelState.AddModelError(nameof(model.Email), "Cette adresse e-mail est déjà utilisée.");

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Veuillez corriger les erreurs du formulaire.";
            await ChargerRolesAsync();
            return View(model);
        }

        var oldEmail = user.Email;
        var oldUserName = user.UserName;
        user.Email = model.Email;
        user.UserName = model.Email;

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            user.Email = oldEmail;
            user.UserName = oldUserName;
            AjouterErreurs(updateResult);
            TempData["ErrorMessage"] = string.Join(" ", updateResult.Errors.Select(error => error.Description));
            await ChargerRolesAsync();
            return View(model);
        }

        var oldRoles = await _userManager.GetRolesAsync(user);
        var removeResult = await _userManager.RemoveFromRolesAsync(user, oldRoles);
        if (!removeResult.Succeeded)
        {
            TempData["ErrorMessage"] = "L'e-mail a été modifié, mais le rôle n'a pas pu être remplacé : " +
                string.Join(" ", removeResult.Errors.Select(error => error.Description));
            return RedirectToAction(nameof(Index));
        }

        var addResult = await _userManager.AddToRoleAsync(user, model.Role);
        if (!addResult.Succeeded)
        {
            var rollbackResult = await _userManager.AddToRolesAsync(user, oldRoles);
            var errors = addResult.Errors.Select(error => error.Description).ToList();
            if (!rollbackResult.Succeeded)
                errors.AddRange(rollbackResult.Errors.Select(error => $"Restauration des rôles échouée : {error.Description}"));
            TempData["ErrorMessage"] = "L'e-mail a été modifié, mais le rôle n'a pas pu être remplacé : " + string.Join(" ", errors);
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Le compte a été modifié.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        var user = await _userManager.FindByIdAsync(id);
        return user is null ? NotFound() : View(user);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            TempData["ErrorMessage"] = "Le compte demandé n'existe pas.";
            return RedirectToAction(nameof(Index));
        }

        if (user.Id == _userManager.GetUserId(User))
        {
            TempData["ErrorMessage"] = "Vous ne pouvez pas supprimer votre propre compte.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = string.Join(" ", result.Errors.Select(error => error.Description));
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Le compte a été supprimé.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Bloquer(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            TempData["ErrorMessage"] = "Le compte demandé n'existe pas.";
            return RedirectToAction(nameof(Index));
        }

        if (user.Id == _userManager.GetUserId(User))
        {
            TempData["ErrorMessage"] = "Vous ne pouvez pas bloquer votre propre compte.";
            return RedirectToAction(nameof(Index));
        }

        var enableResult = await _userManager.SetLockoutEnabledAsync(user, true);
        if (!enableResult.Succeeded)
            return EchecLockout(enableResult);

        var lockResult = await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
        if (!lockResult.Succeeded)
            return EchecLockout(lockResult);

        var stampResult = await _userManager.UpdateSecurityStampAsync(user);
        if (!stampResult.Succeeded)
            return EchecLockout(stampResult);

        TempData["SuccessMessage"] = "Le compte a été bloqué.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Debloquer(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            TempData["ErrorMessage"] = "Le compte demandé n'existe pas.";
            return RedirectToAction(nameof(Index));
        }

        var unlockResult = await _userManager.SetLockoutEndDateAsync(user, null);
        if (!unlockResult.Succeeded)
            return EchecLockout(unlockResult);

        var resetResult = await _userManager.ResetAccessFailedCountAsync(user);
        if (!resetResult.Succeeded)
            return EchecLockout(resetResult);

        TempData["SuccessMessage"] = "Le compte a été débloqué.";
        return RedirectToAction(nameof(Index));
    }

    private async Task ChargerRolesAsync()
    {
        ViewBag.Roles = await _roleManager.Roles
            .Where(role => role.Name != null)
            .OrderBy(role => role.Name)
            .Select(role => role.Name!)
            .ToListAsync();
    }

    private async Task<bool> RoleExisteAsync(string? roleName)
    {
        return !string.IsNullOrWhiteSpace(roleName) && await _roleManager.RoleExistsAsync(roleName);
    }

    private void AjouterErreurs(IdentityResult result)
    {
        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error.Description);
    }

    private IActionResult EchecLockout(IdentityResult result)
    {
        TempData["ErrorMessage"] = string.Join(" ", result.Errors.Select(error => error.Description));
        return RedirectToAction(nameof(Index));
    }
}
