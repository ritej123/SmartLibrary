using BiblioApp.Data;
using BiblioApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        public async Task<IActionResult> Index([FromServices] ApplicationDbContext context)
        {
            var dashboard = new AdminDashboardViewModel
            {
                TotalBooks = await context.Livres.CountAsync(),
                TotalMembers = await context.Users.CountAsync(),
                AvailableCopies = await context.Livres.SumAsync(livre => (int?)livre.NombreDisponibles) ?? 0,
                TotalCopies = await context.Livres.SumAsync(livre => (int?)livre.NombreExemplaires) ?? 0,
                LatestBooks = await context.Livres
                    .OrderByDescending(livre => livre.Id)
                    .Take(5)
                    .Select(livre => new AdminDashboardBookViewModel
                    {
                        Title = livre.Titre,
                        Author = livre.Auteur,
                        IsAvailable = livre.Disponible && livre.NombreDisponibles > 0
                    })
                    .ToListAsync(),
                Members = await context.Users
                    .OrderBy(user => user.Email)
                    .Take(5)
                    .Select(user => new AdminDashboardMemberViewModel
                    {
                        Name = user.UserName ?? user.Email ?? "Membre",
                        Email = user.Email ?? string.Empty
                    })
                    .ToListAsync()
            };

            return View(dashboard);
        }
    }
}