using BiblioApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BiblioApp.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            await CreateUserAsync(userManager, "admin@biblioapp.local", "Admin@123456", "Admin", "Bibliothecaire");
            await CreateUserAsync(userManager, "biblio@biblioapp.local", "Biblio@123456", "Bibliothecaire");
            await CreateUserAsync(userManager, "membre@biblioapp.local", "Membre@123456", "Membre");
            await CreateUserAsync(userManager, "lecteur@biblioapp.local", "Lecteur@123456", "Lecteur");
        }

        private static async Task CreateUserAsync(
            UserManager<IdentityUser> userManager, string email, string password, params string[] roles)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    LockoutEnabled = true
                };

                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Création de {email} impossible : " +
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
            else if (!await userManager.CheckPasswordAsync(user, password))
            {
                var token = await userManager.GeneratePasswordResetTokenAsync(user);
                var result = await userManager.ResetPasswordAsync(user, token, password);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Mise à jour du mot de passe de démonstration de {email} impossible : " +
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }

            if (!user.LockoutEnabled)
            {
                var lockoutResult = await userManager.SetLockoutEnabledAsync(user, true);
                if (!lockoutResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Activation du verrouillage pour {email} impossible : " +
                        string.Join(", ", lockoutResult.Errors.Select(e => e.Description)));
                }
            }

            foreach (var role in roles)
            {
                if (!await userManager.IsInRoleAsync(user, role))
                {
                    var result = await userManager.AddToRoleAsync(user, role);
                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Affectation du rôle {role} à {email} impossible : " +
                            string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
            }
        }

        public static async Task SeedLivresAsync(IServiceProvider serviceProvider)
        {
            var db = serviceProvider.GetRequiredService<ApplicationDbContext>();

            var livresDeDemo = new[]
            {
                new Livre { Titre = "Le Petit Prince", Auteur = "Antoine de Saint-Exupéry", ISBN = "978-2-07-061275-8", Categorie = "Conte", AnneePublication = 1943, NombreExemplaires = 3, NombreDisponibles = 3, Disponible = true },
                new Livre { Titre = "L'Étranger", Auteur = "Albert Camus", ISBN = "978-2-07-036002-4", Categorie = "Roman", AnneePublication = 1942, NombreExemplaires = 2, NombreDisponibles = 2, Disponible = true },
                new Livre { Titre = "Les Misérables", Auteur = "Victor Hugo", ISBN = "978-2-253-09623-7", Categorie = "Classique", AnneePublication = 1862, NombreExemplaires = 2, NombreDisponibles = 2, Disponible = true }
            };

            foreach (var demo in livresDeDemo)
            {
                var existing = await db.Livres.FirstOrDefaultAsync(l => l.Titre == demo.Titre && l.Auteur == demo.Auteur);
                if (existing == null)
                {
                    db.Livres.Add(demo);
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(existing.Categorie))
                        existing.Categorie = demo.Categorie;
                    if (string.IsNullOrWhiteSpace(existing.ISBN))
                        existing.ISBN = demo.ISBN;
                }
            }

            var livresSansExemplaires = await db.Livres
                .Where(l => l.NombreExemplaires == 0)
                .ToListAsync();
            foreach (var livre in livresSansExemplaires)
            {
                livre.NombreExemplaires = 1;
                livre.NombreDisponibles = 1;
                livre.Disponible = true;
            }

            await db.SaveChangesAsync();
        }
    }
}
