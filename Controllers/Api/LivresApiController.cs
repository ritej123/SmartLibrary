using BiblioApp.Data;
using BiblioApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioApp.Controllers.Api;

[ApiController]
[Route("api/bibliothecaire/livres")]
[Tags("Livres")]
[Authorize(Roles = "Bibliothecaire,Admin")]
public class LivresApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public LivresApiController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Livre>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Livre>>> GetAll()
    {
        var livres = await _context.Livres
            .AsNoTracking()
            .OrderBy(l => l.Id)
            .ToListAsync();
        return Ok(livres);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Livre), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Livre>> GetById(int id)
    {
        var livre = await _context.Livres.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
        return livre is null ? NotFound() : Ok(livre);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Livre), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Livre>> Create([FromBody] LivreApiRequest request)
    {
        if (request.NombreDisponibles > request.NombreExemplaires)
        {
            ModelState.AddModelError(
                nameof(request.NombreDisponibles),
                "Le nombre d'exemplaires disponibles ne peut pas dépasser le nombre total d'exemplaires.");
        }

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var livre = new Livre
        {
            Titre = request.Titre.Trim(),
            Auteur = request.Auteur.Trim(),
            ISBN = string.IsNullOrWhiteSpace(request.Isbn) ? null : request.Isbn.Trim(),
            Categorie = string.IsNullOrWhiteSpace(request.Categorie) ? null : request.Categorie.Trim(),
            AnneePublication = request.AnneePublication,
            NombreExemplaires = request.NombreExemplaires,
            NombreDisponibles = request.NombreDisponibles,
            Disponible = request.NombreDisponibles > 0
        };

        _context.Livres.Add(livre);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = livre.Id }, livre);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] LivreApiRequest request)
    {
        if (request.NombreDisponibles > request.NombreExemplaires)
        {
            ModelState.AddModelError(
                nameof(request.NombreDisponibles),
                "Le nombre d'exemplaires disponibles ne peut pas dépasser le nombre total d'exemplaires.");
        }

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var livre = await _context.Livres.FindAsync(id);
        if (livre is null)
            return NotFound();

        livre.Titre = request.Titre.Trim();
        livre.Auteur = request.Auteur.Trim();
        livre.ISBN = string.IsNullOrWhiteSpace(request.Isbn) ? null : request.Isbn.Trim();
        livre.Categorie = string.IsNullOrWhiteSpace(request.Categorie) ? null : request.Categorie.Trim();
        livre.AnneePublication = request.AnneePublication;
        livre.NombreExemplaires = request.NombreExemplaires;
        livre.NombreDisponibles = request.NombreDisponibles;
        livre.Disponible = request.NombreDisponibles > 0;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var livre = await _context.Livres.FindAsync(id);
        if (livre is null)
            return NotFound();

        var hasActiveLoans = await _context.Emprunts.AnyAsync(e => e.LivreId == id && e.DateRetourEffective == null);
        if (hasActiveLoans)
            return Conflict(new { message = "Impossible de supprimer un ouvrage ayant des emprunts en cours." });

        _context.Livres.Remove(livre);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
