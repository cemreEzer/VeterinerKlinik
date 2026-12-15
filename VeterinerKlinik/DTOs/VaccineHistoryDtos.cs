namespace VeterinerKlinik.DTOs
{
    public class VaccineRecordDto
    {
        public int Id { get; set; }
        public string VaccineName { get; set; } = string.Empty;
        public DateTime ApplicationDate { get; set; }
        public DateTime? NextDoseDate { get; set; }
    }

    public class PetVaccineHistoryDto
    {
        public int PetId { get; set; }
        public string PetName { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public List<VaccineRecordDto> Vaccines { get; set; } = new();
    }
}
