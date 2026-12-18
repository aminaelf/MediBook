using MediBook.Data;
using MediBook.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediBook.Controllers
{
    [Authorize]
    public class ConsultationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ConsultationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Consultations
        public async Task<IActionResult> Index()
        {
            var requete = _context.Consultations
                .Include(c => c.RendezVous).ThenInclude(r => r!.Patient)
                .Include(c => c.RendezVous).ThenInclude(r => r!.Medecin)
                .AsQueryable();

            // Un médecin ne voit que ses propres consultations
            var medecinId = await MedecinHelper.IdMedecinConnecteAsync(_context, User);
            if (medecinId != null)
                requete = requete.Where(c => c.RendezVous!.MedecinId == medecinId);

            var consultations = await requete
                .OrderByDescending(c => c.RendezVous!.DateHeure)
                .ToListAsync();

            return View(consultations);
        }

        // GET: /Consultations/Create?rendezVousId=5
        public async Task<IActionResult> Create(int rendezVousId)
        {
            var rdv = await ChargerRendezVous(rendezVousId);
            if (rdv == null) return NotFound();
            if (!await PeutVoir(rdv)) return Forbid();

            // Si la consultation existe déjà, on l'affiche
            if (rdv.Consultation != null)
                return RedirectToAction(nameof(Details), new { id = rdv.Consultation.Id });

            ViewBag.Rdv = rdv;
            return View(new Consultation { RendezVousId = rendezVousId, Prix = 200 });
        }

        // POST: /Consultations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Diagnostic,Ordonnance,Remarques,Prix,RendezVousId")] Consultation consultation)
        {
            var rdv = await ChargerRendezVous(consultation.RendezVousId);
            if (rdv == null) return NotFound();
            if (!await PeutVoir(rdv)) return Forbid();

            if (!ModelState.IsValid)
            {
                ViewBag.Rdv = rdv;
                return View(consultation);
            }

            _context.Consultations.Add(consultation);
            rdv.Statut = StatutRendezVous.Termine; // le rendez-vous est terminé
            await _context.SaveChangesAsync();

            TempData["Succes"] = "Consultation enregistrée.";
            return RedirectToAction(nameof(Details), new { id = consultation.Id });
        }

        // GET: /Consultations/Details/5  (ordonnance imprimable)
        public async Task<IActionResult> Details(int id)
        {
            var consultation = await _context.Consultations
                .Include(c => c.RendezVous).ThenInclude(r => r!.Patient)
                .Include(c => c.RendezVous).ThenInclude(r => r!.Medecin)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (consultation == null) return NotFound();
            if (!await PeutVoir(consultation.RendezVous!)) return Forbid();
            return View(consultation);
        }

        // Admin et secrétaire : tout. Médecin : seulement ses rendez-vous.
        private async Task<bool> PeutVoir(RendezVous rdv)
        {
            var medecinId = await MedecinHelper.IdMedecinConnecteAsync(_context, User);
            return medecinId == null || rdv.MedecinId == medecinId;
        }

        private async Task<RendezVous?> ChargerRendezVous(int id)
        {
            return await _context.RendezVous
                .Include(r => r.Patient)
                .Include(r => r.Medecin)
                .Include(r => r.Consultation)
                .FirstOrDefaultAsync(r => r.Id == id);
        }
    }
}
