using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DailyWorkerSystem.Data;
using DailyWorkerSystem.Models;

namespace DailyWorkerSystem.Controllers
{
    public class WorkRecordsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WorkRecordsController(ApplicationDbContext context)
        {
            _context = context;
        }


        // =========================================================
        // INDEX
        // =========================================================

        public async Task<IActionResult> Index()
        {
            var records = await _context.WorkRecords
                .Include(r => r.Worker)
                    .ThenInclude(w => w!.Workshop)
                .Include(r => r.Workshop)
                .OrderByDescending(r => r.WorkDate)
                .ThenByDescending(r => r.WorkRecordId)
                .ToListAsync();

            return View(records);
        }


        // =========================================================
        // DETAILS
        // =========================================================

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var record = await _context.WorkRecords
                .Include(r => r.Worker)
                    .ThenInclude(w => w!.Workshop)
                .Include(r => r.Workshop)
                .FirstOrDefaultAsync(r => r.WorkRecordId == id);

            if (record == null)
                return NotFound();

            return View(record);
        }


        // =========================================================
        // CREATE - GET
        // =========================================================

        public async Task<IActionResult> Create()
        {
            await LoadWorkers();

            return View(new WorkRecord
            {
                RegistrationDate = DateTime.Now,
                WorkDate = DateTime.Today
            });
        }


        // =========================================================
        // CREATE - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("WorkerId,RegistrationDate,WorkDate,CompanyPaid,CompanyIncrease,CompanyDecrease,WorkerPaid,WorkerIncrease,WorkerDecrease,Notes")]
            WorkRecord record)
        {
            var worker = await _context.Workers
                .Include(w => w.Workshop)
                .FirstOrDefaultAsync(w => w.WorkerId == record.WorkerId);

            if (worker == null)
            {
                ModelState.AddModelError(
                    "WorkerId",
                    "Please select a valid worker.");
            }

            if (ModelState.IsValid)
            {
                // The workshop always comes from the selected worker.
                record.WorkshopId = worker!.WorkshopId;

                _context.WorkRecords.Add(record);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadWorkers();

            return View(record);
        }


        // =========================================================
        // EDIT - GET
        // =========================================================

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var record = await _context.WorkRecords
                .FirstOrDefaultAsync(r => r.WorkRecordId == id);

            if (record == null)
                return NotFound();

            await LoadWorkers();

            return View(record);
        }


        // =========================================================
        // EDIT - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("WorkRecordId,WorkerId,RegistrationDate,WorkDate,CompanyPaid,CompanyIncrease,CompanyDecrease,WorkerPaid,WorkerIncrease,WorkerDecrease,Notes")]
            WorkRecord record)
        {
            if (id != record.WorkRecordId)
                return NotFound();

            var worker = await _context.Workers
                .Include(w => w.Workshop)
                .FirstOrDefaultAsync(w => w.WorkerId == record.WorkerId);

            if (worker == null)
            {
                ModelState.AddModelError(
                    "WorkerId",
                    "Please select a valid worker.");
            }

            if (ModelState.IsValid)
            {
                var existingRecord = await _context.WorkRecords
                    .FirstOrDefaultAsync(r => r.WorkRecordId == id);

                if (existingRecord == null)
                    return NotFound();

                existingRecord.WorkerId =
                    record.WorkerId;

                // Keep WorkRecord workshop synchronized
                // with the worker's workshop.
                existingRecord.WorkshopId =
                    worker!.WorkshopId;

                existingRecord.RegistrationDate =
                    record.RegistrationDate;

                existingRecord.WorkDate =
                    record.WorkDate;

                existingRecord.CompanyPaid =
                    record.CompanyPaid;

                existingRecord.CompanyIncrease =
                    record.CompanyIncrease;

                existingRecord.CompanyDecrease =
                    record.CompanyDecrease;

                existingRecord.WorkerPaid =
                    record.WorkerPaid;

                existingRecord.WorkerIncrease =
                    record.WorkerIncrease;

                existingRecord.WorkerDecrease =
                    record.WorkerDecrease;

                existingRecord.Notes =
                    record.Notes;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadWorkers();

            return View(record);
        }


        // =========================================================
        // DELETE - GET
        // =========================================================

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var record = await _context.WorkRecords
                .Include(r => r.Worker)
                    .ThenInclude(w => w!.Workshop)
                .Include(r => r.Workshop)
                .FirstOrDefaultAsync(r => r.WorkRecordId == id);

            if (record == null)
                return NotFound();

            return View(record);
        }


        // =========================================================
        // DELETE - POST
        // =========================================================

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var record = await _context.WorkRecords
                .FirstOrDefaultAsync(r => r.WorkRecordId == id);

            if (record == null)
                return NotFound();

            _context.WorkRecords.Remove(record);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        // =========================================================
        // LOAD WORKERS
        // =========================================================

        private async Task LoadWorkers()
        {
            ViewBag.Workers = await _context.Workers
                .Include(w => w.Workshop)
                .OrderBy(w => w.WorkerName)
                .ToListAsync();
        }
    }
}