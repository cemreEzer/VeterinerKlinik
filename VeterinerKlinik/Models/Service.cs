
namespace VeterinerKlinik.Models
{
    public class Service
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int DurationMinutes { get; set; }

        public decimal Price { get; set; }

        public bool IsActive { get; set; } = true;
        public int ClinicId { get; set; }
        public Clinic? Clinic { get; set; }

        public List<Veterinarian> Veterinarians { get; set; } = new();
        public List<Appointment> Appointments { get; set; } = new();
    }
}

