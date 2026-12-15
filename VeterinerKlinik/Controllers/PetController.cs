using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.Controllers
{
    [Authorize(Roles = "Admin,Member")]
    public class PetController : Controller
    {
        private static readonly string[] AllowedPhotoExtensions =
            { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        private const long MaxPhotoSizeBytes = 5 * 1024 * 1024;

        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public PetController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult Index()
        {
            var pets = User.IsInRole("Admin")
                ? _context.Pets.OrderBy(p => p.Name).ToList()
                : _context.Pets
                    .Where(p => p.OwnerId == User.FindFirstValue(ClaimTypes.NameIdentifier))
                    .OrderBy(p => p.Name)
                    .ToList();

            return View(pets);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Pet pet)
        {
            ValidatePhoto(pet.PhotoFile);

            if (ModelState.IsValid)
            {
                if (User.IsInRole("Member"))
                {
                    pet.OwnerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                }

                pet.PhotoPath = await SavePhotoAsync(pet.PhotoFile);

                _context.Pets.Add(pet);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Hayvan kaydı oluşturuldu.";
                return RedirectToAction(nameof(Index));
            }

            return View(pet);
        }

        public IActionResult Edit(int id)
        {
            var pet = FindAccessiblePet(id);

            if (pet == null)
            {
                return NotFound();
            }

            return View(pet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Pet pet)
        {
            if (id != pet.Id)
            {
                return NotFound();
            }

            ValidatePhoto(pet.PhotoFile);

            if (ModelState.IsValid)
            {
                var existingPet = FindAccessiblePet(id);

                if (existingPet == null)
                {
                    return NotFound();
                }

                existingPet.Name = pet.Name;
                existingPet.Species = pet.Species;
                existingPet.Breed = pet.Breed;
                existingPet.BirthDate = pet.BirthDate;
                existingPet.Weight = pet.Weight;

                var newPhotoPath = await SavePhotoAsync(pet.PhotoFile);

                if (newPhotoPath != null)
                {
                    DeletePhotoFile(existingPet.PhotoPath);
                    existingPet.PhotoPath = newPhotoPath;
                }

                await _context.SaveChangesAsync();

                TempData["Success"] = "Hayvan bilgileri güncellendi.";
                return RedirectToAction(nameof(Index));
            }

            return View(pet);
        }

        public IActionResult Delete(int id)
        {
            var pet = FindAccessiblePet(id);

            if (pet == null)
            {
                return NotFound();
            }

            return View(pet);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pet = FindAccessiblePet(id);

            if (pet == null)
            {
                return NotFound();
            }

            try
            {
                _context.Pets.Remove(pet);
                await _context.SaveChangesAsync();

                DeletePhotoFile(pet.PhotoPath);

                TempData["Success"] = "Hayvan kaydı silindi.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Bu hayvana bağlı randevu veya aşı kayıtları bulunduğu için silinemiyor. " +
                                    "Önce ilgili kayıtları siliniz.";
            }

            return RedirectToAction(nameof(Index));
        }

        private Pet? FindAccessiblePet(int id)
        {
            return User.IsInRole("Admin")
                ? _context.Pets.Find(id)
                : _context.Pets.FirstOrDefault(p =>
                    p.Id == id &&
                    p.OwnerId == User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        private void ValidatePhoto(IFormFile? photo)
        {
            if (photo == null || photo.Length == 0)
                return;

            if (photo.Length > MaxPhotoSizeBytes)
            {
                ModelState.AddModelError(nameof(Pet.PhotoFile), "Fotoğraf boyutu en fazla 5 MB olabilir.");
                return;
            }

            var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();

            if (!AllowedPhotoExtensions.Contains(extension))
            {
                ModelState.AddModelError(nameof(Pet.PhotoFile),
                    "Yalnızca .jpg, .jpeg, .png, .gif veya .webp uzantılı fotoğraflar yüklenebilir.");
            }
        }

        private async Task<string?> SavePhotoAsync(IFormFile? photo)
        {
            if (photo == null || photo.Length == 0 || !ModelState.IsValid)
                return null;

            var uploadFolder = Path.Combine(_environment.WebRootPath, "uploads", "pets");
            Directory.CreateDirectory(uploadFolder);

            var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();
            var fileName = Guid.NewGuid().ToString("N") + extension;
            var fullPath = Path.Combine(uploadFolder, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await photo.CopyToAsync(stream);

            return "/uploads/pets/" + fileName;
        }

        private void DeletePhotoFile(string? photoPath)
        {
            if (string.IsNullOrWhiteSpace(photoPath) ||
                !photoPath.StartsWith("/uploads/pets/", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var fileName = Path.GetFileName(photoPath);
            var fullPath = Path.Combine(_environment.WebRootPath, "uploads", "pets", fileName);

            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }
    }
}
