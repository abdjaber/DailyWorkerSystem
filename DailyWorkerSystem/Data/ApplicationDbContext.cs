using DailyWorkerSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace DailyWorkerSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }


        // =========================================================
        // TABLES
        // =========================================================

        public DbSet<Worker> Workers { get; set; }

        public DbSet<WorkRecord> WorkRecords { get; set; }

        public DbSet<Workshop> Workshops { get; set; }

        public DbSet<CompanyPayment> CompanyPayments { get; set; }

        public DbSet<WorkshopPayment> WorkshopPayments { get; set; }


        // =========================================================
        // MODEL CONFIGURATION
        // =========================================================

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // =====================================================
            // DECIMAL PRECISION
            // =====================================================

            modelBuilder.Entity<WorkRecord>()
                .Property(r => r.CompanyPaid)
                .HasPrecision(18, 2);

            modelBuilder.Entity<WorkRecord>()
                .Property(r => r.CompanyIncrease)
                .HasPrecision(18, 2);

            modelBuilder.Entity<WorkRecord>()
                .Property(r => r.CompanyDecrease)
                .HasPrecision(18, 2);

            modelBuilder.Entity<WorkRecord>()
                .Property(r => r.WorkerPaid)
                .HasPrecision(18, 2);

            modelBuilder.Entity<WorkRecord>()
                .Property(r => r.WorkerIncrease)
                .HasPrecision(18, 2);

            modelBuilder.Entity<WorkRecord>()
                .Property(r => r.WorkerDecrease)
                .HasPrecision(18, 2);

            modelBuilder.Entity<CompanyPayment>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<WorkshopPayment>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);


            // =====================================================
            // WORKSHOP -> WORKERS
            // =====================================================

            modelBuilder.Entity<Worker>()
                .HasOne(w => w.Workshop)
                .WithMany(w => w.Workers)
                .HasForeignKey(w => w.WorkshopId)
                .OnDelete(DeleteBehavior.Cascade);


            // =====================================================
            // WORKER -> WORK RECORDS
            // =====================================================

            modelBuilder.Entity<WorkRecord>()
                .HasOne(r => r.Worker)
                .WithMany(w => w.WorkRecords)
                .HasForeignKey(r => r.WorkerId)
                .OnDelete(DeleteBehavior.Cascade);


            // =====================================================
            // WORKSHOP -> WORK RECORDS
            // =====================================================

            // Keep this relationship without cascade delete.
            // This avoids SQL Server multiple-cascade-path problems
            // because WorkRecord already belongs to Worker.
            modelBuilder.Entity<WorkRecord>()
                .HasOne(r => r.Workshop)
                .WithMany(w => w.WorkRecords)
                .HasForeignKey(r => r.WorkshopId)
                .OnDelete(DeleteBehavior.NoAction);


            // =====================================================
            // WORKSHOP -> COMPANY PAYMENTS
            // =====================================================

            modelBuilder.Entity<CompanyPayment>()
                .HasOne(p => p.Workshop)
                .WithMany(w => w.CompanyPayments)
                .HasForeignKey(p => p.WorkshopId)
                .OnDelete(DeleteBehavior.Cascade);


            // =====================================================
            // WORKSHOP -> WORKSHOP PAYMENTS
            // =====================================================

            modelBuilder.Entity<WorkshopPayment>()
                .HasOne(p => p.Workshop)
                .WithMany(w => w.WorkshopPayments)
                .HasForeignKey(p => p.WorkshopId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}