using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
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

        public IActionResult Index()
        {
            ViewBag.ClinicCount = _context.Clinics.Count();
            ViewBag.VeterinarianCount = _context.Veterinarians.Count();
            ViewBag.PetCount = _context.Pets.Count();
            ViewBag.ServiceCount = _context.Services.Count();
            ViewBag.AppointmentCount = _context.Appointments.Count();

            return View();
        }
    }
}
