public class TruckStayResult
{
    // Toplam konaklama süresi (saat cinsinden)
    public double TotalHours { get; set; }

    // Toplam gün sayısı (segment sayısı)
    public int TotalDays { get; set; }

    // Tüm segmentlerin toplam toeslag tutarı
    public decimal TotalToeslag { get; set; }

    // Günlük segment detayları
    public List<TruckStaySegmentDto> Segments { get; set; }
}
