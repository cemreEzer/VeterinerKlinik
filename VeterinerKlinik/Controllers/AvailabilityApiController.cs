using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.DTOs;
using VeterinerKlinik.Services;

namespace VeterinerKlinik.Controllers
{
    /// <summary>
    /// Belirli bir hizmet ve tarih için uygun veterinerleri ve saatleri döndüren
    /// REST API. İş kuralları AppointmentService ile paylaşılır.
    /// </summary>
    [ApiController]
    [Route("api/availability")]
    [Authorize(Roles = "Admin,Veterinarian,Member")]
    public class AvailabilityApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly AppointmentService _appointmentService;

        public AvailabilityApiController(
            ApplicationDbContext context,
            AppointmentService appointmentService)
        {
            _context = context;
            _appointmentService = appointmentService;
        }

        // GET api/availability/veterinarians?serviceId=1&date=2026-12-20
        [HttpGet("veterinarians")]
        public async Task<IActionResult> GetAvailableVeterinarians(
            [FromQuery] int serviceId,
            [FromQuery] string date)
        {
            var (valid, selectedDate, error) = ParseDate(date);

            if (serviceId <= 0)
                return BadRequest(new { message = "Geçerli bir serviceId gönderilmelidir." });

            if (!valid)
                return BadRequest(new { message = error });

            var serviceExists = await _context.Services
                .AnyAsync(s => s.Id == serviceId && s.IsActive);

            if (!serviceExists)
                return NotFound(new { message = "Hizmet bulunamadı veya aktif değil." });

            var available = await _appointmentService
                .GetAvailableVeterinariansAsync(serviceId, selectedDate);

            var result = available.Select(item => new AvailableVeterinarianDto
            {
                Id = item.Veterinarian.Id,
                FullName = $"{item.Veterinarian.FirstName} {item.Veterinarian.LastName}",
                Specialization = item.Veterinarian.Specialization,
                Phone = item.Veterinarian.Phone,
                Email = item.Veterinarian.Email,
                AvailableTimes = item.AvailableTimes
                    .Select(t => t.ToString(@"hh\:mm"))
                    .ToList()
            }).ToList();

            return Ok(result);
        }

        // GET api/availability/times?veterinarianId=1&serviceId=1&date=2026-12-20
        [HttpGet("times")]
        public async Task<IActionResult> GetAvailableTimes(
            [FromQuery] int veterinarianId,
            [FromQuery] int serviceId,
            [FromQuery] string date)
        {
            var (valid, selectedDate, error) = ParseDate(date);

            if (veterinarianId <= 0 || serviceId <= 0)
                return BadRequest(new { message = "veterinarianId ve serviceId zorunludur." });

            if (!valid)
                return BadRequest(new { message = error });

            var veterinarianExists = await _context.Veterinarians
                .AnyAsync(v => v.Id == veterinarianId && v.IsActive);

            if (!veterinarianExists)
                return NotFound(new { message = "Veteriner bulunamadı veya aktif değil." });

            var serviceExists = await _context.Services
                .AnyAsync(s => s.Id == serviceId && s.IsActive);

            if (!serviceExists)
                return NotFound(new { message = "Hizmet bulunamadı veya aktif değil." });

            var times = await _appointmentService
                .GetAvailableTimesAsync(veterinarianId, serviceId, selectedDate);

            return Ok(new AvailableTimesDto
            {
                VeterinarianId = veterinarianId,
                ServiceId = serviceId,
                Date = selectedDate.ToString("yyyy-MM-dd"),
                AvailableTimes = times.Select(t => t.ToString(@"hh\:mm")).ToList()
            });
        }

        private static (bool Valid, DateTime Date, string Error) ParseDate(string date)
        {
            if (!DateTime.TryParseExact(
                date,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var parsedDate))
            {
                return (false, default, "Tarih yyyy-MM-dd biçiminde olmalıdır.");
            }

            if (parsedDate.Date < DateTime.Today)
            {
                return (false, default, "Geçmiş bir tarih için uygunluk sorgulanamaz.");
            }

            return (true, parsedDate.Date, string.Empty);
        }
    }
}
