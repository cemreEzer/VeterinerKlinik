using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        [StringLength(120, MinimumLength = 2, ErrorMessage = "Hizmet adı 2-120 karakter arasında olmalıdır.")]
        [Display(Name = "Hizmet Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string Description { get; set; } = string.Empty;

        [Range(5, 480, ErrorMessage = "Hizmet süresi 5-480 dakika arasında olmalıdır.")]
        [Display(Name = "Süre (dakika)")]
        public int DurationMinutes { get; set; }

        [Range(0, 1000000, ErrorMessage = "Ücret 0 ile 1.000.000 arasında olmalıdır.")]
        [Display(Name = "Ücret (₺)")]
        public decimal Price { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        [Range(1, int.MaxValue, ErrorMessage = "Bir klinik seçilmelidir.")]
        [Display(Name = "Klinik")]
        public int ClinicId { get; set; }

        public Clinic? Clinic { get; set; }

        public List<Veterinarian> Veterinarians { get; set; } = new();
        public List<Appointment> Appointments { get; set; } = new();
    }
}
