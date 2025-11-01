using backend.DTOs;

namespace backend.Services
{
    public class TruckStayService : ITruckStayService
    {
        public TruckStayResult Calculate(TruckStayDto dto)
        {
            var segments = new List<TruckStaySegmentDto>();
            var totalHours = (dto.StayEnd - dto.StayStart).TotalHours;
            var totalDays = (dto.StayEnd.Date - dto.StayStart.Date).Days + 1;

            // 💡 Travel allowance per segment type (can be updated later if policy changes)
            const decimal TravelAllowancePerSegment = 2.30m;

            for (int i = 0; i < totalDays; i++)
            {
                var currentDate = dto.StayStart.Date.AddDays(i);
                var segmentStart = (i == 0) ? dto.StayStart : currentDate;
                var segmentEnd = (i == totalDays - 1) ? dto.StayEnd : currentDate.AddDays(1).AddSeconds(-1);

                double generalHours = CalculateOverlapHours(segmentStart, segmentEnd, new TimeSpan(6, 0, 0), new TimeSpan(17, 0, 0));
                double eveningHours = CalculateOverlapHours(segmentStart, segmentEnd, new TimeSpan(17, 0, 0), new TimeSpan(24, 0, 0));
                double nightHours = CalculateOverlapHours(segmentStart, segmentEnd, new TimeSpan(0, 0, 0), new TimeSpan(6, 0, 0));

                decimal generalRate = 1.60m;
                decimal eveningRate = 3.65m;
                decimal nightRate = (dto.StayEnd.Hour >= 12) ? 3.65m : 1.60m;

                if (totalDays == 1)
                {
                    segments.Add(new TruckStaySegmentDto
                    {
                        Date = dto.StayStart.Date,
                        StayStart = dto.StayStart,
                        StayEnd = dto.StayEnd,
                        SegmentType = "first_last",
                        DepartureBefore17 = dto.StayStart.Hour < 17,
                        ArrivalAfter12 = dto.StayEnd.Hour >= 12,
                        GeneralHours = generalHours,
                        EveningHours = eveningHours,
                        NightHours = nightHours,
                        GeneralToeslag = (decimal)generalHours * generalRate,
                        EveningToeslag = (decimal)eveningHours * eveningRate,
                        NightToeslag = (decimal)nightHours * nightRate,
                        FixedToeslag = 0.00m,
                        TravelAllowance = TravelAllowancePerSegment * 2 // ✅ çift ödeme
                    });
                }
                else
                {
                    var segmentType = i == 0 ? "first" : (i == totalDays - 1 ? "last" : "middle");

                    decimal generalToeslag = 0;
                    decimal eveningToeslag = 0;
                    decimal nightToeslag = 0;
                    decimal fixedToeslag = 0;
                    decimal travelAllowance = 0;

                    if (segmentType == "middle")
                    {
                        fixedToeslag = 63.00m;
                        generalHours = eveningHours = nightHours = 0;
                        travelAllowance = 0;
                    }
                    else
                    {
                        generalToeslag = (decimal)generalHours * generalRate;
                        eveningToeslag = (decimal)eveningHours * eveningRate;
                        nightToeslag = (decimal)nightHours * nightRate;
                        travelAllowance = TravelAllowancePerSegment; // ✅ tek ödeme
                    }

                    segments.Add(new TruckStaySegmentDto
                    {
                        Date = currentDate,
                        StayStart = segmentStart,
                        StayEnd = segmentEnd,
                        SegmentType = segmentType,
                        DepartureBefore17 = segmentType == "first" && dto.StayStart.Hour < 17,
                        ArrivalAfter12 = segmentType == "last" && dto.StayEnd.Hour >= 12,
                        GeneralHours = generalHours,
                        EveningHours = eveningHours,
                        NightHours = nightHours,
                        GeneralToeslag = generalToeslag,
                        EveningToeslag = eveningToeslag,
                        NightToeslag = nightToeslag,
                        FixedToeslag = fixedToeslag,
                        TravelAllowance = travelAllowance
                    });
                }
            }

            return new TruckStayResult
            {
                TotalHours = totalHours,
                TotalDays = totalDays,
                TotalToeslag = segments.Sum(s =>
                    s.GeneralToeslag + s.EveningToeslag + s.NightToeslag + s.FixedToeslag),
                Segments = segments
            };
        }

        private double CalculateOverlapHours(DateTime segmentStart, DateTime segmentEnd, TimeSpan rangeStart, TimeSpan rangeEnd)
        {
            var start = segmentStart.TimeOfDay;
            var end = segmentEnd.TimeOfDay;

            var overlapStart = start > rangeStart ? start : rangeStart;
            var overlapEnd = end < rangeEnd ? end : rangeEnd;

            var duration = (overlapEnd - overlapStart).TotalHours;
            return duration > 0 ? duration : 0;
        }
    }
}
