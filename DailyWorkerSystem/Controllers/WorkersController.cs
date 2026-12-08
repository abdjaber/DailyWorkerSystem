using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DailyWorkerSystem.Data;
using DailyWorkerSystem.Models;

namespace DailyWorkerSystem.Controllers
{
    public class WorkersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WorkersController(ApplicationDbContext context)
        {
            _context = context;
        }


        // =========================================================
        // INDEX
        // =========================================================

        public async Task<IActionResult> Index()
        {
            var workers = await _context.Workers
                .Include(w => w.Workshop)
                .OrderBy(w => w.WorkerName)
                .ToListAsync();

            return View(workers);
        }


        // =========================================================
        // DETAILS
        // =========================================================

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var worker = await _context.Workers
                .Include(w => w.Workshop)
                .Include(w => w.WorkRecords)
                    .ThenInclude(r => r.Workshop)
                .FirstOrDefaultAsync(w => w.WorkerId == id);

            if (worker == null)
                return NotFound();

            return View(worker);
        }


        // =========================================================
        // CREATE - GET
        // =========================================================

        public async Task<IActionResult> Create()
        {
            await LoadWorkshops();

            return View();
        }


        // =========================================================
        // CREATE - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("WorkerName,WorkType,Notes,WorkshopId")]
            Worker worker)
        {
            var workshopExists = await _context.Workshops
                .AnyAsync(w => w.WorkshopId == worker.WorkshopId);

            if (!workshopExists)
            {
                ModelState.AddModelError(
                    "WorkshopId",
                    "Please select a valid workshop.");
            }

            if (ModelState.IsValid)
            {
                _context.Workers.Add(worker);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadWorkshops();

            return View(worker);
        }


        // =========================================================
        // EDIT - GET
        // =========================================================

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var worker = await _context.Workers
                .FirstOrDefaultAsync(w => w.WorkerId == id);

            if (worker == null)
                return NotFound();

            await LoadWorkshops();

            return View(worker);
        }


        // =========================================================
        // EDIT - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("WorkerId,WorkerName,WorkType,Notes,WorkshopId")]
            Worker worker)
        {
            if (id != worker.WorkerId)
                return NotFound();

            var workshopExists = await _context.Workshops
                .AnyAsync(w => w.WorkshopId == worker.WorkshopId);

            if (!workshopExists)
            {
                ModelState.AddModelError(
                    "WorkshopId",
                    "Please select a valid workshop.");
            }

            if (ModelState.IsValid)
            {
                var existingWorker = await _context.Workers
                    .FirstOrDefaultAsync(w => w.WorkerId == id);

                if (existingWorker == null)
                    return NotFound();

                existingWorker.WorkerName =
                    worker.WorkerName;

                existingWorker.WorkType =
                    worker.WorkType;

                existingWorker.Notes =
                    worker.Notes;

                existingWorker.WorkshopId =
                    worker.WorkshopId;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadWorkshops();

            return View(worker);
        }


        // =========================================================
        // DELETE - GET
        // =========================================================

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var worker = await _context.Workers
                .Include(w => w.Workshop)
                .FirstOrDefaultAsync(w => w.WorkerId == id);

            if (worker == null)
                return NotFound();

            return View(worker);
        }


        // =========================================================
        // DELETE - POST
        // =========================================================

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var worker = await _context.Workers
                .FirstOrDefaultAsync(w => w.WorkerId == id);

            if (worker == null)
                return NotFound();

            _context.Workers.Remove(worker);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        // =========================================================
        // LOAD WORKSHOPS
        // =========================================================

        private async Task LoadWorkshops()
        {
            ViewBag.Workshops = await _context.Workshops
                .OrderBy(w => w.WorkshopName)
                .ToListAsync();
        }
    }
}