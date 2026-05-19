// Data/AppDbContext.cs
using HospitalManagement.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Data {
    public class AppDbContext : IdentityDbContext<ApplicationUser> {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<StoreItem> StoreItems { get; set; }
        public DbSet<StoreCollection> StoreCollections { get; set; }
        public DbSet<Finance> Finances { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<PatientMedication> PatientMedications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder); 

            modelBuilder.Entity<StoreCollection>()
                .HasOne(sc => sc.StoreItem)
                .WithMany(si => si.Collections)
                .HasForeignKey(sc => sc.StoreItemId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PatientMedication>()
                .HasOne(pm => pm.Patient)
                .WithMany(p => p.Medications)
                .HasForeignKey(pm => pm.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PatientMedication>()
                .HasOne(pm => pm.StoreItem)
                .WithMany()
                .HasForeignKey(pm => pm.StoreItemId)
                .OnDelete(DeleteBehavior.Restrict);
            }
        }
    }