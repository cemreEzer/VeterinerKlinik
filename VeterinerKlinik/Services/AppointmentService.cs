
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.Services
{
    public class AppointmentService
    {
        private readonly ApplicationDbContext _context;

        public AppointmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public bool HasAppointmentConflict(Appointment appointment)
        {
            var newStart = appointment.AppointmentDateTime;
            var newEnd = newStart.AddMinutes(appointment.DurationMinutes);

            return _context.Appointments.Any(a =>
                a.VeterinarianId == appointment.VeterinarianId &&
                a.Id != appointment.Id &&
                a.Status != "İptal Edildi" &&
                newStart < a.AppointmentDateTime.AddMinutes(a.DurationMinutes) &&
                newEnd > a.AppointmentDateTime
            );
        }

        public bool IsWithinWorkingHours(Appointment appointment, Veterinarian veterinarian)
        {
            var dayOfWeek = (int)appointment.AppointmentDateTime.DayOfWeek;
            var dayNumber = dayOfWeek == 0 ? 7 : dayOfWeek;

            var workingDays = veterinarian.WorkingDays
                .Split(',', StringSplitOptions.RemoveEmptyEntries);

            if (!workingDays.Contains(dayNumber.ToString()))
                return false;

            var startTime = appointment.AppointmentDateTime.TimeOfDay;
            var endTime = startTime.Add(
                TimeSpan.FromMinutes(appointment.DurationMinutes));

            return startTime >= veterinarian.WorkStartTime &&
                   endTime <= veterinarian.WorkEndTime;
        }
    }
}
