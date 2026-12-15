
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;
using Microsoft.AspNetCore.Authorization;

namespace VeterinerKlinik.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ClinicController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClinicController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var clinics = _context.Clinics
                .Include(c => c.Services)
                .Include(c => c.Veterinarians)
                .OrderBy(c => c.Name)
                .ToList();

            return View(clinics);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Clinic clinic)
        {
            if (ModelState.IsValid)
            {
                _context.Clinics.Add(clinic);
                _context.SaveChanges();

                TempData["Success"] = "Klinik kaydı oluşturuldu.";
                return RedirectToAction(nameof(Index));
            }

            return View(clinic);
        }


        public IActionResult Edit(int id)
        {
            var clinic = _context.Clinics.Find(id);

            if (clinic == null)
            {
                return NotFound();
            }

            return View(clinic);
        }

        public IActionResult Delete(int id)
        {
            var clinic = _context.Clinics.Find(id);

            if (clinic == null)
            {
                return NotFound();
            }

            return View(clinic);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var clinic = _context.Clinics.Find(id);

            if (clinic == null)
            {
                return NotFound();
            }

            try
            {
                _context.Clinics.Remove(clinic);
                _context.SaveChanges();

                TempData["Success"] = "Klinik kaydı silindi.";
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                TempData["Error"] = "Bu kliniğe bağlı veteriner veya hizmet kayıtları bulunduğu için silinemiyor.";
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Clinic clinic)
        {
            if (id != clinic.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingClinic = _context.Clinics.Find(id);

                if (existingClinic == null)
                {
                    return NotFound();
                }

                existingClinic.Name = clinic.Name;
                existingClinic.Address = clinic.Address;
                existingClinic.Phone = clinic.Phone;
                existingClinic.WorkingHours = clinic.WorkingHours;

                _context.SaveChanges();

                TempData["Success"] = "Klinik bilgileri güncellendi.";
                return RedirectToAction(nameof(Index));
            }

            return View(clinic);
        }
    }
}
