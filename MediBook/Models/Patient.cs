using System.ComponentModel.DataAnnotations;

namespace MediBook.Models
{
    public class Patient
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(50)]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [StringLength(50)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le CIN est obligatoire")]
        [StringLength(20)]
        public string CIN { get; set; } = string.Empty;

        [Required(ErrorMessage = "La date de naissance est obligatoire")]
        [DataType(DataType.Date)]
        [Display(Name = "Date de naissance")]
        public DateTime DateNaissance { get; set; }

        [Phone(ErrorMessage = "Numéro invalide")]
        [Display(Name = "Téléphone")]
        public string? Telephone { get; set; }

        [EmailAddress(ErrorMessage = "Email invalide")]
        public string? Email { get; set; }

        // Propriété calculée (pas enregistrée dans la base)
        public string NomComplet => $"{Nom} {Prenom}";

        // Un patient a plusieurs rendez-vous
        public ICollection<RendezVous> RendezVous { get; set; } = new List<RendezVous>();
    }
}
