using MediBook.Data;
using MediBook.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MediBook.Controllers
{
    [Authorize]
    public class RendezVousController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RendezVousController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /RendezVous  (filtre optionnel par date)
        public async Task<IActionResult> Index(DateTime? date)
        {
            var rdvs = _context.RendezVous
                .Include(r => r.Patient)
                .Include(r => r.Medecin)
                .Include(r => r.Consultation)
                .AsQueryable();

            if (date.HasValue)
                rdvs = rdvs.Where(r => r.DateHeure.Date == date.Value.Date);

            // Un médecin ne voit que ses propres rendez-vous
            var medecinId = await MedecinHelper.IdMedecinConnecteAsync(_context, User);
            if (medecinId != null)
                rdvs = rdvs.Where(r => r.MedecinId == medecinId);

            ViewBag.Date = date?.ToString("yyyy-MM-dd");
            return View(await rdvs.OrderByDescending(r => r.DateHeure).ToListAsync());
        }

        // GET: /RendezVous/Create
        public async Task<IActionResult> Create()
        {
            await ChargerListes();
            return View(new RendezVous { DateHeure = DateTime.Today.AddDays(1).AddHours(9) });
        }

        // POST: /RendezVous/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DateHeure,DureeMinutes,Motif,PatientId,MedecinId")] RendezVous rdv)
        {
            if (rdv.DateHeure < DateTime.Now)
                ModelState.AddModelError("DateHeure", "La date doit être dans le futur.");

            if (!await PeutGerer(rdv)) return Forbid();

            await VerifierCreneau(rdv);

            if (!ModelState.IsValid)
            {
                await ChargerListes();
                return View(rdv);
            }

            _context.RendezVous.Add(rdv);
            await _context.SaveChangesAsync();
            TempData["Succes"] = "Rendez-vous enregistré avec succès.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /RendezVous/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var rdv = await _context.RendezVous.FindAsync(id);
            if (rdv == null) return NotFound();
            if (!await PeutGerer(rdv)) return Forbid();

            await ChargerListes();
            return View(rdv);
        }

        // POST: /RendezVous/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DateHeure,DureeMinutes,Motif,PatientId,MedecinId,Statut")] RendezVous rdv)
        {
            if (id != rdv.Id) return NotFound();
            if (!await PeutGerer(rdv)) return Forbid();

            if (rdv.Statut != StatutRendezVous.Annule)
                await VerifierCreneau(rdv);

            if (!ModelState.IsValid)
            {
                await ChargerListes();
                return View(rdv);
            }

            _context.RendezVous.Update(rdv);
            await _context.SaveChangesAsync();
            TempData["Succes"] = "Rendez-vous modifié.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /RendezVous/Confirmer/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirmer(int id)
        {
            var rdv = await _context.RendezVous.FindAsync(id);
            if (rdv == null) return NotFound();
            if (!await PeutGerer(rdv)) return Forbid();

            rdv.Statut = StatutRendezVous.Confirme;
            await _context.SaveChangesAsync();
            TempData["Succes"] = "Rendez-vous confirmé.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /RendezVous/Annuler/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Annuler(int id)
        {
            var rdv = await _context.RendezVous.FindAsync(id);
            if (rdv == null) return NotFound();
            if (!await PeutGerer(rdv)) return Forbid();

            rdv.Statut = StatutRendezVous.Annule;
            await _context.SaveChangesAsync();
            TempData["Succes"] = "Rendez-vous annulé.";
            return RedirectToAction(nameof(Index));
        }

        // ---------- Méthodes utilitaires ----------

        // Vérifie les horaires du cabinet et que le médecin est libre
        private async Task VerifierCreneau(RendezVous rdv)
        {
            var debut = rdv.DateHeure;
            var fin = rdv.DateHeure.AddMinutes(rdv.DureeMinutes);

            // Horaires : du lundi au samedi, de 8h à 18h
            if (debut.DayOfWeek == DayOfWeek.Sunday || debut.Hour < 8 || fin > debut.Date.AddHours(18))
            {
                ModelState.AddModelError("DateHeure", "Le cabinet est ouvert du lundi au samedi, de 8h à 18h.");
                return;
            }

            // Les autres rendez-vous du même médecin, le même jour
            var autresRdv = await _context.RendezVous
                .AsNoTracking()
                .Where(r => r.MedecinId == rdv.MedecinId
                         && r.Id != rdv.Id
                         && r.Statut != StatutRendezVous.Annule
                         && r.DateHeure.Date == debut.Date)
                .ToListAsync();

            // Deux créneaux se chevauchent si : debut1 < fin2 ET debut2 < fin1
            bool occupe = autresRdv.Any(r => r.DateHeure < fin && debut < r.DateFin);

            if (occupe)
                ModelState.AddModelError("DateHeure", "Ce médecin a déjà un rendez-vous sur ce créneau.");
        }

        // Remplit les listes déroulantes Patients et Médecins
        private async Task ChargerListes()
        {
            var medecins = _context.Medecins.AsQueryable();

            // Un médecin ne peut choisir que lui-même
            var medecinId = await MedecinHelper.IdMedecinConnecteAsync(_context, User);
            if (medecinId != null)
                medecins = medecins.Where(m => m.Id == medecinId);

            ViewBag.Patients = new SelectList(await _context.Patients.OrderBy(p => p.Nom).ToListAsync(), "Id", "NomComplet");
            ViewBag.Medecins = new SelectList(await medecins.OrderBy(m => m.Nom).ToListAsync(), "Id", "NomComplet");
        }

        // Admin et secrétaire : tous les RDV. Médecin : seulement les siens.
        private async Task<bool> PeutGerer(RendezVous rdv)
        {
            var medecinId = await MedecinHelper.IdMedecinConnecteAsync(_context, User);
            return medecinId == null || rdv.MedecinId == medecinId;
        }
    }
}
