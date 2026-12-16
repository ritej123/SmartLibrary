using System.ComponentModel.DataAnnotations;

namespace BiblioApp.Models;

public class ApiLoginRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class ApiLoginResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
    public string TokenType { get; set; } = "Bearer";
}

public class LivreApiRequest
{
    [Required(ErrorMessage = "Le titre est obligatoire.")]
    [StringLength(200)]
    public string Titre { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'auteur est obligatoire.")]
    [StringLength(150)]
    public string Auteur { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Isbn { get; set; }

    [StringLength(100)]
    public string? Categorie { get; set; }

    [AnneeMax]
    public int? AnneePublication { get; set; }

    [Range(0, int.MaxValue)]
    public int NombreExemplaires { get; set; }

    [Range(0, int.MaxValue)]
    public int NombreDisponibles { get; set; }
}

public class EmpruntCreateRequest
{
    [Required]
    public int LivreId { get; set; }

    [Required]
    [EmailAddress]
    public string EmprunteurEmail { get; set; } = string.Empty;

    [Range(1, 365)]
    public int DureeJours { get; set; } = 14;
}
