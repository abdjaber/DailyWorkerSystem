using DailyWorkerSystem.Data;
using DailyWorkerSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DailyWorkerSystem.Controllers
{
    public class WorkshopPaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WorkshopPaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }


        // =========================================================
        // INDEX
        // =========================================================

        public async Task<IActionResult> Index()
        {
            var payments = await _context.WorkshopPayments
                .Include(p => p.Workshop)
                .OrderByDescending(p => p.PaymentDate)
                .ThenByDescending(p => p.WorkshopPaymentId)
                .ToListAsync();

            return View(payments);
        }


        // =========================================================
        // CREATE - GET
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> Create(int? workshopId)
        {
            if (workshopId == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var workshop = await _context.Workshops
                .Include(w => w.WorkshopPayments)
                .FirstOrDefaultAsync(w =>
                    w.WorkshopId == workshopId.Value);

            if (workshop == null)
            {
                return NotFound();
            }

            var payment = new WorkshopPayment
            {
                WorkshopId = workshop.WorkshopId,
                PaymentDate = DateTime.Today
            };

            ViewBag.Workshop = workshop;

            ViewBag.WorkshopPaymentsTotal =
                workshop.WorkshopPayments?
                    .Sum(p => p.Amount) ?? 0m;

            return View(payment);
        }


        // =========================================================
        // CREATE - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            WorkshopPayment payment)
        {
            var workshop = await _context.Workshops
                .Include(w => w.WorkshopPayments)
                .FirstOrDefaultAsync(w =>
                    w.WorkshopId == payment.WorkshopId);

            if (workshop == null)
            {
                ModelState.AddModelError(
                    "WorkshopId",
                    "Invalid workshop.");
            }


            // =====================================================
            // AMOUNT VALIDATION
            // =====================================================

            if (payment.Amount <= 0)
            {
                ModelState.AddModelError(
                    "Amount",
                    "Amount must be greater than 0.");
            }


            // =====================================================
            // SAVE
            // =====================================================

            if (ModelState.IsValid)
            {
                _context.WorkshopPayments.Add(payment);

                await _context.SaveChangesAsync();

                return RedirectToAction(
                    "Details",
                    "Workshops",
                    new
                    {
                        id = payment.WorkshopId
                    });
            }


            // =====================================================
            // RETURN VIEW WITH WORKSHOP DATA
            // =====================================================

            if (workshop != null)
            {
                ViewBag.Workshop = workshop;

                ViewBag.WorkshopPaymentsTotal =
                    workshop.WorkshopPayments?
                        .Sum(p => p.Amount) ?? 0m;
            }

            return View(payment);
        }


        // =========================================================
        // DELETE - GET
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var payment = await _context.WorkshopPayments
                .Include(p => p.Workshop)
                .FirstOrDefaultAsync(
                    p => p.WorkshopPaymentId == id);

            if (payment == null)
            {
                return NotFound();
            }

            return View(payment);
        }


        // =========================================================
        // DELETE - POST
        // =========================================================

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var payment = await _context.WorkshopPayments
                .FirstOrDefaultAsync(
                    p => p.WorkshopPaymentId == id);

            if (payment == null)
            {
                return NotFound();
            }

            var workshopId = payment.WorkshopId;

            _context.WorkshopPayments.Remove(payment);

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