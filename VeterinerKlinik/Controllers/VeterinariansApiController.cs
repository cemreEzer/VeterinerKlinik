
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.DTOs;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Veterinarian")]
    public class VeterinariansApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public VeterinariansApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool? isActive)
        {
            var query = _context.Veterinarians.AsQueryable();

            if (isActive.HasValue)
            {
                query = query.Where(v => v.IsActive == isActive.Value);
            }

            var veterinarians = await query
                .Select(v => new VeterinarianDto
                {
                    Id = v.Id,
                    FullName = v.FirstName + " " + v.LastName,
                    Specialization = v.Specialization,
                    Phone = v.Phone,
                    Email = v.Email,
                    IsActive = v.IsActive
                })
                .ToListAsync();

            return Ok(veterinarians);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var veterinarian = await _context.Veterinarians
                .Where(v => v.Id == id)
                .Select(v => new VeterinarianDto
                {
                    Id = v.Id,
                    FullName = v.FirstName + " " + v.LastName,
                    Specialization = v.Specialization,
                    Phone = v.Phone,
                    Email = v.Email,
                    IsActive = v.IsActive
                })
                .FirstOrDefaultAsync();

            if (veterinarian == null)
            {
                return NotFound();
            }

            return Ok(veterinarian);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateVeterinarianDto dto)
        {
            var veterinarian = new Veterinarian
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Specialization = dto.Specialization,
                Phone = dto.Phone,
                Email = dto.Email,
                ClinicId = dto.ClinicId,
                IsActive = true
            };

            _context.Veterinarians.Add(veterinarian);
            await _context.SaveChangesAsync();

            var result = new VeterinarianDto
            {
                Id = veterinarian.Id,
                FullName = veterinarian.FirstName + " " + veterinarian.LastName,
                Specialization = veterinarian.Specialization,
                Phone = veterinarian.Phone,
                Email = veterinarian.Email,
                IsActive = veterinarian.IsActive
            };

            return CreatedAtAction(nameof(GetById), new { id = veterinarian.Id }, result);
        }

    }
}
