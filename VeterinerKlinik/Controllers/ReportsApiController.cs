using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinik.Services;

namespace VeterinerKlinik.Controllers
{
    /// <summary>
    /// LINQ gruplama ile hizmet türüne göre randevu sayısı ve ciro raporu üreten
    /// REST API. Yalnızca Admin erişebilir. İş kuralı ReportingService ile
    /// MVC rapor sayfasıyla paylaşılır.
    /// </summary>
    [ApiController]
    [Route("api/reports")]
    [Authorize(Roles = "Admin")]
    public class ReportsApiController : ControllerBase
    {
        private readonly ReportingService _reportingService;

        public ReportsApiController(ReportingService reportingService)
        {
            _reportingService = reportingService;
        }

        // GET api/reports/service-revenue?from=2026-12-01&to=2026-12-31
        [HttpGet("service-revenue")]
        public async Task<IActionResult> GetServiceRevenue(
            [FromQuery] string? from,
            [FromQuery] string? to)
        {
            var start = DateTime.Today.AddMonths(-1).Date;
            var end = DateTime.Today.Date;

            if (!string.IsNullOrWhiteSpace(from) &&
                !DateTime.TryParseExact(from, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out start))
            {
                return BadRequest(new { message = "'from' tarihi yyyy-MM-dd biçiminde olmalıdır." });
            }

            if (!string.IsNullOrWhiteSpace(to) &&
                !DateTime.TryParseExact(to, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out end))
            {
                return BadRequest(new { message = "'to' tarihi yyyy-MM-dd biçiminde olmalıdır." });
            }

            if (start > end)
            {
                return BadRequest(new { message = "Başlangıç tarihi bitiş tarihinden sonra olamaz." });
            }

            var report = await _reportingService.GetServiceRevenueAsync(start, end);

            return Ok(new
            {
                from = start.ToString("yyyy-MM-dd"),
                to = end.ToString("yyyy-MM-dd"),
                totalRevenue = report.Sum(item => item.Revenue),
                totalAppointments = report.Sum(item => item.AppointmentCount),
                services = report
            });
        }
    }
}
