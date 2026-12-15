using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using VeterinerKlinik.Data;
using VeterinerKlinik.Services;

namespace VeterinerKlinik.McpTools
{
    /// <summary>
    /// Yapay zekâ asistanlarının çağırabileceği MCP araçları.
    /// Tüm iş kuralları AppointmentService üzerinden yürütülür; böylece MVC
    /// sayfaları, REST API ve MCP aynı doğrulamaları paylaşır.
    /// </summary>
    [McpServerToolType]
    public class AppointmentTools
    {
        [McpServerTool(Name = "uygun_saatler", ReadOnly = true)]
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

            var availableTimes = await appointmentService
                .GetAvailableTimesAsync(veterinarianId, serviceId, selectedDate);

            if (availableTimes.Count == 0)
            {
                return "Seçilen tarihte uygun randevu saati bulunamadı.";
            }

            return $"{veterinarian.FirstName} {veterinarian.LastName} için " +
                   $"{selectedDate:dd.MM.yyyy} tarihindeki uygun randevu saatleri: " +
                   string.Join(", ", availableTimes.Select(t => t.ToString(@"hh\:mm")));
        }

        [McpServerTool(Name = "asi_takvimi", ReadOnly = true)]
        [Description("Hayvanın aşı geçmişini ve sonraki aşı tarihlerini listeler. Kullanıcı yalnızca kendi hayvanlarını sorgulayabilir.")]
        [Authorize(Roles = "Admin,Member")]
        public async Task<string> GetVaccineSchedule(
            [Description("Aşı takvimi sorgulanacak hayvanın adı")] string petName,
            ClaimsPrincipal user,
            AppointmentService appointmentService)
        {
            if (user.Identity?.IsAuthenticated != true)
            {
                return "Bu işlem için giriş yapmalısınız.";
            }

            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = user.IsInRole("Admin");

            var schedule = await appointmentService
                .GetVaccineScheduleByNameAsync(petName, userId, isAdmin);

            if (schedule == null)
            {
                return "Hayvan bulunamadı veya bu hayvanı görüntüleme yetkiniz yok.";
            }

            if (schedule.Records.Count == 0)
            {
                return schedule.Pet.Name + " için kayıtlı aşı bulunamadı.";
            }

            var result = schedule.Pet.Name + " adlı hayvanın aşı kayıtları:\n";

            foreach (var vaccine in schedule.Records)
            {
                result += $"- Aşı: {vaccine.VaccineName}, " +
                          $"Uygulama tarihi: {vaccine.ApplicationDate:dd.MM.yyyy}, " +
                          $"Sonraki doz: " +
                          $"{(vaccine.NextDoseDate.HasValue ? vaccine.NextDoseDate.Value.ToString("dd.MM.yyyy") : "Belirtilmemiş")}\n";
            }

            return result;
        }

        [McpServerTool(Name = "randevu_olustur", Destructive = false, Idempotent = false)]
        [Description("Üyenin hayvanı için yeni bir randevu talebi oluşturur. Randevu 'Bekliyor' durumunda kaydedilir. Çakışma varsa nedenini açıklar.")]
        [Authorize(Roles = "Admin,Member")]
        public async Task<string> CreateAppointment(
            [Description("Hayvanın kimlik numarası")] int petId,
            [Description("Veterinerin kimlik numarası")] int veterinarianId,
            [Description("Hizmetin kimlik numarası")] int serviceId,
            [Description("Randevu tarihi ve saati (yyyy-MM-dd HH:mm)")] string appointmentDateTime,
            ClaimsPrincipal user,
            AppointmentService appointmentService)
        {
            if (user.Identity?.IsAuthenticated != true)
            {
                return "Randevu oluşturmak için giriş yapmalısınız.";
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

            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = user.IsInRole("Admin");

            var result = await appointmentService.CreateAppointmentAsync(
                petId,
                veterinarianId,
                serviceId,
                selectedDateTime,
                userId,
                isAdmin);

            return result.Message;
        }

        [McpServerTool(Name = "veteriner_listesi", ReadOnly = true)]
        [Description("Aktif veteriner hekimleri uzmanlık alanlarıyla birlikte listeler.")]
        [Authorize(Roles = "Admin,Veterinarian,Member")]
        public async Task<string> ListVeterinarians(ApplicationDbContext context)
        {
            var veterinarians = await context.Veterinarians
                .Where(v => v.IsActive)
                .OrderBy(v => v.FirstName)
                .Select(v => new
                {
                    v.Id,
                    Name = v.FirstName + " " + v.LastName,
                    v.Specialization
                })
                .ToListAsync();

            if (veterinarians.Count == 0)
            {
                return "Aktif veteriner bulunmuyor.";
            }

            return string.Join(
                "\n",
                veterinarians.Select(v =>
                    $"#{v.Id} - {v.Name} ({v.Specialization})"));
        }
    }
}
