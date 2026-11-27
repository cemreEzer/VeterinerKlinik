
namespace VeterinerKlinik.Models
{
    public class VaccineRecord
    {
        public int Id { get; set; }

        public string VaccineName { get; set; } = string.Empty;

        public DateTime ApplicationDate { get; set; }

        public DateTime? NextDoseDate { get; set; }

        public int PetId { get; set; }

        public Pet? Pet { get; set; }
    }
}
