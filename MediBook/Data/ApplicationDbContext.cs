using MediBook.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MediBook.Data
{
    // IdentityDbContext ajoute automatiquement les tables des utilisateurs et des rôles
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Une ligne = une table dans la base
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Medecin> Medecins { get; set; }
        public DbSet<RendezVous> RendezVous { get; set; }
        public DbSet<Consultation> Consultations { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // obligatoire pour Identity

            // Deux patients ne peuvent pas avoir le même CIN
            builder.Entity<Patient>().HasIndex(p => p.CIN).IsUnique();

            // On interdit de supprimer un patient ou un médecin qui a des rendez-vous
            builder.Entity<RendezVous>()
                .HasOne(r => r.Patient)
                .WithMany(p => p.RendezVous)
                .HasForeignKey(r => r.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<RendezVous>()
                .HasOne(r => r.Medecin)
                .WithMany(m => m.RendezVous)
                .HasForeignKey(r => r.MedecinId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relation 1-1 : un rendez-vous -> une consultation
            builder.Entity<Consultation>()
                .HasOne(c => c.RendezVous)
                .WithOne(r => r.Consultation)
                .HasForeignKey<Consultation>(c => c.RendezVousId);

            builder.Entity<Consultation>()
                .Property(c => c.Prix)
                .HasPrecision(10, 2);

            // Médecins de départ
            builder.Entity<Medecin>().HasData(
                new Medecin { Id = 1, Nom = "Alaoui", Prenom = "Karim", Specialite = "Médecine générale", Telephone = "0600000001", Email = "karim.alaoui@medibook.ma" },
                new Medecin { Id = 2, Nom = "Bennani", Prenom = "Salma", Specialite = "Pédiatrie", Telephone = "0600000002", Email = "salma.bennani@medibook.ma" },
                new Medecin { Id = 3, Nom = "Idrissi", Prenom = "Youssef", Specialite = "Cardiologie", Telephone = "0600000003", Email = "youssef.idrissi@medibook.ma" }
            );
        }
    }
}
