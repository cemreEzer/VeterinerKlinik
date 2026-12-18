using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.Services
{
    /// <summary>
    /// Randevu, uygunluk ve aşı takvimi ile ilgili iş kurallarının tek merkezde
    /// toplandığı servis. MVC denetleyicileri, REST API ve MCP araçları bu sınıfı
    /// ortak olarak kullanır.
    /// </summary>
    public class AppointmentService
    {
        public const int SlotStepMinutes = 30;

        private readonly ApplicationDbContext _context;

        public AppointmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>Yeni randevunun aynı veterinerin başka bir randevusuyla çakışıp çakışmadığını kontrol eder.</summary>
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

        /// <summary>Randevunun veterinerin çalışma günü ve saatleri içinde olup olmadığını kontrol eder.</summary>
        public bool IsWithinWorkingHours(Appointment appointment, Veterinarian veterinarian)
        {
            var dayOfWeek = (int)appointment.AppointmentDateTime.DayOfWeek;
            var dayNumber = dayOfWeek == 0 ? 7 : dayOfWeek;

            var workingDays = veterinarian.WorkingDays
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (!workingDays.Contains(dayNumber.ToString()))
                return false;

            var startTime = appointment.AppointmentDateTime.TimeOfDay;
            var endTime = startTime.Add(
                TimeSpan.FromMinutes(appointment.DurationMinutes));

            return startTime >= veterinarian.WorkStartTime &&
                   endTime <= veterinarian.WorkEndTime;
        }
        public bool IsWithinClinicWorkingHours(
    Appointment appointment,
    Clinic clinic)
        {
            var dayOfWeek = (int)appointment.AppointmentDateTime.DayOfWeek;
            var dayNumber = dayOfWeek == 0 ? 7 : dayOfWeek;

            var workingDays = clinic.WorkingDays
                .Split(',', StringSplitOptions.RemoveEmptyEntries |
                             StringSplitOptions.TrimEntries);

            if (!workingDays.Contains(dayNumber.ToString()))
                return false;

            var startTime = appointment.AppointmentDateTime.TimeOfDay;
            var endTime = startTime.Add(
                TimeSpan.FromMinutes(appointment.DurationMinutes));

            return startTime >= clinic.WorkStartTime &&
                   endTime <= clinic.WorkEndTime;
        }

        /// <summary>
        /// Veterinerin ilgili hizmeti verip vermediğini döndürür.
        /// Veterinere hiç hizmet atanmamışsa (mevcut verilerle uyumluluk için)
        /// tüm hizmetleri verebildiği kabul edilir.
        /// </summary>
        public async Task<bool> VeterinarianOffersServiceAsync(int veterinarianId, int serviceId)
        {
            var offeredServiceIds = await _context.Veterinarians
                .Where(v => v.Id == veterinarianId)
                .SelectMany(v => v.Services)
                .Select(s => s.Id)
                .ToListAsync();

            return offeredServiceIds.Count == 0 || offeredServiceIds.Contains(serviceId);
        }

        /// <summary>Belirtilen veteriner, hizmet ve tarih için uygun başlangıç saatlerini döndürür.</summary>
        public async Task<List<TimeSpan>> GetAvailableTimesAsync(int veterinarianId, int serviceId, DateTime date)
        {
            var result = new List<TimeSpan>();

            var veterinarian = await _context.Veterinarians
     .Include(v => v.Clinic)
     .FirstOrDefaultAsync(v => v.Id == veterinarianId && v.IsActive);

            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.Id == serviceId && s.IsActive);

            if (veterinarian == null || service == null)
                return result;

            if (!await VeterinarianOffersServiceAsync(veterinarianId, serviceId))
                return result;

            var selectedDate = date.Date;

            if (selectedDate < DateTime.Today)
                return result;

            var duration = TimeSpan.FromMinutes(service.DurationMinutes);

            for (var time = veterinarian.WorkStartTime;
                 time + duration <= veterinarian.WorkEndTime;
                 time = time.Add(TimeSpan.FromMinutes(SlotStepMinutes)))
            {
                var appointment = new Appointment
                {
                    VeterinarianId = veterinarianId,
                    ServiceId = serviceId,
                    AppointmentDateTime = selectedDate.Add(time),
                    DurationMinutes = service.DurationMinutes,
                    Status = "Bekliyor"
                };

                if (appointment.AppointmentDateTime <= DateTime.Now)
                    continue;

                if (veterinarian.Clinic != null &&
    IsWithinWorkingHours(appointment, veterinarian) &&
    IsWithinClinicWorkingHours(appointment, veterinarian.Clinic) &&
    !HasAppointmentConflict(appointment))
                {
                    result.Add(time);
                }
            }

            return result;
        }

        /// <summary>
        /// Seçilen hizmet için, belirtilen günde en az bir uygun saati olan aktif
        /// veterinerleri (uygun saatleriyle birlikte) döndürür.
        /// </summary>
        public async Task<List<(Veterinarian Veterinarian, List<TimeSpan> AvailableTimes)>>
            GetAvailableVeterinariansAsync(int serviceId, DateTime date)
        {
            var result = new List<(Veterinarian, List<TimeSpan>)>();

            var serviceExists = await _context.Services
                .AnyAsync(s => s.Id == serviceId && s.IsActive);

            if (!serviceExists)
                return result;

            var veterinarians = await _context.Veterinarians
                .Include(v => v.Clinic)
                .Where(v => v.IsActive)
                .OrderBy(v => v.FirstName)
                .ThenBy(v => v.LastName)
                .ToListAsync();

            foreach (var veterinarian in veterinarians)
            {
                var times = await GetAvailableTimesAsync(veterinarian.Id, serviceId, date);

                if (times.Count > 0)
                {
                    result.Add((veterinarian, times));
                }
            }

            return result;
        }

        /// <summary>
        /// Kullanıcıya ait hayvanı getirir. Admin tüm hayvanlara erişebilir.
        /// </summary>
        public async Task<Pet?> GetAccessiblePetAsync(int petId, string? userId, bool isAdmin)
        {
            var query = _context.Pets.Where(p => p.Id == petId);

            if (!isAdmin)
            {
                query = query.Where(p => p.OwnerId == userId);
            }

            return await query.FirstOrDefaultAsync();
        }

        /// <summary>
        /// Randevu talebi oluşturur; hayvan sahipliği, veteriner/hizmet uygunluğu,
        /// çalışma saatleri ve randevu çakışması kontrollerini yapar.
        /// </summary>
        public async Task<AppointmentResult> CreateAppointmentAsync(
            int petId,
            int veterinarianId,
            int serviceId,
            DateTime appointmentDateTime,
            string? userId,
            bool isAdmin)
        {
            var pet = await GetAccessiblePetAsync(petId, userId, isAdmin);

            if (pet == null)
            {
                return AppointmentResult.Fail(
                    "Hayvan bulunamadı veya bu hayvan için randevu oluşturma yetkiniz yok.");
            }

            var veterinarian = await _context.Veterinarians
     .Include(v => v.Clinic)
     .FirstOrDefaultAsync(v => v.Id == veterinarianId && v.IsActive);

            if (veterinarian == null)
            {
                return AppointmentResult.Fail("Veteriner bulunamadı veya aktif değil.");
            }

            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.Id == serviceId && s.IsActive);

            if (service == null)
            {
                return AppointmentResult.Fail("Hizmet bulunamadı veya aktif değil.");
            }

            if (appointmentDateTime <= DateTime.Now)
            {
                return AppointmentResult.Fail("Geçmiş bir tarih veya saat için randevu oluşturulamaz.");
            }

            if (!await VeterinarianOffersServiceAsync(veterinarianId, serviceId))
            {
                return AppointmentResult.Fail(
                    "Seçilen veteriner bu hizmeti vermemektedir. Lütfen başka bir veteriner seçiniz.");
            }

            var appointment = new Appointment
            {
                PetId = petId,
                VeterinarianId = veterinarianId,
                ServiceId = serviceId,
                AppointmentDateTime = appointmentDateTime,
                DurationMinutes = service.DurationMinutes,
                Price = service.Price,
                Status = "Bekliyor",
                ExaminationNote = null
            };

            if (!IsWithinWorkingHours(appointment, veterinarian))
            {
                return AppointmentResult.Fail(
                    "Randevu, veterinerin çalışma günü veya saatleri dışındadır.");
            }
            if (veterinarian.Clinic == null)
            {
                return AppointmentResult.Fail(
                    "Veterinerin bağlı olduğu klinik bulunamadı.");
            }

            if (!IsWithinClinicWorkingHours(appointment, veterinarian.Clinic))
            {
                return AppointmentResult.Fail(
                    "Randevu, kliniğin çalışma günü veya saatleri dışındadır.");
            }

            if (HasAppointmentConflict(appointment))
            {
                return AppointmentResult.Fail(
                    "Bu veterinerin seçilen saatlerde başka bir randevusu bulunmaktadır.");
            }

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return AppointmentResult.Ok(
                $"Randevu talebiniz oluşturuldu. Randevu numarası: {appointment.Id}. Durum: Bekliyor.",
                appointment);
        }

        /// <summary>
        /// Bir hayvanın aşı takvimini, sahiplik kontrolü ile birlikte döndürür.
        /// Hayvan bulunamazsa veya kullanıcının erişimi yoksa null döner.
        /// </summary>
        public async Task<PetVaccineSchedule?> GetVaccineScheduleAsync(int petId, string? userId, bool isAdmin)
        {
            var pet = await GetAccessiblePetAsync(petId, userId, isAdmin);

            if (pet == null)
                return null;

            var records = await _context.VaccineRecords
                .Where(v => v.PetId == pet.Id)
                .OrderBy(v => v.ApplicationDate)
                .ToListAsync();

            return new PetVaccineSchedule(pet, records);
        }

        /// <summary>Hayvan adına göre aşı takvimini erişim kontrolü ile döndürür.</summary>
        public async Task<PetVaccineSchedule?> GetVaccineScheduleByNameAsync(string petName, string? userId, bool isAdmin)
        {
            var query = _context.Pets.Where(p => p.Name == petName);

            if (!isAdmin)
            {
                query = query.Where(p => p.OwnerId == userId);
            }

            var pet = await query.FirstOrDefaultAsync();

            if (pet == null)
                return null;

            return await GetVaccineScheduleAsync(pet.Id, userId, isAdmin);
        }
    }

    public sealed record AppointmentResult(bool Success, string Message, Appointment? Appointment)
    {
        public static AppointmentResult Ok(string message, Appointment appointment)
            => new(true, message, appointment);

        public static AppointmentResult Fail(string message)
            => new(false, message, null);
    }

    public sealed record PetVaccineSchedule(Pet Pet, List<VaccineRecord> Records);
}
