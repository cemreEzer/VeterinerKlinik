using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;
using VeterinerKlinik.Services;

namespace VeterinerKlinik.Controllers
{
    [Authorize(Roles = "Admin,Veterinarian,Member")]
    public class AppointmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AppointmentService _appointmentService;

        public AppointmentController(
            ApplicationDbContext context,
            AppointmentService appointmentService)
        {
            _context = context;
            _appointmentService = appointmentService;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var appointments = _context.Appointments
                .AsNoTracking()
                .Include(a => a.Pet)
                .Include(a => a.Veterinarian)
                .Include(a => a.Service)
                .AsQueryable();

            // Admin bütün randevuları görebilir.
            if (User.IsInRole("Admin"))
            {
                return View(appointments
                    .OrderBy(a => a.AppointmentDateTime)
                    .ToList());
            }

            // Üye yalnızca kendi hayvanlarının randevularını görebilir.
            if (User.IsInRole("Member"))
            {
                return View(appointments
                    .Where(a => a.Pet != null && a.Pet.OwnerId == userId)
                    .OrderBy(a => a.AppointmentDateTime)
                    .ToList());
            }

            // Veteriner yalnızca kendisine ait randevuları görebilir.
            if (User.IsInRole("Veterinarian"))
            {
                return View(appointments
                    .Where(a => a.Veterinarian != null && a.Veterinarian.UserId == userId)
                    .OrderBy(a => a.AppointmentDateTime)
                    .ToList());
            }

            return Forbid();
        }

        // Yeni randevu ekleme sayfasını açar.
        [Authorize(Roles = "Admin,Member")]
        public IActionResult Create()
        {
            PopulateAppointmentForm();
            return View();
        }

        // Yeni randevu talebini ortak servis katmanı üzerinden kaydeder.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Member")]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            if (!ModelState.IsValid)
            {
                PopulateAppointmentForm();
                return View(appointment);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _appointmentService.CreateAppointmentAsync(
                appointment.PetId,
                appointment.VeterinarianId,
                appointment.ServiceId,
                appointment.AppointmentDateTime,
                userId,
                User.IsInRole("Admin"));

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, result.Message);
            PopulateAppointmentForm();
            return View(appointment);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var appointment = _context.Appointments.Find(id);

            if (appointment == null)
            {
                return NotFound();
            }

