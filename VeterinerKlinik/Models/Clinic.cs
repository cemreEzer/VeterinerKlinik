using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.Models
{
    public class Clinic
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Klinik adı zorunludur.")]
        [StringLength(120, MinimumLength = 2, ErrorMessage = "Klinik adı 2-120 karakter arasında olmalıdır.")]
        [Display(Name = "Klinik Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres zorunludur.")]
        [StringLength(300, ErrorMessage = "Adres en fazla 300 karakter olabilir.")]
        [Display(Name = "Adres")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon zorunludur.")]
        [StringLength(25, ErrorMessage = "Telefon en fazla 25 karakter olabilir.")]
        [Display(Name = "Telefon")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Çalışma saatleri zorunludur.")]
        [StringLength(120, ErrorMessage = "Çalışma saatleri en fazla 120 karakter olabilir.")]
        [Display(Name = "Çalışma Saatleri")]
        public string WorkingHours { get; set; } = string.Empty;

        public List<Veterinarian> Veterinarians { get; set; } = new();
        public List<Service> Services { get; set; } = new();
    }
}
