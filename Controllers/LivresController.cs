using BiblioApp.Data;
using BiblioApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioApp.Controllers
{
    [Authorize] // 1. toute la classe
    public class LivresController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LivresController(ApplicationDbContext context) => _context = context;

        // ---------- Lecture publique ----------
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? q)
        {
            var livres = _context.Livres.AsNoTracking().AsQueryable();
            var query = q?.Trim();

            if (!string.IsNullOrEmpty(query))
            {
                livres = livres.Where(l =>
                    l.Titre.Contains(query) ||
                    l.Auteur.Contains(query) ||
                    (l.ISBN != null && l.ISBN.Contains(query)) ||
                    (l.AnneePublication.HasValue && l.AnneePublication.Value.ToString().Contains(query)));
            }

            ViewData["SearchQuery"] = query;
            return View(await livres.OrderBy(l => l.Titre).ToListAsync());
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var livre = await _context.Livres.FirstOrDefaultAsync(l => l.Id == id);
            return livre == null ? NotFound() : View(livre);
        }

        // ---------- Écriture réservée à l'Admin ----------
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [Bind("Titre,Auteur,AnneePublication,ISBN,Disponible,NombreExemplaires,NombreDisponibles")] Livre livre)
        {
            ValiderExemplaires(livre);
            if (!ModelState.IsValid) return View(livre);

            _context.Add(livre);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var livre = await _context.Livres.FindAsync(id);
            return livre == null ? NotFound() : View(livre);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,Titre,Auteur,AnneePublication,ISBN,Disponible,NombreExemplaires,NombreDisponibles")] Livre livre)
        {
            if (id != livre.Id) return NotFound();
            ValiderExemplaires(livre);
            if (!ModelState.IsValid) return View(livre);

            try
            {
                _context.Update(livre);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Livres.AnyAsync(l => l.Id == id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var livre = await _context.Livres.FirstOrDefaultAsync(l => l.Id == id);
            return livre == null ? NotFound() : View(livre);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var livre = await _context.Livres.FindAsync(id);
            if (livre != null)
            {
                _context.Livres.Remove(livre);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private void ValiderExemplaires(Livre livre)
        {
            if (livre.NombreDisponibles > livre.NombreExemplaires)
            {
                ModelState.AddModelError(
                    nameof(livre.NombreDisponibles),
                    "Le nombre d'exemplaires disponibles ne peut pas dépasser le nombre total d'exemplaires.");
            }
        }
    }
}
