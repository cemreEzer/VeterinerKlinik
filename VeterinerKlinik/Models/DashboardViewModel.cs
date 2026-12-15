using System.Collections.Generic;

namespace VeterinerKlinik.Models
{
    /// <summary>
    /// Ana sayfa üzerinde role göre gösterilen gerçek veritabanı verilerini
    /// taşıyan görünüm modeli. Admin yönlendirildiği için burada yalnızca
    /// Veteriner ve Member panelleri için alanlar bulunur.
    /// </summary>
    public class DashboardViewModel
    {
        // --- Veteriner paneli ---
        public Veterinarian? Veterinarian { get; set; }

        public string WorkingDaysDisplay { get; set; } = string.Empty;

        public int VetAppointmentCount { get; set; }
        public int VetPendingCount { get; set; }
        public int VetTodayCount { get; set; }
        public int VetPatientCount { get; set; }
        public int VetNoteCount { get; set; }

        public List<Appointment> TodayAppointments { get; set; } = new();
        public List<Appointment> PendingApprovals { get; set; } = new();
        public List<Appointment> UpcomingVetAppointments { get; set; } = new();
        public List<Appointment> RecentNotes { get; set; } = new();
        public List<Pet> PatientPets { get; set; } = new();
        public List<VaccineRecord> PatientVaccines { get; set; } = new();

        // --- Üye (hayvan sahibi) paneli ---
        public List<Pet> MyPets { get; set; } = new();
        public List<Appointment> MyUpcomingAppointments { get; set; } = new();
        public List<Appointment> MyPendingAppointments { get; set; } = new();
        public List<VaccineRecord> MyUpcomingVaccines { get; set; } = new();
        public List<VaccineRecord> MyHealthRecords { get; set; } = new();

        public int MyPetCount { get; set; }
        public int MyUpcomingCount { get; set; }
        public int MyPendingCount { get; set; }
        public int MyCompletedCount { get; set; }
    }
}
