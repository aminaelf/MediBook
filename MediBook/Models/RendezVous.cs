using System.ComponentModel.DataAnnotations;

namespace MediBook.Models
{
    public enum StatutRendezVous
    {
        [Display(Name = "En attente")] EnAttente,
        [Display(Name = "Confirmé")] Confirme,
        [Display(Name = "Annulé")] Annule,
        [Display(Name = "Terminé")] Termine
    }

    public class RendezVous
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La date est obligatoire")]
        [Display(Name = "Date et heure")]
        public DateTime DateHeure { get; set; }

        [Range(15, 120, ErrorMessage = "La durée doit être entre 15 et 120 minutes")]
        [Display(Name = "Durée")]
        public int DureeMinutes { get; set; } = 30;

        [StringLength(200)]
        public string? Motif { get; set; }

        public StatutRendezVous Statut { get; set; } = StatutRendezVous.EnAttente;

        // Clé étrangère vers le patient
        [Required(ErrorMessage = "Choisissez un patient")]
        [Display(Name = "Patient")]
        public int PatientId { get; set; }
        public Patient? Patient { get; set; }

        // Clé étrangère vers le médecin
        [Required(ErrorMessage = "Choisissez un médecin")]
        [Display(Name = "Médecin")]
        public int MedecinId { get; set; }
        public Medecin? Medecin { get; set; }

        // La consultation faite après le rendez-vous (peut être vide)
        public Consultation? Consultation { get; set; }

        public DateTime DateFin => DateHeure.AddMinutes(DureeMinutes);
    }
}
