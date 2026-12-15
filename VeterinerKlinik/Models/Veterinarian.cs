using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinik.Models
{
    public class Veterinarian : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad zorunludur.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "Ad 2-60 karakter arasında olmalıdır.")]
        [Display(Name = "Ad")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "Soyad 2-60 karakter arasında olmalıdır.")]
        [Display(Name = "Soyad")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(150, ErrorMessage = "Uzmanlık alanı en fazla 150 karakter olabilir.")]
        [Display(Name = "Uzmanlık Alanı")]
        public string Specialization { get; set; } = string.Empty;

        [StringLength(25, ErrorMessage = "Telefon en fazla 25 karakter olabilir.")]
        [Display(Name = "Telefon")]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [StringLength(150, ErrorMessage = "E-posta en fazla 150 karakter olabilir.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "İşe Başlama Saati")]
        public TimeSpan WorkStartTime { get; set; } = new TimeSpan(9, 0, 0);

        [Display(Name = "İşten Çıkış Saati")]
        public TimeSpan WorkEndTime { get; set; } = new TimeSpan(17, 0, 0);

        [Required(ErrorMessage = "Çalışma günleri zorunludur.")]
        [RegularExpression(@"^[1-7](\s*,\s*[1-7])*$", ErrorMessage = "Çalışma günleri 1-7 arasındaki gün kodlarından oluşmalıdır. Örnek: 1,2,3,4,5")]
        [Display(Name = "Çalışma Günleri")]
        public string WorkingDays { get; set; } = "1,2,3,4,5";

        public string? UserId { get; set; }

        public IdentityUser? User { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Bir klinik seçilmelidir.")]
        [Display(Name = "Klinik")]
        public int ClinicId { get; set; }

        public Clinic? Clinic { get; set; }

        public List<Appointment> Appointments { get; set; } = new();

        public List<Service> Services { get; set; } = new();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (WorkStartTime >= WorkEndTime)
            {
                yield return new ValidationResult(
                    "İşe başlama saati, işten çıkış saatinden önce olmalıdır.",
                    new[] { nameof(WorkStartTime), nameof(WorkEndTime) });
            }
        }
    }
}
