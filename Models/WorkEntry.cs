namespace backend.Models
{
    public class WorkEntry
    {
        public int Id { get; set; }

        public int UserId { get; set; }                     // Şoför kim
        public DateTime Date { get; set; }                  // Hangi gün
        public TimeSpan StartTime { get; set; }             // Başlama saati
        public TimeSpan EndTime { get; set; }               // Bitiş saati
        public TimeSpan ExtraBreakTime { get; set; }        // Ek mola süresi
        public TimeSpan StandardBreakTime { get; set; }     // Sabit mola süresi (1 saat)
        public TimeSpan TotalBreakTime { get; set; }        // Toplam mola süresi

        public double NetHours { get; set; }                // Hesaplanan net saat

        public double Hours100 { get; set; }                // Hafta içi saatleri
        public double Hours150 { get; set; }                // Cumartesi saatleri
        public double Hours200 { get; set; }                // Pazar saatleri

        public bool IsHoliday { get; set; }                 // Resmi tatil mi
        public string DayType { get; set; }                 // Cumartesi, Pazar, vs.

        public double NightHours { get; set; } = 0;            // ✅ 21:00–05:00 arası çalışılan saatler
        public double NightToeslagAmount { get; set; } = 0;    // ✅ Gece saatleri için ödenen toeslag miktarı

        public User User { get; set; }                      // Navigation property
    }
}
