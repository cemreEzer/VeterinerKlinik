using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.Controllers
{
    public class HomeController : Controller
    {
        private static readonly string[] DayNames =
        {
            string.Empty,
            "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar"
        };

        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Ana sayfa; oturum açmış kullanıcının rolüne göre gerçek verilerle
        /// beslenen bir kontrol paneli gösterir. Admin, ayrı yönetim paneline
        /// yönlendirilir.
        /// </summary>
        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return View(new DashboardViewModel());
            }

            if (User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "Admin");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var model = new DashboardViewModel();

            if (User.IsInRole("Veterinarian"))
            {
                await PopulateVeterinarianAsync(model, userId);
            }
            else if (User.IsInRole("Member"))
            {
                await PopulateMemberAsync(model, userId);
            }

            return View(model);
        }

        private async Task PopulateVeterinarianAsync(DashboardViewModel model, string? userId)
        {
            var veterinarian = await _context.Veterinarians
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.UserId == userId);

            if (veterinarian == null)
            {
                return;
            }

            model.Veterinarian = veterinarian;
            model.WorkingDaysDisplay = DescribeWorkingDays(veterinarian.WorkingDays);

            var today = DateTime.Today;
            var now = DateTime.Now;

            var baseQuery = _context.Appointments
                .AsNoTracking()
                .Include(a => a.Pet)
                .Include(a => a.Service)
                .Where(a => a.VeterinarianId == veterinarian.Id);

            model.VetAppointmentCount = await baseQuery.CountAsync();
            model.VetPendingCount = await baseQuery.CountAsync(a => a.Status == "Bekliyor");
            model.VetTodayCount = await baseQuery
                .CountAsync(a => a.AppointmentDateTime >= today &&
                                 a.AppointmentDateTime < today.AddDays(1));
            model.VetNoteCount = await baseQuery
                .CountAsync(a => a.ExaminationNote != null && a.ExaminationNote != "");

            model.TodayAppointments = await baseQuery
                .Where(a => a.AppointmentDateTime >= today &&
                            a.AppointmentDateTime < today.AddDays(1))
                .OrderBy(a => a.AppointmentDateTime)
                .ToListAsync();

            model.PendingApprovals = await baseQuery
                .Where(a => a.Status == "Bekliyor")
                .OrderBy(a => a.AppointmentDateTime)
                .ToListAsync();

            model.UpcomingVetAppointments = await baseQuery
                .Where(a => a.AppointmentDateTime >= now &&
                            (a.Status == "Bekliyor" || a.Status == "Onaylandı"))
                .OrderBy(a => a.AppointmentDateTime)
                .Take(10)
                .ToListAsync();

            model.RecentNotes = await baseQuery
                .Where(a => a.ExaminationNote != null && a.ExaminationNote != "")
                .OrderByDescending(a => a.AppointmentDateTime)
                .Take(5)
                .ToListAsync();

            var patientPetIds = await baseQuery
                .Select(a => a.PetId)
                .Distinct()
                .ToListAsync();

            model.PatientPets = await _context.Pets
                .AsNoTracking()
                .Where(p => patientPetIds.Contains(p.Id))
                .OrderBy(p => p.Name)
                .ToListAsync();

            model.VetPatientCount = model.PatientPets.Count;

            model.PatientVaccines = await _context.VaccineRecords
                .AsNoTracking()
                .Include(v => v.Pet)
                .Where(v => patientPetIds.Contains(v.PetId))
                .OrderByDescending(v => v.ApplicationDate)
                .Take(10)
                .ToListAsync();
        }

        private async Task PopulateMemberAsync(DashboardViewModel model, string? userId)
        {
            var now = DateTime.Now;
            var today = DateTime.Today;

            model.MyPets = await _context.Pets
                .AsNoTracking()
                .Where(p => p.OwnerId == userId)
                .OrderBy(p => p.Name)
                .ToListAsync();

            model.MyPetCount = model.MyPets.Count;

            var appointmentQuery = _context.Appointments
                .AsNoTracking()
                .Include(a => a.Pet)
                .Include(a => a.Veterinarian)
                .Include(a => a.Service)
                .Where(a => a.Pet != null && a.Pet.OwnerId == userId);

            model.MyUpcomingAppointments = await appointmentQuery
                .Where(a => a.AppointmentDateTime >= now &&
                            (a.Status == "Bekliyor" || a.Status == "Onaylandı"))
                .OrderBy(a => a.AppointmentDateTime)
                .Take(10)
                .ToListAsync();

            model.MyUpcomingCount = await appointmentQuery
                .CountAsync(a => a.AppointmentDateTime >= now &&
                                 (a.Status == "Bekliyor" || a.Status == "Onaylandı"));

            model.MyPendingAppointments = await appointmentQuery
                .Where(a => a.Status == "Bekliyor")
                .OrderBy(a => a.AppointmentDateTime)
                .Take(10)
                .ToListAsync();

            model.MyPendingCount = await appointmentQuery
                .CountAsync(a => a.Status == "Bekliyor");

            model.MyCompletedCount = await appointmentQuery
                .CountAsync(a => a.Status == "Tamamlandı");

            var vaccineQuery = _context.VaccineRecords
                .AsNoTracking()
                .Include(v => v.Pet)
                .Where(v => v.Pet != null && v.Pet.OwnerId == userId);

            model.MyUpcomingVaccines = await vaccineQuery
                .Where(v => v.NextDoseDate.HasValue &&
                            v.NextDoseDate.Value >= today)
                .OrderBy(v => v.NextDoseDate)
                .Take(10)
                .ToListAsync();

            model.MyHealthRecords = await vaccineQuery
                .OrderByDescending(v => v.ApplicationDate)
                .Take(10)
                .ToListAsync();
        }

        private static string DescribeWorkingDays(string? workingDays)
        {
            if (string.IsNullOrWhiteSpace(workingDays))
            {
                return "Belirtilmemiş";
            }

            var names = workingDays
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(code => int.TryParse(code, out var number) &&
                                number >= 1 && number <= 7
                    ? DayNames[number]
                    : null)
                .Where(name => name != null)
                .ToList();

            return names.Count == 0 ? "Belirtilmemiş" : string.Join(", ", names);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
