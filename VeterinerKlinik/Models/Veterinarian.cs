using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinik.Models
{
    public class Veterinarian
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Specialization { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
        public TimeSpan WorkStartTime { get; set; } = new TimeSpan(9, 0, 0);

        public TimeSpan WorkEndTime { get; set; } = new TimeSpan(17, 0, 0);

        public string WorkingDays { get; set; } = "1,2,3,4,5";
        public string? UserId { get; set; }

        public IdentityUser? User { get; set; }
        public int ClinicId { get; set; }
        public Clinic? Clinic { get; set; }

        public List<Appointment> Appointments { get; set; } = new();

        public List<Service> Services { get; set; } = new();
    }
}
