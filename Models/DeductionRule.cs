public class DeductionRule
{
    public int Id { get; set; }
    public int UserId { get; set; } // opsiyonel: kullanıcıya aitse
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Frequency { get; set; } = "monthly"; // "once" veya "monthly"
    public string Type { get; set; } = "fixed"; // "fixed" veya "percentage"
    public decimal Value { get; set; } // sabit tutar veya yüzde

    // ✅ Hedef rakam ya sabit sayı ya da referans string olabilir
    public string? TargetAmount { get; set; } // örn: "1309.17" veya "Overtime130"
    public bool IsReference { get; set; } = false; // ✅ true ise TargetAmount bir değişkeni temsil eder

    public decimal AppliedAmount { get; set; }
    public bool IsActive { get; set; } = true;
}
