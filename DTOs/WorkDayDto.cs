public class WorkDayDto
{
    public int UserId { get; set; }              // ✅ frontend gönderiyor
    public string Date { get; set; }             // ✅ ISO formatlı tarih
    public string StartTime { get; set; }        // ✅ "05:00:00"
    public string EndTime { get; set; }          // ✅ "20:00:00"
    public string ExtraBreakTime { get; set; }   // ✅ "00:00:00"
}

