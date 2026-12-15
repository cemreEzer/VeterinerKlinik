using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinik.Models
{
    public class Pet : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hayvan adı zorunludur.")]
        [StringLength(60, MinimumLength = 1, ErrorMessage = "Hayvan adı en fazla 60 karakter olabilir.")]
        [Display(Name = "Hayvan Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür zorunludur.")]
        [StringLength(60, ErrorMessage = "Tür en fazla 60 karakter olabilir.")]
        [Display(Name = "Tür")]
        public string Species { get; set; } = string.Empty;

        [StringLength(80, ErrorMessage = "Irk en fazla 80 karakter olabilir.")]
        [Display(Name = "Irk")]
        public string Breed { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateTime BirthDate { get; set; }

        [Range(0.01, 500, ErrorMessage = "Ağırlık 0,01 ile 500 kg arasında olmalıdır.")]
        [Display(Name = "Ağırlık (kg)")]
        public decimal Weight { get; set; }

        [Display(Name = "Fotoğraf")]
        public string? PhotoPath { get; set; }

        [NotMapped]
        [Display(Name = "Fotoğraf Yükle")]
        public IFormFile? PhotoFile { get; set; }

        public string? OwnerId { get; set; }

        public IdentityUser? Owner { get; set; }

        public List<VaccineRecord> VaccineRecords { get; set; } = new();

        public List<Appointment> Appointments { get; set; } = new();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (BirthDate.Date > DateTime.Today)
            {
                yield return new ValidationResult(
                    "Doğum tarihi gelecekte olamaz.",
                    new[] { nameof(BirthDate) });
            }
        }
    }
}
