using BetterHealthCareAPI.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;

namespace BetterHealthCareAPI.Infrastructure
{
    public class BetterHealthCareDbContext : DbContext
    {
        // v1
        public DbSet<Patient> Patients { get; set; }
        public DbSet<PatientAction> PatientActions { get; set; }
        public DbSet<Procedure> Procedures { get; set; }
        public DbSet<MedicalFile> MedicalFiles { get; set; }

        // v2
        public DbSet<Icpc> IcpcCodes { get; set; }
        public DbSet<HealthProfessional> HealthProfessionals { get; set; }
        public DbSet<HealthProblem> HealthProblems { get; set; }
        public DbSet<Episode> Episodes { get; set; }
        public DbSet<Soap> Soaps { get; set; }

        public BetterHealthCareDbContext(DbContextOptions<BetterHealthCareDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ── v1 ────────────────────────────────────────────────────────────

            var converter = new ValueConverter<List<int>, string>(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                v => JsonSerializer.Deserialize<List<int>>(v, (JsonSerializerOptions)null));

            var comparer = new ValueComparer<List<int>>(
                (c1, c2) => c1.SequenceEqual(c2),
                c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                c => c.ToList());

            modelBuilder.Entity<PatientAction>()
                .Property(p => p.FilesId)
                .HasConversion(converter)
                .Metadata.SetValueComparer(comparer);

            modelBuilder.Entity<Patient>()
                .HasMany(p => p.Actions)
                .WithOne(a => a.Patient)
                .HasForeignKey(a => a.PatientId);

            // ── v2 ────────────────────────────────────────────────────────────

            // ICPC — string primary key
            modelBuilder.Entity<Icpc>()
                .HasKey(i => i.Code);

            // HealthProblem → Patient
            modelBuilder.Entity<HealthProblem>()
                .HasOne(hp => hp.Patient)
                .WithMany(p => p.HealthProblems)
                .HasForeignKey(hp => hp.PatientId);

            // HealthProblem → Icpc
            modelBuilder.Entity<HealthProblem>()
                .HasOne(hp => hp.Icpc)
                .WithMany()
                .HasForeignKey(hp => hp.IcpcCode);

            // Episode → Patient
            modelBuilder.Entity<Episode>()
                .HasOne(e => e.Patient)
                .WithMany(p => p.Episodes)
                .HasForeignKey(e => e.PatientId);

            // Episode → HealthProblem
            modelBuilder.Entity<Episode>()
                .HasOne(e => e.HealthProblem)
                .WithMany(hp => hp.Episodes)
                .HasForeignKey(e => e.HealthProblemId);

            // Episode → HealthProfessional (no cascade — professional can be deleted independently)
            modelBuilder.Entity<Episode>()
                .HasOne(e => e.CreatedBy)
                .WithMany()
                .HasForeignKey(e => e.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            // Soap → Episode (1:1)
            modelBuilder.Entity<Soap>()
                .HasOne(s => s.Episode)
                .WithOne(e => e.Soap)
                .HasForeignKey<Soap>(s => s.EpisodeId);

            // MedicalFile → Episode (optional)
            modelBuilder.Entity<MedicalFile>()
                .HasOne(f => f.Episode)
                .WithMany(e => e.Files)
                .HasForeignKey(f => f.EpisodeId)
                .IsRequired(false);

            // ── ICPC seed data ────────────────────────────────────────────────
            modelBuilder.Entity<Icpc>().HasData(IcpcSeedData.GetCodes());
        }
    }
}
