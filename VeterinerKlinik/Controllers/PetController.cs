
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace VeterinerKlinik.Controllers
{
    [Authorize(Roles = "Admin,Member")]
    public class PetController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PetController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var pets = User.IsInRole("Admin")
                ? _context.Pets.ToList()
                : _context.Pets
                    .Where(p => p.OwnerId == User.FindFirstValue(ClaimTypes.NameIdentifier))
                    .ToList();

            return View(pets);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Pet pet)
        {
            if (ModelState.IsValid)
            {
                if (User.IsInRole("Member"))
                {
                    pet.OwnerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                }

                _context.Pets.Add(pet);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(pet);
        }
        public IActionResult Edit(int id)
        {
            var pet = User.IsInRole("Admin")
    ? _context.Pets.Find(id)
    : _context.Pets.FirstOrDefault(p =>
        p.Id == id &&
        p.OwnerId == User.FindFirstValue(ClaimTypes.NameIdentifier));

            if (pet == null)
            {
                return NotFound();
            }

            return View(pet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Pet pet)
        {
            if (id != pet.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingPet = User.IsInRole("Admin")
    ? _context.Pets.Find(id)
    : _context.Pets.FirstOrDefault(p =>
        p.Id == id &&
        p.OwnerId == User.FindFirstValue(ClaimTypes.NameIdentifier));

                if (existingPet == null)
                {
                    return NotFound();
                }

                existingPet.Name = pet.Name;
                existingPet.Species = pet.Species;
                existingPet.Breed = pet.Breed;
                existingPet.BirthDate = pet.BirthDate;
                existingPet.Weight = pet.Weight;

                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(pet);
        }
        public IActionResult Delete(int id)
        {
            var pet = User.IsInRole("Admin")
    ? _context.Pets.Find(id)
    : _context.Pets.FirstOrDefault(p =>
        p.Id == id &&
        p.OwnerId == User.FindFirstValue(ClaimTypes.NameIdentifier));

            if (pet == null)
            {
                return NotFound();
            }

            return View(pet);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var pet = User.IsInRole("Admin")
    ? _context.Pets.Find(id)
    : _context.Pets.FirstOrDefault(p =>
        p.Id == id &&
        p.OwnerId == User.FindFirstValue(ClaimTypes.NameIdentifier));

            if (pet == null)
            {
                return NotFound();
            }

            _context.Pets.Remove(pet);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
