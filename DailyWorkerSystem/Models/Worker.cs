using System.ComponentModel.DataAnnotations;

namespace DailyWorkerSystem.Models
{
    public class Worker
    {
        public int WorkerId { get; set; }

        [Required]
        public string WorkerName { get; set; } = string.Empty;

        [Required]
        public string WorkType { get; set; } = string.Empty;

        public string? Notes { get; set; }


        // =========================================================
        // WORKSHOP RELATIONSHIP
        // =========================================================

        [Required]
        public int WorkshopId { get; set; }

        public Workshop? Workshop { get; set; }


        // =========================================================
        // WORK RECORDS RELATIONSHIP
        // =========================================================

        public ICollection<WorkRecord> WorkRecords { get; set; }
            = new List<WorkRecord>();
    }
}