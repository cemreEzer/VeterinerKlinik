
namespace VeterinerKlinik.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public int PetId { get; set; }
        public Pet? Pet { get; set; }

        public int VeterinarianId { get; set; }
        public Veterinarian? Veterinarian { get; set; }

        public int ServiceId { get; set; }
        public Service? Service { get; set; }

        public DateTime AppointmentDateTime { get; set; }

        public int DurationMinutes { get; set; }

        public decimal Price { get; set; }

        public string Status { get; set; } = "Bekliyor";

        public string? ExaminationNote { get; set; }
    }
}
