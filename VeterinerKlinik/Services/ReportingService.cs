using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.DTOs;

namespace VeterinerKlinik.Services
{
    /// <summary>
    /// Hizmet türüne göre randevu sayısı ve ciro raporunu üreten ortak servis.
    /// Hem REST API (ReportsApiController) hem de MVC rapor sayfası
    /// (ReportsController) aynı iş kuralını bu sınıf üzerinden kullanır.
    /// </summary>
    public class ReportingService
    {
        private readonly ApplicationDbContext _context;

        public ReportingService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Verilen tarih aralığında onaylanmış/tamamlanmış randevuları LINQ ile
        /// hizmet bazında gruplayarak randevu sayısı ve ciro döndürür.
        /// </summary>
        public async Task<List<ServiceRevenueDto>> GetServiceRevenueAsync(
            DateTime startDate,
            DateTime endDate)
        {
            var start = startDate.Date;
            var endExclusive = endDate.Date.AddDays(1);

            return await _context.Appointments
                .Where(a =>
                    (a.Status == "Onaylandı" || a.Status == "Tamamlandı") &&
                    a.AppointmentDateTime >= start &&
                    a.AppointmentDateTime < endExclusive)
                .GroupBy(a => new { a.ServiceId, ServiceName = a.Service!.Name })
                .Select(group => new ServiceRevenueDto
                {
                    ServiceId = group.Key.ServiceId,
                    ServiceName = group.Key.ServiceName,
                    AppointmentCount = group.Count(),
                    Revenue = group.Sum(a => a.Price)
                })
                .OrderByDescending(item => item.Revenue)
                .ToListAsync();
        }
    }
}
