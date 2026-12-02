
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.Controllers
{
    public class VeterinarianController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VeterinarianController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var veterinarians = _context.Veterinarians
                .Include(v => v.Clinic)
                .ToList();

            return View(veterinarians);
        }
        public IActionResult Create()
        {
            ViewBag.Clinics = _context.Clinics.ToList();
            return View();
        }
        public IActionResult Edit(int id)
        {
            var veterinarian = _context.Veterinarians.Find(id);

            if (veterinarian == null)
            {
                return NotFound();
            }

            ViewBag.Clinics = _context.Clinics.ToList();

            return View(veterinarian);
        }
        public IActionResult Delete(int id)
        {
            var veterinarian = _context.Veterinarians
                .Include(v => v.Clinic)
                .FirstOrDefault(v => v.Id == id);

            if (veterinarian == null)
            {
                return NotFound();
            }

            return View(veterinarian);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var veterinarian = _context.Veterinarians.Find(id);

            if (veterinarian == null)
            {
                return NotFound();
            }

            _context.Veterinarians.Remove(veterinarian);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Veterinarian veterinarian)
        {
            if (id != veterinarian.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingVeterinarian = _context.Veterinarians.Find(id);

                if (existingVeterinarian == null)
                {
                    return NotFound();
                }

                existingVeterinarian.FirstName = veterinarian.FirstName;
                existingVeterinarian.LastName = veterinarian.LastName;
                existingVeterinarian.Specialization = veterinarian.Specialization;
                existingVeterinarian.Phone = veterinarian.Phone;
                existingVeterinarian.Email = veterinarian.Email;
                existingVeterinarian.ClinicId = veterinarian.ClinicId;
                existingVeterinarian.IsActive = veterinarian.IsActive;

                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Clinics = _context.Clinics.ToList();
            return View(veterinarian);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Veterinarian veterinarian)
        {
            if (ModelState.IsValid)
            {
                _context.Veterinarians.Add(veterinarian);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Clinics = _context.Clinics.ToList();
            return View(veterinarian);
        }
    }
}
