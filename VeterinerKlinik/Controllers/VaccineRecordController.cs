using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;
using Microsoft.AspNetCore.Authorization;

namespace VeterinerKlinik.Controllers
{
    [Authorize(Roles = "Admin")]
    public class VaccineRecordController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VaccineRecordController(ApplicationDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            var vaccineRecords = _context.VaccineRecords
                .ToList();

            return View(vaccineRecords);
        }
        public IActionResult Create()
        {
            ViewBag.Pets = _context.Pets.ToList();

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(VaccineRecord vaccineRecord)
        {
            if (ModelState.IsValid)
            {
                _context.VaccineRecords.Add(vaccineRecord);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Pets = _context.Pets.ToList();

            return View(vaccineRecord);
        }
        public IActionResult Edit(int id)
        {
            var vaccineRecord = _context.VaccineRecords.Find(id);

            if (vaccineRecord == null)
            {
                return NotFound();
            }

            ViewBag.Pets = _context.Pets.ToList();

            return View(vaccineRecord);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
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

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Pets = _context.Pets.ToList();

            return View(vaccineRecord);
        }
        public IActionResult Delete(int id)
        {
            var vaccineRecord = _context.VaccineRecords.Find(id);

            if (vaccineRecord == null)
            {
                return NotFound();
            }

            return View(vaccineRecord);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var vaccineRecord = _context.VaccineRecords.Find(id);

            if (vaccineRecord == null)
            {
                return NotFound();
            }

            _context.VaccineRecords.Remove(vaccineRecord);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }


    }
}