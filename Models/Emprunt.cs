using System.ComponentModel.DataAnnotations;

namespace BiblioApp.Models;

public class Emprunt
{
    public int Id { get; set; }

    [Required]
    public int LivreId { get; set; }

    public Livre? Livre { get; set; }

    [Required(ErrorMessage = "L'e-mail de l'emprunteur est obligatoire.")]
    [EmailAddress(ErrorMessage = "Format d'e-mail invalide.")]
    [StringLength(256)]
    [Display(Name = "Emprunteur")]
    public string EmprunteurEmail { get; set; } = string.Empty;

    [Display(Name = "Date d'emprunt")]
    public DateTime DateEmprunt { get; set; } = DateTime.Today;

    [Display(Name = "Date de retour prévue")]
    public DateTime DateRetourPrevue { get; set; } = DateTime.Today.AddDays(14);

    [Display(Name = "Date de retour effective")]
    public DateTime? DateRetourEffective { get; set; }
}
