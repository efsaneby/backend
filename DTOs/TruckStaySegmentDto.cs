public class TruckStaySegmentDto
{
    public DateTime Date { get; set; }           // 📅 Günlük kutu eşleşmesi için
    public DateTime StayStart { get; set; }      // ⏱️ Saatli başlangıç
    public DateTime StayEnd { get; set; }        // ⏱️ Saatli bitiş

    public string SegmentType { get; set; }      // 🚚 Segment tipi: first, last, first_last, general

    public bool DepartureBefore17 { get; set; }  // 🕔 17:00 öncesi çıkış
    public bool ArrivalAfter12 { get; set; }     // 🕛 12:00 sonrası varış

    public double GeneralHours { get; set; }     // 🌤️ Gündüz saatleri
    public double EveningHours { get; set; }     // 🌆 Akşam saatleri
    public double NightHours { get; set; }       // 🌙 Gece saatleri

    public decimal GeneralToeslag { get; set; }  // 💰 Gündüz ek ücreti
    public decimal EveningToeslag { get; set; }  // 💰 Akşam ek ücreti
    public decimal NightToeslag { get; set; }    // 💰 Gece ek ücreti
    public decimal FixedToeslag { get; set; }    // 💰 Sabit toeslag

    public decimal TotalToeslag =>              // 📊 Toplam toeslag
        GeneralToeslag + EveningToeslag + NightToeslag + FixedToeslag;

    public decimal TravelAllowance { get; set; } // 🚗 Segment bazlı seyahat ücreti (örneğin 2.30€)
}
