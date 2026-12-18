using System.ComponentModel.DataAnnotations;

namespace MediBook.Models
{
    public class Medecin
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(50)]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [StringLength(50)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "La spécialité est obligatoire")]
        [Display(Name = "Spécialité")]
        public string Specialite { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Numéro invalide")]
        [Display(Name = "Téléphone")]
        public string? Telephone { get; set; }

        // L'email sert aussi d'identifiant pour la connexion du médecin
        [Required(ErrorMessage = "L'email est obligatoire (il sert à la connexion)")]
        [EmailAddress(ErrorMessage = "Email invalide")]
        public string? Email { get; set; }

        public string NomComplet => $"Dr {Nom} {Prenom}";

        // Un médecin a plusieurs rendez-vous
        public ICollection<RendezVous> RendezVous { get; set; } = new List<RendezVous>();
    }
}
