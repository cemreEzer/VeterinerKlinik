
using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;
using VeterinerKlinik.Services;

namespace VeterinerKlinik.McpTools
{
    [McpServerToolType]
    public class AppointmentTools
    {
        [McpServerTool]
        [Description("Belirtilen veterinerin, hizmetin ve tarihin uygun randevu saatlerini listeler.")]
        [Authorize(Roles = "Admin,Veterinarian,Member")]
        public async Task<string> GetAvailableAppointmentTimes(
            [Description("Veterinerin kimlik numarası")] int veterinarianId,
            [Description("Hizmetin kimlik numarası")] int serviceId,
            [Description("Randevu tarihi (yyyy-MM-dd)")] string date,
            ApplicationDbContext context,
            AppointmentService appointmentService)
        {
            if (!DateTime.TryParseExact(
                date,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var selectedDate))
            {
                return "Geçersiz tarih. Tarihi yyyy-MM-dd biçiminde giriniz.";
            }

            var veterinarian = await context.Veterinarians
                .FirstOrDefaultAsync(v => v.Id == veterinarianId);

            if (veterinarian == null || !veterinarian.IsActive)
            {
                return "Veteriner bulunamadı veya aktif değil.";
            }

            var service = await context.Services
                .FirstOrDefaultAsync(s => s.Id == serviceId && s.IsActive);

            if (service == null)
            {
                return "Hizmet bulunamadı veya aktif değil.";
            }

            var availableTimes = new List<string>();

            var startTime = veterinarian.WorkStartTime;
            var endTime = veterinarian.WorkEndTime;

            for (var time = startTime;
                 time.Add(TimeSpan.FromMinutes(service.DurationMinutes)) <= endTime;
                 time = time.Add(TimeSpan.FromMinutes(30)))
            {
                var appointment = new Appointment
                {
                    VeterinarianId = veterinarianId,
                    ServiceId = serviceId,
                    AppointmentDateTime = selectedDate.Date.Add(time),
                    DurationMinutes = service.DurationMinutes,
                    Status = "Bekliyor"
                };

                if (appointmentService.IsWithinWorkingHours(
                        appointment, veterinarian) &&
                    !appointmentService.HasAppointmentConflict(appointment))
                {
                    availableTimes.Add(time.ToString(@"hh\:mm"));
                }
            }

            if (availableTimes.Count == 0)
            {
                return "Seçilen tarihte uygun randevu saati bulunamadı.";
            }

            return "Uygun randevu saatleri: " +
                   string.Join(", ", availableTimes);
        }

        [McpServerTool]
        [Description("Hayvanın aşı geçmişini ve sonraki aşı tarihlerini listeler.")]
        [Authorize(Roles = "Admin,Member")]
        public async Task<string> GetVaccineSchedule(
            [Description("Aşı takvimi sorgulanacak hayvanın adı")] string petName,
            ClaimsPrincipal user,
            ApplicationDbContext context)
        {
            if (user.Identity?.IsAuthenticated != true)
            {
                return "Bu işlem için giriş yapmalısınız.";
            }

            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = user.IsInRole("Admin");

            var petQuery = context.Pets
                .Where(p => p.Name == petName);

            if (!isAdmin)
            {
                petQuery = petQuery.Where(p => p.OwnerId == userId);
            }

            var pet = await petQuery.FirstOrDefaultAsync();

            if (pet == null)
            {
                return "Hayvan bulunamadı veya bu hayvanı görüntüleme yetkiniz yok.";
            }

            var vaccines = await context.VaccineRecords
                .Where(v => v.PetId == pet.Id)
                .OrderBy(v => v.ApplicationDate)
                .ToListAsync();

            if (vaccines.Count == 0)
            {
                return pet.Name + " için kayıtlı aşı bulunamadı.";
            }

            var result = pet.Name + " adlı hayvanın aşı kayıtları:\n";

            foreach (var vaccine in vaccines)
            {
                result += $"- Aşı: {vaccine.VaccineName}, " +
                          $"Uygulama tarihi: {vaccine.ApplicationDate:dd.MM.yyyy}, " +
                          $"Sonraki doz: " +
                          $"{(vaccine.NextDoseDate.HasValue ? vaccine.NextDoseDate.Value.ToString("dd.MM.yyyy") : "Belirtilmemiş")}\n";
            }

            return result;
        }

        [McpServerTool]
        [Description("Üyenin hayvanı için yeni bir randevu talebi oluşturur. Randevu Bekliyor durumunda kaydedilir.")]
        [Authorize(Roles = "Admin,Member")]
        public async Task<string> CreateAppointment(
            [Description("Hayvanın kimlik numarası")] int petId,
            [Description("Veterinerin kimlik numarası")] int veterinarianId,
            [Description("Hizmetin kimlik numarası")] int serviceId,
            [Description("Randevu tarihi ve saati (yyyy-MM-dd HH:mm)")] string appointmentDateTime,
            ClaimsPrincipal user,
            ApplicationDbContext context,
            AppointmentService appointmentService)
        {
            if (user.Identity?.IsAuthenticated != true)
            {
                return "Randevu oluşturmak için giriş yapmalısınız.";
            }

            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = user.IsInRole("Admin");

            var petQuery = context.Pets.Where(p => p.Id == petId);

            if (!isAdmin)
            {
                petQuery = petQuery.Where(p => p.OwnerId == userId);
            }

            var pet = await petQuery.FirstOrDefaultAsync();

            if (pet == null)
            {
                return "Hayvan bulunamadı veya bu hayvan için randevu oluşturma yetkiniz yok.";
            }

            var veterinarian = await context.Veterinarians
                .FirstOrDefaultAsync(v => v.Id == veterinarianId && v.IsActive);

            if (veterinarian == null)
            {
                return "Veteriner bulunamadı veya aktif değil.";
            }

            var service = await context.Services
                .FirstOrDefaultAsync(s => s.Id == serviceId && s.IsActive);

            if (service == null)
            {
                return "Hizmet bulunamadı veya aktif değil.";
            }

            if (!DateTime.TryParseExact(
                appointmentDateTime,
                "yyyy-MM-dd HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var selectedDateTime))
            {
                return "Geçersiz tarih veya saat. Örnek: 2026-12-15 10:30";
            }

            if (selectedDateTime <= DateTime.Now)
            {
                return "Geçmiş bir tarih veya saat için randevu oluşturulamaz.";
            }

            var appointment = new Appointment
            {
                PetId = petId,
                VeterinarianId = veterinarianId,
                ServiceId = serviceId,
                AppointmentDateTime = selectedDateTime,
                DurationMinutes = service.DurationMinutes,
                Price = service.Price,
                Status = "Bekliyor"
            };

            if (!appointmentService.IsWithinWorkingHours(appointment, veterinarian))
            {
                return "Seçilen tarih veya saat veterinerin çalışma saatlerine uygun değil.";
            }

            if (appointmentService.HasAppointmentConflict(appointment))
            {
                return "Seçilen saatte veterinerin başka bir randevusu var. Lütfen başka bir saat seçiniz.";
            }

            context.Appointments.Add(appointment);
            await context.SaveChangesAsync();

            return $"Randevu talebiniz oluşturuldu. Randevu numarası: {appointment.Id}. Durum: Bekliyor.";
        }


    }
}
