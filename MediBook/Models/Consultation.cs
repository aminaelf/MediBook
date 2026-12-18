using System.ComponentModel.DataAnnotations;

namespace MediBook.Models
{
    public class Consultation
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le diagnostic est obligatoire")]
        public string Diagnostic { get; set; } = string.Empty;

        public string? Ordonnance { get; set; }

        public string? Remarques { get; set; }

        [Range(0, 100000, ErrorMessage = "Prix invalide")]
        [Display(Name = "Prix (DH)")]
        public decimal Prix { get; set; }

        // Une consultation est liée à un seul rendez-vous
        public int RendezVousId { get; set; }
        public RendezVous? RendezVous { get; set; }
    }
}
