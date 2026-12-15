using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;

namespace VeterinerKlinik.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var nextWeek = today.AddDays(7);

            ViewBag.ClinicCount = await _context.Clinics.CountAsync();
            ViewBag.VeterinarianCount = await _context.Veterinarians.CountAsync();
            ViewBag.PetCount = await _context.Pets.CountAsync();
            ViewBag.ServiceCount = await _context.Services.CountAsync();
            ViewBag.AppointmentCount = await _context.Appointments.CountAsync();
            ViewBag.PendingCount = await _context.Appointments
                .CountAsync(a => a.Status == "Bekliyor");
            ViewBag.TodayCount = await _context.Appointments
                .CountAsync(a => a.AppointmentDateTime.Date == today);
            ViewBag.UpcomingVaccineCount = await _context.VaccineRecords
                .CountAsync(v => v.NextDoseDate.HasValue &&
                                 v.NextDoseDate.Value.Date >= today &&
                                 v.NextDoseDate.Value.Date <= nextWeek);

            ViewBag.RecentAppointments = await _context.Appointments
                .Include(a => a.Pet)
                .Include(a => a.Veterinarian)
                .Include(a => a.Service)
                .OrderByDescending(a => a.AppointmentDateTime)
                .Take(6)
                .ToListAsync();

            // Yaklaşan aşı dozları (önümüzdeki 30 gün) — gerçek veritabanından.
            ViewBag.UpcomingVaccines = await _context.VaccineRecords
                .Include(v => v.Pet)
                .Where(v => v.NextDoseDate.HasValue &&
                            v.NextDoseDate.Value.Date >= today &&
                            v.NextDoseDate.Value.Date <= today.AddDays(30))
                .OrderBy(v => v.NextDoseDate)
                .Take(8)
                .ToListAsync();

            return View();
        }
    }
}
