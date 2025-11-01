public class SalaryScaleEntry
{
    public int Id { get; set; }
    public string ScaleCode { get; set; } // Örn: D
    public int Step { get; set; }         // Örn: 6
    public int Year { get; set; }

    public decimal WeeklySalary { get; set; }         // → Haftalık
    public decimal FourWeeklySalary { get; set; }     // ✅ 4 Haftalık
    public decimal MonthlySalary { get; set; }        // → Aylık


    public decimal HourlyWage100 { get; set; }
    public decimal HourlyWage130 { get; set; }
    public decimal HourlyWage150 { get; set; }
}
