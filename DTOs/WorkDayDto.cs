public class WorkDayDto
{
    public int UserId { get; set; }              // ✅ frontend gönderiyor
    public string Date { get; set; }             // ✅ ISO formatlı tarih
    public string StartTime { get; set; }        // ✅ "05:00:00"
    public string EndTime { get; set; }          // ✅ "20:00:00"
    public string BreakTime { get; set; }
    public string ExtraBreakTime { get; set; }   // ✅ "00:00:00"
    public double NetHours { get; set; }
    public double NightHours { get; set; }           // ✅ gece saatleri
    public decimal NightToeslagAmount { get; set; }  // ✅ gece toeslag miktarı
}

