namespace backend.DTOs
{
    public class OvertimeCalculationResult
    {
        public double NetHours { get; set; }
        public double Hours100 { get; set; }
        public double Hours150 { get; set; }
        public double Hours200 { get; set; }
        public double OvertimeHours { get; set; }
        public bool IsHoliday { get; set; }
        public string DayType { get; set; }
        public double NightHours { get; set; } = 0;
        public double NightToeslagAmount { get; set; } = 0;
    }
}

