using MediBook.Data;
using MediBook.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediBook.Controllers
{
    [Authorize] // il faut être connecté
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Tableau de bord
        public async Task<IActionResult> Index()
        {
            var aujourdhui = DateTime.Today;
            var debutMois = new DateTime(aujourdhui.Year, aujourdhui.Month, 1);

            var rdvs = _context.RendezVous.AsQueryable();
            var consultations = _context.Consultations.AsQueryable();

            // Si c'est un médecin : il ne voit que SES rendez-vous et SES consultations
            var medecinId = await MedecinHelper.IdMedecinConnecteAsync(_context, User);
            if (medecinId != null)
            {
                rdvs = rdvs.Where(r => r.MedecinId == medecinId);
                consultations = consultations.Where(c => c.RendezVous!.MedecinId == medecinId);
                ViewBag.NomMedecin = (await _context.Medecins.FindAsync(medecinId))?.NomComplet;
            }

            ViewBag.NbPatients = await _context.Patients.CountAsync();
            ViewBag.NbMedecins = await _context.Medecins.CountAsync();
            ViewBag.NbRdvAujourdhui = await rdvs
                .CountAsync(r => r.DateHeure.Date == aujourdhui && r.Statut != StatutRendezVous.Annule);
            ViewBag.RecetteMois = await consultations
                .Where(c => c.RendezVous!.DateHeure >= debutMois)
                .SumAsync(c => (decimal?)c.Prix) ?? 0;

            var rdvDuJour = await rdvs
                .Include(r => r.Patient)
                .Include(r => r.Medecin)
                .Where(r => r.DateHeure.Date == aujourdhui)
                .OrderBy(r => r.DateHeure)
                .ToListAsync();

            return View(rdvDuJour);
        }
    }
}
