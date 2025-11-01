using backend.Models;

public class TruckStaySegment
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; }

    // Segmentin kapsadığı tarih aralığı
    public DateTime StayStart { get; set; }  // örnek: 2025-10-01 05:00:00
    public DateTime StayEnd { get; set; }    // örnek: 2025-10-03 20:00:00

    // Segment tipi (first, middle, last)
    public string SegmentType { get; set; }
    public decimal TravelAllowance { get; set; }

    public bool DepartureBefore17 { get; set; }
    public bool ArrivalAfter12 { get; set; }

    public double GeneralHours { get; set; }
    public double EveningHours { get; set; }
    public double NightHours { get; set; }

    public decimal GeneralToeslag { get; set; }
    public decimal EveningToeslag { get; set; }
    public decimal NightToeslag { get; set; }
    public decimal FixedToeslag { get; set; }

    public decimal TotalToeslag { get; set; }
}
