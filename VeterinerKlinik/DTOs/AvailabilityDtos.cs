namespace VeterinerKlinik.DTOs
{
    public class AvailableVeterinarianDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Specialization { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public List<string> AvailableTimes { get; set; } = new();
    }

    public class AvailableTimesDto
    {
        public int VeterinarianId { get; set; }
        public int ServiceId { get; set; }
        public string Date { get; set; } = string.Empty;
        public List<string> AvailableTimes { get; set; } = new();
    }
}
