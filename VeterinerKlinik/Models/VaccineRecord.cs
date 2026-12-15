using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.Models
{
    public class VaccineRecord : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(120, MinimumLength = 2, ErrorMessage = "Aşı adı 2-120 karakter arasında olmalıdır.")]
        [Display(Name = "Aşı Adı")]
        public string VaccineName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Uygulama tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Uygulama Tarihi")]
        public DateTime ApplicationDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Sonraki Doz Tarihi")]
        public DateTime? NextDoseDate { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Bir hayvan seçilmelidir.")]
        [Display(Name = "Hayvan")]
        public int PetId { get; set; }

        public Pet? Pet { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ApplicationDate.Date > DateTime.Today)
            {
                yield return new ValidationResult(
                    "Uygulama tarihi gelecekte olamaz.",
                    new[] { nameof(ApplicationDate) });
            }

            if (NextDoseDate.HasValue && NextDoseDate.Value.Date < ApplicationDate.Date)
            {
                yield return new ValidationResult(
                    "Sonraki doz tarihi, uygulama tarihinden önce olamaz.",
                    new[] { nameof(NextDoseDate) });
            }
        }
    }
}
