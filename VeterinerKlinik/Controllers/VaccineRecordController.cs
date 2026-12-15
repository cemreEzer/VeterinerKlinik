using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.Controllers
{
    [Authorize(Roles = "Admin,Member")]
    public class VaccineRecordController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VaccineRecordController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Admin tüm aşı kayıtlarını, üye yalnızca kendi hayvanlarının kayıtlarını görür.
        public IActionResult Index()
        {
            IQueryable<VaccineRecord> query = _context.VaccineRecords
                .Include(v => v.Pet);

            if (!User.IsInRole("Admin"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                query = query.Where(v => v.Pet != null && v.Pet.OwnerId == userId);
            }

            var vaccineRecords = query
                .OrderBy(v => v.Pet!.Name)
                .ThenBy(v => v.ApplicationDate)
                .ToList();

            return View(vaccineRecords);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.Pets = _context.Pets.OrderBy(p => p.Name).ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(VaccineRecord vaccineRecord)
        {
            if (ModelState.IsValid)
            {
                _context.VaccineRecords.Add(vaccineRecord);
                _context.SaveChanges();

                TempData["Success"] = "Aşı kaydı oluşturuldu.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Pets = _context.Pets.OrderBy(p => p.Name).ToList();

            return View(vaccineRecord);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var vaccineRecord = _context.VaccineRecords.Find(id);

            if (vaccineRecord == null)
            {
                return NotFound();
            }

            ViewBag.Pets = _context.Pets.OrderBy(p => p.Name).ToList();

            return View(vaccineRecord);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id, VaccineRecord vaccineRecord)
        {
            if (id != vaccineRecord.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingRecord = _context.VaccineRecords.Find(id);

                if (existingRecord == null)
                {
                    return NotFound();
                }

                existingRecord.VaccineName = vaccineRecord.VaccineName;
                existingRecord.ApplicationDate = vaccineRecord.ApplicationDate;
                existingRecord.NextDoseDate = vaccineRecord.NextDoseDate;
                existingRecord.PetId = vaccineRecord.PetId;

                _context.SaveChanges();

                TempData["Success"] = "Aşı kaydı güncellendi.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Pets = _context.Pets.OrderBy(p => p.Name).ToList();

            return View(vaccineRecord);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var vaccineRecord = _context.VaccineRecords
                .Include(v => v.Pet)
                .FirstOrDefault(v => v.Id == id);

            if (vaccineRecord == null)
            {
                return NotFound();
            }

            return View(vaccineRecord);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteConfirmed(int id)
        {
            var vaccineRecord = _context.VaccineRecords.Find(id);

            if (vaccineRecord == null)
            {
                return NotFound();
            }

            _context.VaccineRecords.Remove(vaccineRecord);
            _context.SaveChanges();

            TempData["Success"] = "Aşı kaydı silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
