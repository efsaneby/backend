using backend.DTOs;

public class PayrollDto
{
    public int Month { get; set; }
    public int Year { get; set; }

    // 📌 Kullanıcı bilgisi
    public string Name { get; set; }                  // Örn: "Bilal Yılmaz"
    public string SalaryLevel { get; set; }           // Örn: "D6"
    public decimal HourlyWage { get; set; }           // Örn: 19.46
    public decimal MonthlySalary { get; set; }        // Örn: 3385.00

    // 📌 Çalışma düzeni
    public int WeeklyDays { get; set; }               // Örn: 4
    public double DailyHours { get; set; }            // Örn: 8
    public int TotalHours { get; set; }               // Örn: 160

    // 📌 Bordro hesaplamaları
    public decimal GrossSalary { get; set; }          // Saatlik × toplam saat
    public decimal Deductions { get; set; }           // DeductionRule.AppliedAmount toplamı
    public decimal Toeslag { get; set; }              // TruckStaySegmentDto’dan toplanır
    public decimal NetSalary { get; set; }            // Brüt - kesinti + toeslag + travelCost

    public double OvertimeHours130 { get; set; }      // Fazla mesai (130%)
    public double SaturdayHours150 { get; set; }      // Cumartesi mesaisi (150%)
    public double SundayHours200 { get; set; }        // Pazar mesaisi (200%)

    // 📌 Detaylar
    public List<WorkDayDto> WorkEntries { get; set; } = new();              // Günlük çalışma saatleri
    public List<TruckStaySegmentDto> TruckStaySegments { get; set; } = new(); // Truck stay segmentleri + TravelAllowance
    public List<DeductionRule> DeductionRules { get; set; } = new();       // Gider tanımları (sabit/yüzde)
}
