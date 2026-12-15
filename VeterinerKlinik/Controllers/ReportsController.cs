using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.DTOs;
using VeterinerKlinik.Services;

namespace VeterinerKlinik.Controllers
{
    /// <summary>
    /// Admin için hizmet bazlı randevu sayısı ve ciro raporu sayfası.
    /// REST API ile aynı iş kuralını (ReportingService) kullanır.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly ReportingService _reportingService;

        public ReportsController(ReportingService reportingService)
        {
            _reportingService = reportingService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? from, string? to)
        {
            var start = DateTime.Today.AddDays(-30).Date;
            var end = DateTime.Today.Date;

            if (!string.IsNullOrWhiteSpace(from) &&
                !DateTime.TryParseExact(from, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out start))
            {
                ModelState.AddModelError(nameof(from), "Başlangıç tarihi geçersiz; son 30 gün kullanıldı.");
                start = DateTime.Today.AddDays(-30).Date;
            }

            if (!string.IsNullOrWhiteSpace(to) &&
                !DateTime.TryParseExact(to, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out end))
            {
                ModelState.AddModelError(nameof(to), "Bitiş tarihi geçersiz; bugün kullanıldı.");
                end = DateTime.Today.Date;
            }

            if (start > end)
            {
                ModelState.AddModelError(string.Empty, "Başlangıç tarihi bitiş tarihinden sonra olamaz.");
                (start, end) = (end, start);
            }

            var report = await _reportingService.GetServiceRevenueAsync(start, end);

            ViewBag.From = start.ToString("yyyy-MM-dd");
            ViewBag.To = end.ToString("yyyy-MM-dd");
            ViewBag.TotalRevenue = report.Sum(item => item.Revenue);
            ViewBag.TotalAppointments = report.Sum(item => item.AppointmentCount);
            ViewBag.MaxRevenue = report.Count == 0 ? 0m : report.Max(item => item.Revenue);

            return View(report);
        }
    }
}
