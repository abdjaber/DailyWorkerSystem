using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DailyWorkerSystem.Data;
using DailyWorkerSystem.Models;

namespace DailyWorkerSystem.Controllers
{
    public class WorkshopsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WorkshopsController(ApplicationDbContext context)
        {
            _context = context;
        }


        // =====================================================
        // INDEX
        // =====================================================

        public async Task<IActionResult> Index()
        {
            var workshops = await _context.Workshops

                .Include(w => w.Workers)
                    .ThenInclude(worker => worker.WorkRecords)

                .Include(w => w.CompanyPayments)

                .OrderBy(w => w.WorkshopName)

                .ToListAsync();

            return View(workshops);
        }


        // =====================================================
        // DETAILS
        // =====================================================

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();


            var workshop = await _context.Workshops
    .Include(w => w.Workers)
        .ThenInclude(worker => worker.WorkRecords)
    .Include(w => w.WorkRecords)
        .ThenInclude(r => r.Worker)
    .Include(w => w.CompanyPayments)
    .Include(w => w.WorkshopPayments)
    .FirstOrDefaultAsync(w => w.WorkshopId == id);


            if (workshop == null)
                return NotFound();


            return View(workshop);
        }


        // =====================================================
        // CREATE - GET
        // =====================================================

        public IActionResult Create()
        {
            return View();
        }


        // =====================================================
        // CREATE - POST
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("WorkshopName,Notes")]
            Workshop workshop)
        {
            if (ModelState.IsValid)
            {
                _context.Workshops.Add(workshop);

                await _context.SaveChangesAsync();

                return RedirectToAction(
                    nameof(Index));
            }

            return View(workshop);
        }


        // =====================================================
        // EDIT - GET
        // =====================================================

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();


            var workshop = await _context.Workshops
                .FirstOrDefaultAsync(
                    w => w.WorkshopId == id);


            if (workshop == null)
                return NotFound();


            return View(workshop);
        }


        // =====================================================
        // EDIT - POST
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("WorkshopId,WorkshopName,Notes")]
            Workshop workshop)
        {
            if (id != workshop.WorkshopId)
                return NotFound();


            if (ModelState.IsValid)
            {
                var existingWorkshop =
                    await _context.Workshops
                        .FirstOrDefaultAsync(
                            w => w.WorkshopId == id);


                if (existingWorkshop == null)
                    return NotFound();


                existingWorkshop.WorkshopName =
                    workshop.WorkshopName;

                existingWorkshop.Notes =
                    workshop.Notes;


                await _context.SaveChangesAsync();


                return RedirectToAction(
                    nameof(Index));
            }


            return View(workshop);
        }


        // =====================================================
        // DELETE - GET
        // =====================================================

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();


            var workshop =
                await _context.Workshops
                    .FirstOrDefaultAsync(
                        w => w.WorkshopId == id);


            if (workshop == null)
                return NotFound();


            return View(workshop);
        }


        // =====================================================
        // DELETE - POST
        // =====================================================

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(
            int id)
        {
            var workshop =
                await _context.Workshops
                    .FirstOrDefaultAsync(
                        w => w.WorkshopId == id);


            if (workshop == null)
                return NotFound();


            _context.Workshops.Remove(workshop);


            await _context.SaveChangesAsync();


            return RedirectToAction(
                nameof(Index));
        }
    }
}