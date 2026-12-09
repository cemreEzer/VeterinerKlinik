
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace VeterinerKlinik.Controllers
{
    [Authorize(Roles = "Admin,Veterinarian,Member")]
    public class AppointmentController : Controller
    {

        private bool HasAppointmentConflict(Appointment appointment)
        {
            var newStart = appointment.AppointmentDateTime;
            var newEnd = newStart.AddMinutes(appointment.DurationMinutes);

            return _context.Appointments.Any(a =>
                a.VeterinarianId == appointment.VeterinarianId &&
                a.Id != appointment.Id &&
                a.Status != "İptal Edildi" &&
                newStart < a.AppointmentDateTime.AddMinutes(a.DurationMinutes) &&
                newEnd > a.AppointmentDateTime
            );
        }

        private readonly ApplicationDbContext _context;

        public AppointmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var appointments = _context.Appointments
                .Include(a => a.Pet)
                .Include(a => a.Veterinarian)
                .Include(a => a.Service);

            // Admin bütün randevuları görebilir.
            if (User.IsInRole("Admin"))
            {
                return View(appointments.ToList());
            }

            // Üye yalnızca kendi hayvanlarının randevularını görebilir.
            if (User.IsInRole("Member"))
            {
                return View(appointments
                    .Where(a => a.Pet != null && a.Pet.OwnerId == userId)
                    .ToList());
            }

            // Veteriner yalnızca kendisine ait randevuları görebilir.
            if (User.IsInRole("Veterinarian"))
            {
                return View(appointments
                    .Where(a => a.Veterinarian != null && a.Veterinarian.UserId == userId)
                    .ToList());
            }

            return Forbid();
        }

        // Yeni randevu ekleme sayfasını açar.
        public IActionResult Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (User.IsInRole("Member"))
            {
                ViewBag.Pets = _context.Pets
                    .Where(p => p.OwnerId == userId)
                    .ToList();
            }
            else
            {
                ViewBag.Pets = _context.Pets.ToList();
            }

            ViewBag.Veterinarians = _context.Veterinarians
                .Select(v => new
                {
                    v.Id,
                    FirstName = v.FirstName + " " + v.LastName
                })
                .ToList();

            ViewBag.Services = _context.Services.ToList();

            return View();
        }

        // Yeni randevuyu veritabanına kaydeder.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Appointment appointment)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (User.IsInRole("Veterinarian"))
                return Forbid();

            if (User.IsInRole("Member") &&
                !_context.Pets.Any(p => p.Id == appointment.PetId && p.OwnerId == userId))
            {
                return Forbid();
            }

            var service = _context.Services.Find(appointment.ServiceId);

            if (service == null)
            {
                ModelState.AddModelError("ServiceId", "Geçerli bir hizmet seçiniz.");
            }
            else
            {
                appointment.DurationMinutes = service.DurationMinutes;
                appointment.Price = service.Price;
            }

            appointment.Status = "Bekliyor";
            appointment.ExaminationNote = null;

            if (ModelState.IsValid && service != null)
            {
                if (HasAppointmentConflict(appointment))
                {
                    ModelState.AddModelError("", "Bu veterinerin seçilen saatlerde başka bir randevusu bulunmaktadır.");
                }
                else
                {
                    _context.Appointments.Add(appointment);
                    _context.SaveChanges();

                    return RedirectToAction("Index");
                }
            }

            if (User.IsInRole("Member"))
            {
                ViewBag.Pets = _context.Pets
                    .Where(p => p.OwnerId == userId)
                    .ToList();
            }
            else
            {
                ViewBag.Pets = _context.Pets.ToList();
            }

            ViewBag.Veterinarians = _context.Veterinarians
                .Select(v => new
                {
                    v.Id,
                    FirstName = v.FirstName + " " + v.LastName
                })
                .ToList();

            ViewBag.Services = _context.Services.ToList();

            return View(appointment);
        }

     
        [Authorize(Roles = "Admin")]
        // Randevu düzenleme sayfasını açar.
        public IActionResult Edit(int id)
        {
            var appointment = _context.Appointments.Find(id);

            if (appointment == null)
            {
                return NotFound();
            }

            ViewBag.Pets = _context.Pets.ToList();

            ViewBag.Veterinarians = _context.Veterinarians
                .Select(v => new
                {
                    v.Id,
                    FirstName = v.FirstName + " " + v.LastName
                })
                .ToList();

            ViewBag.Services = _context.Services.ToList();

            return View(appointment);
        }
        
        // Düzenlenen randevuyu kaydeder.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id, Appointment appointment)
        {
            if (id != appointment.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingAppointment = _context.Appointments.Find(id);

                if (existingAppointment == null)
                {
                    return NotFound();
                }

                if (HasAppointmentConflict(appointment))
                {
                    ModelState.AddModelError("", "Bu veterinerin seçilen saatlerde başka bir randevusu bulunmaktadır.");
                }
                else
                {
                    existingAppointment.PetId = appointment.PetId;
                    existingAppointment.VeterinarianId = appointment.VeterinarianId;
                    existingAppointment.ServiceId = appointment.ServiceId;
                    existingAppointment.AppointmentDateTime = appointment.AppointmentDateTime;
                    existingAppointment.DurationMinutes = appointment.DurationMinutes;
                    existingAppointment.Price = appointment.Price;
                    existingAppointment.Status = appointment.Status;
                    existingAppointment.ExaminationNote = appointment.ExaminationNote;

                    _context.SaveChanges();

                    return RedirectToAction("Index");
                }
            }

            ViewBag.Pets = _context.Pets.ToList();

            ViewBag.Veterinarians = _context.Veterinarians
                .Select(v => new
                {
                    v.Id,
                    FirstName = v.FirstName + " " + v.LastName
                })
                .ToList();

            ViewBag.Services = _context.Services.ToList();

            return View(appointment);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Approve(int id)
        {
            var appointment = _context.Appointments
                .Include(a => a.Veterinarian)
                .FirstOrDefault(a => a.Id == id);

            if (appointment == null)
                return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!User.IsInRole("Admin") &&
                (appointment.Veterinarian == null ||
                 appointment.Veterinarian.UserId != userId))
            {
                return Forbid();
            }

            if (appointment.Status != "Bekliyor")
                return BadRequest();

            appointment.Status = "Onaylandı";
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reject(int id)
        {
            var appointment = _context.Appointments
                .Include(a => a.Veterinarian)
                .FirstOrDefault(a => a.Id == id);

            if (appointment == null)
                return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!User.IsInRole("Admin") &&
                (appointment.Veterinarian == null ||
                 appointment.Veterinarian.UserId != userId))
            {
                return Forbid();
            }

            if (appointment.Status != "Bekliyor")
                return BadRequest();

            appointment.Status = "İptal Edildi";
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        [Authorize(Roles = "Admin")]
        // Silme onay sayfasını açar.
        public IActionResult Delete(int id)
        {
            var appointment = _context.Appointments
                .Include(a => a.Pet)
                .Include(a => a.Veterinarian)
                .Include(a => a.Service)
                .FirstOrDefault(a => a.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            return View(appointment);
        }

        // Randevuyu veritabanından siler.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteConfirmed(int id)
        {
            var appointment = _context.Appointments.Find(id);

            if (appointment == null)
            {
                return NotFound();
            }

            _context.Appointments.Remove(appointment);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }


    }
}
