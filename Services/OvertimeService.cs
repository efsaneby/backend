using backend.DTOs;

namespace backend.Services
{
    public class OvertimeService : IOvertimeService
    {
        private const int MonthlyThreshold = 174;

        public OvertimeCalculationResult Calculate(WorkDayCreateDto dto, double totalMonthHoursSoFar, double hourlyWage)
        {
            if (!TimeSpan.TryParse(dto.StartTime, out var startTime) ||
                !TimeSpan.TryParse(dto.EndTime, out var endTime) ||
                !TimeSpan.TryParse(dto.ExtraBreakTime, out var extraBreak))
            {
                throw new ArgumentException("Saat formatı geçersiz.");
            }

            if (!DateTime.TryParse(dto.Date, out var parsedDate))
            {
                throw new ArgumentException("Tarih formatı geçersiz.");
            }

            var standardBreak = TimeSpan.FromHours(1);
            var totalBreak = standardBreak + extraBreak;

            var rawHours = (endTime - startTime).TotalHours;
            var netHours = rawHours - totalBreak.TotalHours;
            if (netHours < 0) netHours = 0;

            var isHoliday = IsHoliday(parsedDate);
            var dayType = parsedDate.DayOfWeek.ToString();

            double hours100 = 0, hours150 = 0, hours200 = 0;

            if (isHoliday && IsWeekday(parsedDate))
            {
                hours100 = netHours > 0 ? netHours + 8 : 8;
            }
            else
            {
                switch (parsedDate.DayOfWeek)
                {
                    case DayOfWeek.Saturday:
                        hours150 = netHours;
                        break;
                    case DayOfWeek.Sunday:
                        hours200 = netHours;
                        break;
                    default:
                        hours100 = netHours;
                        break;
                }
            }

            var totalHoursAfterThis = totalMonthHoursSoFar + netHours;
            var overtimeHours = totalHoursAfterThis > MonthlyThreshold
                ? totalHoursAfterThis - MonthlyThreshold
                : 0;

            // ✅ Gece saatleri hesaplama (21:00–05:00 arası)
            var nightHours = CalculateNightHours(startTime, endTime);
            var nightToeslagAmount = Math.Round(nightHours * hourlyWage * 0.19, 2);

            return new OvertimeCalculationResult
            {
                NetHours = netHours,
                Hours100 = hours100,
                Hours150 = hours150,
                Hours200 = hours200,
                OvertimeHours = overtimeHours,
                IsHoliday = isHoliday,
                DayType = dayType,
                NightHours = nightHours,
                NightToeslagAmount = nightToeslagAmount
            };
        }


        private bool IsWeekday(DateTime date)
        {
            return date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday;
        }

        private bool IsHoliday(DateTime date)
        {
            // TODO: Tatil takvimiyle kontrol
            return false;
        }

        private double CalculateNightHours(TimeSpan start, TimeSpan end)
        {
            // Gece vardiyası gibi: end < start → ertesi güne taşır
            if (end < start)
                end = end.Add(TimeSpan.FromDays(1));

            double total = 0;
            var current = start;

            while (current < end)
            {
                var next = current.Add(TimeSpan.FromMinutes(15));
                if (IsNightTime(current))
                {
                    total += 0.25;
                }
                current = next;
            }

            return Math.Round(total, 2);
        }

        private bool IsNightTime(TimeSpan time)
        {
            // Gece aralığı: 21:00–05:00
            return time.Hours >= 21 || time.Hours < 5;
        }




    }
}