            PopulateAppointmentForm();
            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Appointment appointment)
        {
            if (id != appointment.Id)
            {
                return NotFound();
            }

            var existingAppointment = _context.Appointments.Find(id);

            if (existingAppointment == null)
            {
                return NotFound();
            }

            var service = _context.Services.Find(appointment.ServiceId);

            if (service == null)
            {
                ModelState.AddModelError(nameof(Appointment.ServiceId), "Geçerli bir hizmet seçiniz.");
            }
            else
            {
                appointment.DurationMinutes = service.DurationMinutes;
                appointment.Price = service.Price;
            }

            if (ModelState.IsValid && service != null)
            {
                var veterinarian = _context.Veterinarians
    .Include(v => v.Clinic)
    .FirstOrDefault(v => v.Id == appointment.VeterinarianId);

                if (veterinarian == null)
                {
                    ModelState.AddModelError(string.Empty, "Seçilen veteriner bulunamadı.");
                }
                else if (!veterinarian.IsActive)
                {
                    ModelState.AddModelError(string.Empty, "Seçilen veteriner aktif değildir.");
                }
                else if (!await _appointmentService.VeterinarianOffersServiceAsync(veterinarian.Id, service.Id))
                {
                    ModelState.AddModelError(string.Empty, "Seçilen veteriner bu hizmeti vermemektedir.");
                }
                else if (!_appointmentService.IsWithinWorkingHours(appointment, veterinarian))
                {
                    ModelState.AddModelError(string.Empty, "Randevu, veterinerin çalışma günü veya saatleri dışındadır.");
                }
                else if (veterinarian.Clinic == null)
                {
                    ModelState.AddModelError(string.Empty, "Veterinerin bağlı olduğu klinik bulunamadı.");
                }
                else if (!_appointmentService.IsWithinClinicWorkingHours(appointment, veterinarian.Clinic))
                {
                    ModelState.AddModelError(string.Empty, "Randevu, kliniğin çalışma günü veya saatleri dışındadır.");
                }
                else if (_appointmentService.HasAppointmentConflict(appointment))
                {
                    ModelState.AddModelError(string.Empty, "Bu veterinerin seçilen saatlerde başka bir randevusu bulunmaktadır.");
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

                    TempData["Success"] = "Randevu güncellendi.";
                    return RedirectToAction(nameof(Index));
                }
            }

            PopulateAppointmentForm();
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

            if (!CanManageAppointment(appointment))
                return Forbid();

            if (appointment.Status != "Bekliyor")
                return BadRequest();

            appointment.Status = "Onaylandı";
            _context.SaveChanges();

            TempData["Success"] = "Randevu onaylandı.";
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

            if (!CanManageAppointment(appointment))
                return Forbid();

            if (appointment.Status != "Bekliyor")
                return BadRequest();

            appointment.Status = "İptal Edildi";
            _context.SaveChanges();

            TempData["Success"] = "Randevu reddedildi.";
            return RedirectToAction(nameof(Index));
        }

        // Veterinerin, tamamlanan/onaylanan randevu için muayene notu girmesini sağlar.
        [HttpGet]
        [Authorize(Roles = "Admin,Veterinarian")]
        public IActionResult Note(int id)
        {
            var appointment = _context.Appointments
                .Include(a => a.Pet)
                .Include(a => a.Veterinarian)
                .Include(a => a.Service)
                .FirstOrDefault(a => a.Id == id);

            if (appointment == null)
                return NotFound();

            if (!CanManageAppointment(appointment))
                return Forbid();

            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Veterinarian")]
        public IActionResult Note(int id, string? examinationNote, bool markCompleted)
        {
            var appointment = _context.Appointments
                .Include(a => a.Veterinarian)
                .FirstOrDefault(a => a.Id == id);

            if (appointment == null)
                return NotFound();

            if (!CanManageAppointment(appointment))
                return Forbid();

            if (appointment.Status != "Onaylandı" && appointment.Status != "Tamamlandı")
            {
                TempData["Error"] = "Yalnızca onaylanmış randevulara muayene notu girilebilir.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(examinationNote))
            {
                TempData["Error"] = "Muayene notu boş olamaz.";
                return RedirectToAction(nameof(Note), new { id });
            }

            appointment.ExaminationNote = examinationNote.Trim();

            if (markCompleted)
            {
                appointment.Status = "Tamamlandı";
            }

            _context.SaveChanges();

            TempData["Success"] = "Muayene notu kaydedildi.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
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

            TempData["Success"] = "Randevu silindi.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>Admin her randevuyu, veteriner yalnızca kendi randevusunu yönetebilir.</summary>
        private bool CanManageAppointment(Appointment appointment)
        {
            if (User.IsInRole("Admin"))
                return true;

            if (!User.IsInRole("Veterinarian"))
                return false;

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return appointment.Veterinarian != null && appointment.Veterinarian.UserId == userId;
        }

        /// <summary>Randevu formundaki hayvan, veteriner, hizmet listelerini doldurur.</summary>
        private void PopulateAppointmentForm()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            ViewBag.Pets = User.IsInRole("Admin")
                ? _context.Pets.OrderBy(p => p.Name).ToList()
                : _context.Pets
                    .Where(p => p.OwnerId == userId)
                    .OrderBy(p => p.Name)
                    .ToList();

            var veterinarians = _context.Veterinarians
                .Include(v => v.Services)
                .Where(v => v.IsActive)
                .OrderBy(v => v.FirstName)
                .ThenBy(v => v.LastName)
                .ToList();

            ViewBag.Veterinarians = veterinarians
                .Select(v => new
                {
                    v.Id,
                    FirstName = v.FirstName + " " + v.LastName
                })
                .ToList();

            ViewBag.Services = _context.Services
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .ToList();

            // Hizmet seçildiğinde veteriner listesini istemci tarafında filtrelemek için.
            var vetServiceMap = veterinarians.ToDictionary(
                v => v.Id,
                v => v.Services.Select(s => s.Id).ToList());

            ViewBag.VetServiceMap = JsonSerializer.Serialize(vetServiceMap);

            // Hizmet seçildiğinde süre/ücret bilgisini ve müsait saatleri
            // istemci tarafında göstermek için.
            var serviceInfo = _context.Services
                .Where(s => s.IsActive)
                .Select(s => new { s.Id, s.DurationMinutes, Price = s.Price })
                .ToList()
                .ToDictionary(
                    s => s.Id,
                    s => new { s.DurationMinutes, s.Price });

            ViewBag.ServiceInfoMap = JsonSerializer.Serialize(serviceInfo);
        }
    }
}
