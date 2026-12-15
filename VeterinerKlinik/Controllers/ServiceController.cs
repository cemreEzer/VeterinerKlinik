using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;
using Microsoft.AspNetCore.Authorization;

namespace VeterinerKlinik.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ServiceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ServiceController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var services = _context.Services
                .Include(s => s.Clinic)
                .OrderBy(s => s.Name)
                .ToList();

            return View(services);
        }

        public IActionResult Create()
        {
            ViewBag.Clinics = _context.Clinics.ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Service service)
        {
            if (ModelState.IsValid)
            {
                _context.Services.Add(service);
                _context.SaveChanges();

                TempData["Success"] = "Hizmet kaydı oluşturuldu.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Clinics = _context.Clinics.ToList();

            return View(service);
        }
        public IActionResult Edit(int id)
        {
            var service = _context.Services.Find(id);

            if (service == null)
            {
                return NotFound();
            }

            ViewBag.Clinics = _context.Clinics.ToList();

            return View(service);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Service service)
        {
            if (id != service.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingService = _context.Services.Find(id);

                if (existingService == null)
                {
                    return NotFound();
                }

                existingService.Name = service.Name;
                existingService.Description = service.Description;
                existingService.DurationMinutes = service.DurationMinutes;
                existingService.Price = service.Price;
                existingService.IsActive = service.IsActive;
                existingService.ClinicId = service.ClinicId;

                _context.SaveChanges();

                TempData["Success"] = "Hizmet bilgileri güncellendi.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Clinics = _context.Clinics.ToList();

            return View(service);
        }
        public IActionResult Delete(int id)
        {
            var service = _context.Services.Find(id);

            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var service = _context.Services.Find(id);

            if (service == null)
            {
                return NotFound();
            }

            try
            {
                _context.Services.Remove(service);
                _context.SaveChanges();

                TempData["Success"] = "Hizmet kaydı silindi.";
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                TempData["Error"] = "Bu hizmete bağlı randevu kayıtları bulunduğu için silinemiyor. " +
                                    "Bunun yerine hizmeti pasif duruma alabilirsiniz.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}