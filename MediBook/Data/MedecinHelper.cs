using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace MediBook.Data
{
    public static class MedecinHelper
    {
        // Renvoie l'Id du médecin connecté.
        // Renvoie null si l'utilisateur n'est pas un médecin (admin ou secrétaire = voit tout).
        public static async Task<int?> IdMedecinConnecteAsync(ApplicationDbContext db, ClaimsPrincipal user)
        {
            if (!user.IsInRole("Medecin")) return null;

            // Le médecin est retrouvé grâce à son email (= son identifiant de connexion)
            var email = user.Identity?.Name;
            var medecin = await db.Medecins.FirstOrDefaultAsync(m => m.Email == email);

            return medecin?.Id ?? 0; // 0 = aucune fiche trouvée, il ne verra rien
        }
    }
}
