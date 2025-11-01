public class CreateScaleRequest
{
    public string ScaleCode { get; set; } // Örn: D
    public int Step { get; set; }         // Örn: 6
    public int Year { get; set; }

    public decimal WeeklySalary { get; set; }
    public decimal FourWeeklySalary { get; set; } // ✅ yeni alan
    public decimal MonthlySalary { get; set; }


    // 💰 Uurloon à:
    public decimal HourlyWage100 { get; set; } // %100 → Normal saatlik ücret
    public decimal HourlyWage130 { get; set; } // %130 → toeslaglı saat
    public decimal HourlyWage150 { get; set; } // %150 → özel gün/gece vardiyası
}

