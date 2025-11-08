using backend.DTOs;

public class PayrollDto
{
    public int Month { get; set; }
    public int Year { get; set; }

    // 📌 Kullanıcı bilgisi
    public string Name { get; set; }
    public string SalaryLevel { get; set; }
    public decimal HourlyWage { get; set; }
    public decimal MonthlySalary { get; set; }

    // 📌 Çalışma düzeni
    public int WeeklyDays { get; set; }
    public double DailyHours { get; set; }
    public int TotalHours { get; set; }

    // 📌 Bordro hesaplamaları
    public decimal GrossSalary { get; set; }
    public decimal Deductions { get; set; }
    public decimal Toeslag { get; set; }
    public decimal NetSalary { get; set; }

    public double OvertimeHours130 { get; set; }
    public double SaturdayHours150 { get; set; }
    public double SundayHours200 { get; set; }

    public decimal NightToeslagTotal { get; set; }     // ✅ Gece toeslag toplamı

    // 📌 Detaylar
    public List<WorkDayDto> WorkEntries { get; set; } = new();
    public List<TruckStaySegmentDto> TruckStaySegments { get; set; } = new();
    public List<DeductionRule> DeductionRules { get; set; } = new();
}
