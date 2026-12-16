using BiblioApp.Data;
using BiblioApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioApp.Controllers.Api;

[ApiController]
[Route("api/bibliothecaire/emprunts")]
[Tags("Emprunts")]
[Authorize(Roles = "Bibliothecaire,Admin")]
public class EmpruntsApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public EmpruntsApiController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var emprunts = await _context.Emprunts
            .AsNoTracking()
            .Include(e => e.Livre)
            .OrderByDescending(e => e.Id)
            .Select(e => new
            {
                e.Id,
                e.LivreId,
                titre = e.Livre != null ? e.Livre.Titre : null,
                e.EmprunteurEmail,
                e.DateEmprunt,
                e.DateRetourPrevue,
                e.DateRetourEffective
            })
            .ToListAsync();

        return Ok(emprunts);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var emprunt = await _context.Emprunts
            .AsNoTracking()
            .Include(e => e.Livre)
            .Where(e => e.Id == id)
            .Select(e => new
            {
                e.Id,
                e.LivreId,
                titre = e.Livre != null ? e.Livre.Titre : null,
                e.EmprunteurEmail,
                e.DateEmprunt,
                e.DateRetourPrevue,
                e.DateRetourEffective
            })
            .FirstOrDefaultAsync();

        return emprunt is null ? NotFound() : Ok(emprunt);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] EmpruntCreateRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var livre = await _context.Livres.FindAsync(request.LivreId);
        if (livre is null)
            return NotFound(new { message = "Livre introuvable." });

        if (!livre.Disponible || livre.NombreDisponibles <= 0)
            return Conflict(new { message = "Aucun exemplaire disponible pour cet ouvrage." });

        livre.NombreDisponibles -= 1;
        livre.Disponible = livre.NombreDisponibles > 0;

        var emprunt = new Emprunt
        {
            LivreId = livre.Id,
            EmprunteurEmail = request.EmprunteurEmail.Trim(),
            DateEmprunt = DateTime.Today,
            DateRetourPrevue = DateTime.Today.AddDays(request.DureeJours),
            DateRetourEffective = null
        };

        _context.Emprunts.Add(emprunt);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = emprunt.Id }, new
        {
            id = emprunt.Id,
            livreId = emprunt.LivreId,
            titre = livre.Titre,
            emprunteurEmail = emprunt.EmprunteurEmail,
            dateEmprunt = emprunt.DateEmprunt,
            dateRetourPrevue = emprunt.DateRetourPrevue,
            dateRetourEffective = emprunt.DateRetourEffective,
            nombreDisponibles = livre.NombreDisponibles
        });
    }

    [HttpPut("{id:int}/retour")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Retourner(int id)
    {
        var emprunt = await _context.Emprunts
            .Include(e => e.Livre)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (emprunt is null)
            return NotFound(new { message = "Emprunt introuvable." });

        if (emprunt.DateRetourEffective.HasValue)
            return Conflict(new { message = "Le retour est déjà enregistré." });

        emprunt.DateRetourEffective = DateTime.Now;

        if (emprunt.Livre is not null)
        {
            emprunt.Livre.NombreDisponibles = Math.Min(emprunt.Livre.NombreExemplaires, emprunt.Livre.NombreDisponibles + 1);
            emprunt.Livre.Disponible = emprunt.Livre.NombreDisponibles > 0;
        }

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var emprunt = await _context.Emprunts.FindAsync(id);
        if (emprunt is null)
            return NotFound();

        if (!emprunt.DateRetourEffective.HasValue)
            return Conflict(new { message = "Suppression impossible tant que le prêt est en cours." });

        _context.Emprunts.Remove(emprunt);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
