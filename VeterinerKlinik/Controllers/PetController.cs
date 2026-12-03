
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.Controllers
{
    public class PetController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PetController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var pets = _context.Pets.ToList();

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
                _context.Pets.Add(pet);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(pet);
        }
        public IActionResult Edit(int id)
        {
            var pet = _context.Pets.Find(id);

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
                var existingPet = _context.Pets.Find(id);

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
            var pet = _context.Pets.Find(id);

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
            var pet = _context.Pets.Find(id);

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
