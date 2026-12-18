using MediBook.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MediBook.Data
{
    // Remplit la base avec des données de test au premier lancement
    public static class SeedData
    {
        // Mot de passe donné à chaque nouveau compte médecin
        public const string MotDePasseMedecin = "Medecin@123";

        public static async Task InitialiserAsync(IServiceProvider services)
        {
            var db = services.GetRequiredService<ApplicationDbContext>();

            // Crée la base et toutes les tables si elles n'existent pas encore
            await db.Database.EnsureCreatedAsync();

            // Rôles
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            foreach (var role in new[] { "Admin", "Medecin" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Comptes de test
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
            await CreerUtilisateurAsync(userManager, "admin@medibook.ma", "Admin@123", "Admin");
            await CreerUtilisateurAsync(userManager, "secretaire@medibook.ma", "Secret@123", null);

            // Patients de test
            if (!db.Patients.Any())
            {
                db.Patients.AddRange(
                    new Patient { Nom = "El Amrani", Prenom = "Fatima", CIN = "AB123456", DateNaissance = new DateTime(1985, 4, 12), Telephone = "0611111111" },
                    new Patient { Nom = "Tazi", Prenom = "Omar", CIN = "CD789012", DateNaissance = new DateTime(1992, 9, 3), Telephone = "0622222222" },
                    new Patient { Nom = "Berrada", Prenom = "Nadia", CIN = "EF345678", DateNaissance = new DateTime(2015, 1, 20), Telephone = "0633333333" }
                );
                await db.SaveChangesAsync();
            }

            // Un compte de connexion pour chaque médecin
            // Email automatique s'il n'en a pas : prenom.nom@medibook.ma
            await db.Database.ExecuteSqlRawAsync(
                "UPDATE Medecins SET Email = LOWER(REPLACE(Prenom + '.' + Nom, ' ', '')) + '@medibook.ma' " +
                "WHERE Email IS NULL OR Email = ''");

            var medecins = db.Medecins.ToList();

            foreach (var m in medecins)
            {
                await CreerUtilisateurAsync(userManager, m.Email!, MotDePasseMedecin, "Medecin");
            }
        }

        public static async Task CreerUtilisateurAsync(UserManager<IdentityUser> userManager,
            string email, string motDePasse, string? role)
        {
            if (await userManager.FindByEmailAsync(email) != null) return;

            var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            await userManager.CreateAsync(user, motDePasse);

            if (role != null)
                await userManager.AddToRoleAsync(user, role);
        }
    }
}
