
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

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

                    TempData["Message"] = "Veteriner hesabı başarıyla oluşturuldu.";
                    return RedirectToAction(nameof(Index));
                }

                await _userManager.DeleteAsync(user);

                foreach (var error in roleResult.Errors)
                    ModelState.AddModelError("", error.Description);
            }
            else
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }
        public IActionResult Create()
        {
            ViewBag.Clinics = _context.Clinics.ToList();
            return View(new Veterinarian());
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
                existingVeterinarian.WorkStartTime = veterinarian.WorkStartTime;
                existingVeterinarian.WorkEndTime = veterinarian.WorkEndTime;
                existingVeterinarian.WorkingDays = veterinarian.WorkingDays;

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
