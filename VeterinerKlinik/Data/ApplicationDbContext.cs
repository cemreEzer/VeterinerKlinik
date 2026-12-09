using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using VeterinerKlinik.Models;



namespace VeterinerKlinik.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Veterinarian>()
    .HasOne(v => v.User)
    .WithMany()
    .HasForeignKey(v => v.UserId)
    .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Pet>()
                .HasOne(p => p.Owner)
                .WithMany()
                .HasForeignKey(p => p.OwnerId)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Appointment>()
                .Property(a => a.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Pet>()
                .Property(p => p.Weight)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Service>()
                .Property(s => s.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Pet)
                .WithMany(p => p.Appointments)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Veterinarian)
                .WithMany(v => v.Appointments)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Service)
                .WithMany(s => s.Appointments)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Service>()
                .HasMany(s => s.Veterinarians)
                .WithMany(v => v.Services)
                .UsingEntity<Dictionary<string, object>>(
                    "ServiceVeterinarian",
                    j => j
                .HasOne<Veterinarian>()
                .WithMany()
                .HasForeignKey("VeterinariansId")
                .OnDelete(DeleteBehavior.NoAction),
                    j => j
                .HasOne<Service>()
                .WithMany()
                .HasForeignKey("ServicesId")
                .OnDelete(DeleteBehavior.NoAction));
        }

        public DbSet<Clinic> Clinics { get; set; }
        public DbSet<Veterinarian> Veterinarians { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<VaccineRecord> VaccineRecords { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
    }
}