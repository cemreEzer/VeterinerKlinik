using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinik.Models
{
    public class Pet
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Species { get; set; } = string.Empty;

        public string Breed { get; set; } = string.Empty;

        public DateTime BirthDate { get; set; }

        public decimal Weight { get; set; }

        public string? PhotoPath { get; set; }
        public string? OwnerId { get; set; }

        public IdentityUser? Owner { get; set; }

        public List<VaccineRecord> VaccineRecords { get; set; } = new();

        public List<Appointment> Appointments { get; set; } = new();
    }
}
