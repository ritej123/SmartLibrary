using Microsoft.AspNetCore.Identity;

namespace BiblioApp.Data
{
    public static class RoleInitializer
    {
        public static readonly string[] Roles =
            { "Admin", "Bibliothecaire", "Membre", "Lecteur" };

        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            foreach (var roleName in Roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var result = await roleManager.CreateAsync(new IdentityRole(roleName));
                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Création du rôle {roleName} impossible : " +
                            string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
            }
        }
    }
}