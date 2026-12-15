using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Bir hayvan seçilmelidir.")]
        [Display(Name = "Hayvan")]
        public int PetId { get; set; }

        public Pet? Pet { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Bir veteriner seçilmelidir.")]
        [Display(Name = "Veteriner")]
        public int VeterinarianId { get; set; }

        public Veterinarian? Veterinarian { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Bir hizmet seçilmelidir.")]
        [Display(Name = "Hizmet")]
        public int ServiceId { get; set; }

        public Service? Service { get; set; }

        [Required(ErrorMessage = "Randevu tarihi ve saati zorunludur.")]
        [Display(Name = "Randevu Tarihi ve Saati")]
        public DateTime AppointmentDateTime { get; set; }

        public int DurationMinutes { get; set; }

        public decimal Price { get; set; }

        public string Status { get; set; } = "Bekliyor";

        public string? ExaminationNote { get; set; }
    }
}
