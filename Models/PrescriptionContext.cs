using Microsoft.EntityFrameworkCore;

namespace PrescriptionList.Models
{
    public class PrescriptionContext : DbContext
    {
        public PrescriptionContext(DbContextOptions<PrescriptionContext> options) : base(options) { }

        public DbSet<Prescription> Prescriptions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Prescription>().HasData(
                // Use fixed DateTime values for seed data so the model is deterministic across builds
                new Prescription { PrescriptionId = 1, MedicationName = "Atorvastatin", FillStatus = "New", Cost = 19.99, RequestTime = new DateTime(2025, 9, 28, 9, 0, 0) },
                new Prescription { PrescriptionId = 2, MedicationName = "Lisinopril", FillStatus = "Filled", Cost = 14.50, RequestTime = new DateTime(2025, 9, 27, 9, 0, 0) }
            );
        }
    }
}
