using BiblioApp.Data;
using BiblioApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioApp.Controllers
{
    [Authorize(Roles = "Bibliothecaire")]
    public class BibliothecaireController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BibliothecaireController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(string? recherche)
        {
            var livres = _context.Livres.AsQueryable();

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                livres = livres.Where(l => l.Titre.Contains(recherche)
                    || l.Auteur.Contains(recherche)
                    || (l.ISBN != null && l.ISBN.Contains(recherche)));
            }

            ViewBag.Recherche = recherche;
            return View(await livres.OrderBy(l => l.Titre).ToListAsync());
        }

        public IActionResult Create() => View("~/Views/Livres/Create.cshtml", new Livre());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Titre,Auteur,AnneePublication,ISBN,Disponible,NombreExemplaires,NombreDisponibles")] Livre livre)
        {
            ValiderExemplaires(livre);
            if (!ModelState.IsValid)
                return View("~/Views/Livres/Create.cshtml", livre);

            _context.Livres.Add(livre);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
                return NotFound();

            var livre = await _context.Livres.FindAsync(id.Value);
            return livre is null ? NotFound() : View("~/Views/Livres/Edit.cshtml", livre);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,Titre,Auteur,AnneePublication,ISBN,Disponible,NombreExemplaires,NombreDisponibles")] Livre livre)
        {
            if (id != livre.Id)
                return NotFound();

            ValiderExemplaires(livre);
            if (!ModelState.IsValid)
                return View("~/Views/Livres/Edit.cshtml", livre);

            try
            {
                _context.Livres.Update(livre);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Livres.AnyAsync(l => l.Id == id))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
                return NotFound();

            var livre = await _context.Livres.FirstOrDefaultAsync(l => l.Id == id.Value);
            return livre is null ? NotFound() : View("~/Views/Livres/Delete.cshtml", livre);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var livre = await _context.Livres.FindAsync(id);
            if (livre is not null)
            {
                _context.Livres.Remove(livre);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Emprunts()
        {
            var livres = await _context.Livres
                .Where(l => !l.Disponible || l.NombreDisponibles == 0)
                .OrderBy(l => l.Titre)
                .ToListAsync();

            return View(livres);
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
