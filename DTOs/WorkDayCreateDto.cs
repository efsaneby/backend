namespace backend.DTOs
{
    public class WorkDayCreateDto
    {
        public string Date { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string ExtraBreakTime { get; set; }
    }

}
