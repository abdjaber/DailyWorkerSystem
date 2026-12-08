namespace DailyWorkerSystem.Models
{
    public class CompanyPayment
    {
        public int CompanyPaymentId { get; set; }

        public int WorkshopId { get; set; }

        public Workshop? Workshop { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        public string? Notes { get; set; }
    }
}