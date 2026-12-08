using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DailyWorkerSystem.Data;
using DailyWorkerSystem.Models;

namespace DailyWorkerSystem.Controllers
{
    public class CompanyPaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CompanyPaymentsController(
            ApplicationDbContext context)
        {
            _context = context;
        }


        // =========================================================
        // INDEX
        // =========================================================

        public async Task<IActionResult> Index()
        {
            var payments = await _context.CompanyPayments
                .Include(p => p.Workshop)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            return View(payments);
        }


        // =========================================================
        // CREATE - GET
        // =========================================================

        public async Task<IActionResult> Create(int workshopId)
        {
            var workshop = await _context.Workshops
                .Include(w => w.WorkRecords)
                .Include(w => w.CompanyPayments)
                .FirstOrDefaultAsync(
                    w => w.WorkshopId == workshopId);

            if (workshop == null)
                return NotFound();

            var payment = new CompanyPayment
            {
                WorkshopId = workshopId,
                PaymentDate = DateTime.Now
            };

            ViewBag.Workshop = workshop;

            return View(payment);
        }


        // =========================================================
        // CREATE - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("CompanyPaymentId,WorkshopId,Amount,PaymentDate,Notes")]
            CompanyPayment payment)
        {
            var workshop = await _context.Workshops
                .Include(w => w.WorkRecords)
                .Include(w => w.CompanyPayments)
                .FirstOrDefaultAsync(
                    w => w.WorkshopId == payment.WorkshopId);

            if (workshop == null)
            {
                ModelState.AddModelError(
                    "WorkshopId",
                    "Workshop not found.");
            }

            if (payment.Amount <= 0)
            {
                ModelState.AddModelError(
                    "Amount",
                    "Payment amount must be greater than zero.");
            }

            if (ModelState.IsValid)
            {
                _context.CompanyPayments.Add(payment);

                await _context.SaveChangesAsync();

                return RedirectToAction(
                    "Details",
                    "Workshops",
                    new
                    {
                        id = payment.WorkshopId
                    });
            }

            ViewBag.Workshop = workshop;

            return View(payment);
        }


        // =========================================================
        // DELETE - GET
        // =========================================================

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var payment = await _context.CompanyPayments
                .Include(p => p.Workshop)
                .FirstOrDefaultAsync(
                    p => p.CompanyPaymentId == id);

            if (payment == null)
                return NotFound();

            return View(payment);
        }


        // =========================================================
        // DELETE - POST
        // =========================================================

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(
            int id)
        {
            var payment = await _context.CompanyPayments
                .FirstOrDefaultAsync(
                    p => p.CompanyPaymentId == id);

            if (payment == null)
                return NotFound();

            int workshopId = payment.WorkshopId;

            _context.CompanyPayments.Remove(payment);

            await _context.SaveChangesAsync();

            return RedirectToAction(
                "Details",
                "Workshops",
                new
                {
                    id = workshopId
                });
        }
    }
}