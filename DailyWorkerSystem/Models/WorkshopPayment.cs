using System.ComponentModel.DataAnnotations;

namespace DailyWorkerSystem.Models
{
    public class WorkshopPayment
    {
        public int WorkshopPaymentId { get; set; }

        [Required]
        public int WorkshopId { get; set; }

        public Workshop? Workshop { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; }

        public string? Notes { get; set; }
    }
}