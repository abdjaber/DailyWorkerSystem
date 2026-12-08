using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DailyWorkerSystem.Models
{
    public class Workshop
    {
        public int WorkshopId { get; set; }

        [Required]
        public string WorkshopName { get; set; } = string.Empty;

        public string? Notes { get; set; }


        // =========================================================
        // RELATIONSHIPS
        // =========================================================

        public ICollection<Worker> Workers { get; set; }
            = new List<Worker>();

        public ICollection<WorkRecord> WorkRecords { get; set; }
            = new List<WorkRecord>();

        public ICollection<CompanyPayment> CompanyPayments { get; set; }
            = new List<CompanyPayment>();

        public ICollection<WorkshopPayment> WorkshopPayments { get; set; }
            = new List<WorkshopPayment>();


        // =========================================================
        // COMPANY TOTAL
        // =========================================================

        [NotMapped]
        public decimal CompanyTotal
        {
            get
            {
                return WorkRecords?.Sum(r =>
                    r.CompanyPaid
                    + r.CompanyIncrease
                    - r.CompanyDecrease) ?? 0m;
            }
        }


        // =========================================================
        // COMPANY PAID
        // =========================================================

        [NotMapped]
        public decimal CompanyPaidTotal
        {
            get
            {
                return CompanyPayments?.Sum(p => p.Amount) ?? 0m;
            }
        }


        // =========================================================
        // COMPANY REMAINING
        // =========================================================

        [NotMapped]
        public decimal CompanyRemaining
        {
            get
            {
                return CompanyTotal - CompanyPaidTotal;
            }
        }


        // =========================================================
        // WORKER TOTAL
        // =========================================================

        [NotMapped]
        public decimal WorkerTotal
        {
            get
            {
                return WorkRecords?.Sum(r =>
                    r.WorkerPaid
                    + r.WorkerIncrease) ?? 0m;
            }
        }


        // =========================================================
        // WORKSHOP PAYMENTS TOTAL
        // =========================================================

        [NotMapped]
        public decimal WorkshopPaymentsTotal
        {
            get
            {
                return WorkshopPayments?.Sum(p => p.Amount) ?? 0m;
            }
        }


        // =========================================================
        // PROFIT
        // =========================================================

        [NotMapped]
        public decimal Profit
        {
            get
            {
                return CompanyTotal
                    - WorkerTotal
                    - WorkshopPaymentsTotal;
            }
        }


        // =========================================================
        // WORKER COUNT
        // =========================================================

        [NotMapped]
        public int WorkerCount
        {
            get
            {
                return Workers?.Count ?? 0;
            }
        }
    }
}