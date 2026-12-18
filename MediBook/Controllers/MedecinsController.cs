using MediBook.Data;
using MediBook.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediBook.Controllers
{
    [Authorize]
    public class MedecinsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public MedecinsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Medecins  (visible par tout le monde)
        public async Task<IActionResult> Index()
        {
            return View(await _context.Medecins.OrderBy(m => m.Nom).ToListAsync());
        }

        // GET: /Medecins/Create  (admin seulement)
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View(new Medecin());
        }

        // POST: /Medecins/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Nom,Prenom,Specialite,Telephone,Email")] Medecin medecin)
        {
            if (await _context.Medecins.AnyAsync(m => m.Email == medecin.Email))
                ModelState.AddModelError("Email", "Cet email est déjà utilisé par un autre médecin.");

            if (!ModelState.IsValid) return View(medecin);

            _context.Medecins.Add(medecin);
            await _context.SaveChangesAsync();

            // Création automatique du compte de connexion du médecin
            await SeedData.CreerUtilisateurAsync(_userManager, medecin.Email!, SeedData.MotDePasseMedecin, "Medecin");

            TempData["Succes"] = $"Médecin ajouté. Compte de connexion : {medecin.Email} / {SeedData.MotDePasseMedecin}";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Medecins/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var medecin = await _context.Medecins.FindAsync(id);
            if (medecin == null) return NotFound();
            return View(medecin);
        }

        // POST: /Medecins/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Prenom,Specialite,Telephone,Email")] Medecin medecin)
        {
            if (id != medecin.Id) return NotFound();
            if (!ModelState.IsValid) return View(medecin);

            _context.Medecins.Update(medecin);
            await _context.SaveChangesAsync();
            TempData["Succes"] = "Médecin modifié avec succès.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Medecins/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var medecin = await _context.Medecins.FindAsync(id);
            if (medecin == null) return NotFound();

            if (await _context.RendezVous.AnyAsync(r => r.MedecinId == id))
            {
                TempData["Erreur"] = "Impossible : ce médecin a des rendez-vous.";
                return RedirectToAction(nameof(Index));
            }

            _context.Medecins.Remove(medecin);
            await _context.SaveChangesAsync();
            TempData["Succes"] = "Médecin supprimé.";
            return RedirectToAction(nameof(Index));
        }
    }
}
