using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.Controllers
{
    [Authorize(Roles = "Admin")]
    public class VeterinarianController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public VeterinarianController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var veterinarians = _context.Veterinarians
                .Include(v => v.Clinic)
                .Include(v => v.Services)
                .OrderBy(v => v.FirstName)
                .ThenBy(v => v.LastName)
                .ToList();

            return View(veterinarians);
        }

        [HttpGet]
        public IActionResult CreateAccount(int id)
        {
            var veterinarian = _context.Veterinarians.Find(id);

            if (veterinarian == null)
                return NotFound();

            if (veterinarian.UserId != null)
            {
                TempData["Message"] = "Bu veterinerin zaten bir hesabı var.";
                return RedirectToAction(nameof(Index));
            }

            var model = new CreateVeterinarianAccountViewModel
            {
                VeterinarianId = veterinarian.Id,
                Email = veterinarian.Email
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAccount(CreateVeterinarianAccountViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var veterinarian = _context.Veterinarians.Find(model.VeterinarianId);

            if (veterinarian == null)
                return NotFound();

            if (veterinarian.UserId != null)
            {
                TempData["Message"] = "Bu veterinerin zaten bir hesabı var.";
                return RedirectToAction(nameof(Index));
            }

            var user = new IdentityUser
            {
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                var roleResult = await _userManager.AddToRoleAsync(user, "Veterinarian");

                if (roleResult.Succeeded)
                {
                    veterinarian.UserId = user.Id;
                    _context.SaveChanges();

                    TempData["Success"] = "Veteriner hesabı başarıyla oluşturuldu.";
                    return RedirectToAction(nameof(Index));
                }

                await _userManager.DeleteAsync(user);

                foreach (var error in roleResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
            }
            else
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        public IActionResult Create()
        {
            PopulateFormLists();
            return View(new Veterinarian());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Veterinarian veterinarian, int[] serviceIds)
        {
            if (ModelState.IsValid)
            {
                AssignServices(veterinarian, serviceIds);

                _context.Veterinarians.Add(veterinarian);
                _context.SaveChanges();

                TempData["Success"] = "Veteriner kaydı oluşturuldu.";
                return RedirectToAction(nameof(Index));
            }

            PopulateFormLists();
            return View(veterinarian);
        }

        public IActionResult Edit(int id)
        {
            var veterinarian = _context.Veterinarians
                .Include(v => v.Services)
                .FirstOrDefault(v => v.Id == id);

            if (veterinarian == null)
            {
                return NotFound();
            }

            PopulateFormLists();
            return View(veterinarian);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Veterinarian veterinarian, int[] serviceIds)
        {
            if (id != veterinarian.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingVeterinarian = _context.Veterinarians
                    .Include(v => v.Services)
                    .FirstOrDefault(v => v.Id == id);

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
                existingVeterinarian.WorkStartTime = veterinarian.WorkStartTime;
                existingVeterinarian.WorkEndTime = veterinarian.WorkEndTime;
                existingVeterinarian.WorkingDays = veterinarian.WorkingDays;

                existingVeterinarian.Services.Clear();
                AssignServices(existingVeterinarian, serviceIds);

                _context.SaveChanges();

                TempData["Success"] = "Veteriner bilgileri güncellendi.";
                return RedirectToAction(nameof(Index));
            }

            PopulateFormLists();
            return View(veterinarian);
        }

        public IActionResult Delete(int id)
        {
            var veterinarian = _context.Veterinarians
                .Include(v => v.Clinic)
                .Include(v => v.Services)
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

            try
            {
                _context.Veterinarians.Remove(veterinarian);
                _context.SaveChanges();

                TempData["Success"] = "Veteriner kaydı silindi.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Bu veterinerin randevuları bulunduğu için silinemiyor. " +
                                    "Bunun yerine veterineri pasif duruma alabilirsiniz.";
            }

            return RedirectToAction(nameof(Index));
        }

        private void PopulateFormLists()
        {
            ViewBag.Clinics = _context.Clinics.OrderBy(c => c.Name).ToList();
            ViewBag.Services = _context.Services
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .ToList();
        }

        private void AssignServices(Veterinarian veterinarian, int[]? serviceIds)
        {
            if (serviceIds == null || serviceIds.Length == 0)
                return;

            var services = _context.Services
                .Where(s => serviceIds.Contains(s.Id))
                .ToList();

            foreach (var service in services)
            {
                veterinarian.Services.Add(service);
            }
        }
    }
}
