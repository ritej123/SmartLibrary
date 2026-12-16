using System.ComponentModel.DataAnnotations;

namespace BiblioApp.Models;

public class AnneeMaxAttribute : ValidationAttribute
{
    public int Min { get; set; } = 1000;

    protected override ValidationResult? IsValid(object? value, ValidationContext ctx)
    {
        if (value is null) return ValidationResult.Success;   // champ facultatif
        var annee = (int)value;
        var max = DateTime.Now.Year;
        return annee >= Min && annee <= max
            ? ValidationResult.Success
            : new ValidationResult($"L'année doit être comprise entre {Min} et {max}.");
    }
}

public class Livre
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le titre est obligatoire.")]
    [StringLength(200)]
    [Display(Name = "Titre")]
    public string Titre { get; set; } = "";

    [Required(ErrorMessage = "L'auteur est obligatoire.")]
    [StringLength(150)]
    [Display(Name = "Auteur")]
    public string Auteur { get; set; } = "";

    [AnneeMax]
    [Display(Name = "Année de publication")]
    public int? AnneePublication { get; set; }

    [StringLength(20)]
    [Display(Name = "ISBN")]
    public string? ISBN { get; set; }

    [StringLength(100)]
    [Display(Name = "Catégorie")]
    public string? Categorie { get; set; }

    [Display(Name = "Disponible au prêt")]
    public bool Disponible { get; set; } = true;

    [Range(0, int.MaxValue, ErrorMessage = "Le nombre total d'exemplaires doit être positif.")]
    [Display(Name = "Nombre total d'exemplaires")]
    public int NombreExemplaires { get; set; } = 1;

    [Range(0, int.MaxValue, ErrorMessage = "Le nombre d'exemplaires disponibles doit être positif.")]
    [Display(Name = "Nombre d'exemplaires disponibles")]
    public int NombreDisponibles { get; set; } = 1;
}
