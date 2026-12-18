using MediBook.Data;
using MediBook.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediBook.Controllers
{
    [Authorize]
    public class PatientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PatientsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Patients  (avec recherche)
        public async Task<IActionResult> Index(string? recherche)
        {
            var patients = _context.Patients.AsQueryable();

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                patients = patients.Where(p => p.Nom.Contains(recherche)
                                            || p.Prenom.Contains(recherche)
                                            || p.CIN.Contains(recherche));
            }

            ViewBag.Recherche = recherche;
            return View(await patients.OrderBy(p => p.Nom).ToListAsync());
        }

        // GET: /Patients/Details/5  (fiche + historique)
        public async Task<IActionResult> Details(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.RendezVous).ThenInclude(r => r.Medecin)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null) return NotFound();
            return View(patient);
        }

        // GET: /Patients/Create
        public IActionResult Create()
        {
            return View(new Patient { DateNaissance = new DateTime(1990, 1, 1) });
        }

        // POST: /Patients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nom,Prenom,CIN,DateNaissance,Telephone,Email")] Patient patient)
        {
            if (await _context.Patients.AnyAsync(p => p.CIN == patient.CIN))
                ModelState.AddModelError("CIN", "Un patient avec ce CIN existe déjà.");

            if (!ModelState.IsValid) return View(patient);

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
            TempData["Succes"] = "Patient ajouté avec succès.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Patients/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();
            return View(patient);
        }

        // POST: /Patients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Prenom,CIN,DateNaissance,Telephone,Email")] Patient patient)
        {
            if (id != patient.Id) return NotFound();

            if (await _context.Patients.AnyAsync(p => p.CIN == patient.CIN && p.Id != patient.Id))
                ModelState.AddModelError("CIN", "Un autre patient a déjà ce CIN.");

            if (!ModelState.IsValid) return View(patient);

            _context.Patients.Update(patient);
            await _context.SaveChangesAsync();
            TempData["Succes"] = "Patient modifié avec succès.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Patients/Delete/5  (réservé à l'admin)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();

            if (await _context.RendezVous.AnyAsync(r => r.PatientId == id))
            {
                TempData["Erreur"] = "Impossible : ce patient a des rendez-vous.";
                return RedirectToAction(nameof(Index));
            }

            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
            TempData["Succes"] = "Patient supprimé.";
            return RedirectToAction(nameof(Index));
        }
    }
}
