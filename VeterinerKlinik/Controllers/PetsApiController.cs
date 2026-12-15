using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.DTOs;
using VeterinerKlinik.Services;

namespace VeterinerKlinik.Controllers
{
    /// <summary>
    /// Evcil hayvanların aşı geçmişini DTO olarak döndüren REST API.
    /// Üye yalnızca kendi hayvanının verisini görebilir; başka bir hayvanın
    /// kimliği istendiğinde 403 döner (IDOR koruması).
    /// </summary>
    [ApiController]
    [Route("api/pets")]
    [Authorize(Roles = "Admin,Member")]
    public class PetsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly AppointmentService _appointmentService;

        public PetsApiController(
            ApplicationDbContext context,
            AppointmentService appointmentService)
        {
            _context = context;
            _appointmentService = appointmentService;
        }

        // GET api/pets/5/vaccines
        [HttpGet("{id:int}/vaccines")]
        public async Task<IActionResult> GetVaccines(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            var schedule = await _appointmentService
                .GetVaccineScheduleAsync(id, userId, isAdmin);

            if (schedule == null)
            {
                var petExists = await _context.Pets.AnyAsync(p => p.Id == id);

                if (!petExists)
                    return NotFound(new { message = "Hayvan bulunamadı." });

                return Forbid();
            }

            var result = new PetVaccineHistoryDto
            {
                PetId = schedule.Pet.Id,
                PetName = schedule.Pet.Name,
                Species = schedule.Pet.Species,
                Vaccines = schedule.Records.Select(v => new VaccineRecordDto
                {
                    Id = v.Id,
                    VaccineName = v.VaccineName,
                    ApplicationDate = v.ApplicationDate,
                    NextDoseDate = v.NextDoseDate
                }).ToList()
            };

            return Ok(result);
        }
    }
}
