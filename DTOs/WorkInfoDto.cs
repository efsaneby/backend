public class WorkInfoDto
{
    public string ScaleCode { get; set; }
    public int Step { get; set; }
    public int WeeklyDays { get; set; }
    public double DailyHours { get; set; }
    public decimal DailyTravelCost { get; set; }
    public List<ExtraDeductionDto> ExtraDeductions { get; set; } = new();
}

