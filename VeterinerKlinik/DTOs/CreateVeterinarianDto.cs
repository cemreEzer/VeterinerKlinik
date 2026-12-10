
using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.DTOs
{
    public class CreateVeterinarianDto
    {
        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        public string LastName { get; set; } = "";

        public string? Specialization { get; set; }

        public string? Phone { get; set; }

        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string? Email { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir klinik seçilmelidir.")]
        public int ClinicId { get; set; }
    }
}
