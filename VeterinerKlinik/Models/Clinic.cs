
namespace VeterinerKlinik.Models
{
    public class Clinic
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string WorkingHours { get; set; } = string.Empty;
        public List<Veterinarian> Veterinarians { get; set; } = new();
        public List<Service> Services { get; set; } = new();
    }
}
