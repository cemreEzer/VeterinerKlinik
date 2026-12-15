namespace VeterinerKlinik.DTOs
{
    public class ServiceRevenueDto
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public int AppointmentCount { get; set; }
        public decimal Revenue { get; set; }
    }
}
