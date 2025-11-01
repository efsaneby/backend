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
    public decimal? TargetAmount { get; set; } // sadece yüzde için
    public decimal AppliedAmount { get; set; }
    public bool IsActive { get; set; } = true;
}

