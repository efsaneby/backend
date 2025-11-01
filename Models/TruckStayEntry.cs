namespace backend.Models
{
    public class TruckStayEntry
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public DateTime StayStart { get; set; }
        public DateTime StayEnd { get; set; }

        public int TotalDays { get; set; }
        public double TotalHours { get; set; }
        public decimal TotalToeslag { get; set; }

        public bool IsMultiDay { get; set; }

        public List<TruckStaySegment> Segments { get; set; } // Navigation

        public User User { get; set; }
    }
}

