using System.ComponentModel.DataAnnotations;

namespace DailyWorkerSystem.Models
{
    public class WorkRecord
    {
        public int WorkRecordId { get; set; }


        // =========================================================
        // WORKER
        // =========================================================

        [Required]
        public int WorkerId { get; set; }

        public Worker? Worker { get; set; }


        // =========================================================
        // WORKSHOP
        // =========================================================

        // Kept nullable because your existing database migration
        // already defines this column as nullable.
        public int? WorkshopId { get; set; }

        public Workshop? Workshop { get; set; }


        // =========================================================
        // DATES
        // =========================================================

        [Required]
        public DateTime RegistrationDate { get; set; }

        [Required]
        public DateTime WorkDate { get; set; }


        // =========================================================
        // COMPANY
        // =========================================================

        public decimal CompanyPaid { get; set; }

        public decimal CompanyIncrease { get; set; }

        public decimal CompanyDecrease { get; set; }


        // =========================================================
        // WORKER
        // =========================================================

        public decimal WorkerPaid { get; set; }

        public decimal WorkerIncrease { get; set; }

        public decimal WorkerDecrease { get; set; }


        // =========================================================
        // NOTES
        // =========================================================

        public string? Notes { get; set; }
    }
}