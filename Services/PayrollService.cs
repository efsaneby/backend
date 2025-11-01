using backend.Data;
using backend.DTOs;
using backend.Models;
using backend.Services;
using backend.Utils;
using Microsoft.EntityFrameworkCore;

public class PayrollService : IPayrollService
{
    private readonly AppDbContext _context;
    private readonly ISalaryScaleService _salaryScaleService;

    public PayrollService(AppDbContext context, ISalaryScaleService salaryScaleService)
    {
        _context = context;
        _salaryScaleService = salaryScaleService;
    }

    public async Task<PayrollDto?> GetPayrollForUserAsync(int userId, int month, int year)
    {
        Console.WriteLine($"📌 PayrollService tetiklendi: userId={userId}, month={month}, year={year}");

        var user = await _context.Users.FindAsync(userId);
        if (user == null || string.IsNullOrWhiteSpace(user.SalaryLevel))
        {
            Console.WriteLine("❌ Kullanıcı veya SalaryLevel bilgisi eksik");
            return null;
        }

        var (code, step) = SalaryLevelParser.Parse(user.SalaryLevel);
        var scaleEntry = await _salaryScaleService.GetByCodeAndStepAsync(code, step, year);
        if (scaleEntry == null)
        {
            Console.WriteLine("❌ Skala girdisi bulunamadı");
            return null;
        }

        var startOfMonth = new DateTime(year, month, 1);
        var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

        var workEntries = await _context.WorkEntries
            .Where(w => w.UserId == userId && w.Date.Month == month && w.Date.Year == year)
            .ToListAsync();

        var workDays = workEntries.Select(w =>
        {


            return new WorkDayDto
            {
                UserId = w.UserId,
                Date = w.Date.ToString("yyyy-MM-dd"),
                StartTime = w.StartTime.ToString(@"hh\:mm"),
                EndTime = w.EndTime.ToString(@"hh\:mm"),
                ExtraBreakTime = w.ExtraBreakTime.ToString(@"hh\:mm"),
            };
        }).ToList();

        var truckSegments = await _context.TruckStaySegments
            .Where(s => s.UserId == userId && s.StayStart.Month == month && s.StayStart.Year == year)
            .ToListAsync();

        var truckSegmentDtos = truckSegments.Select(s => new TruckStaySegmentDto
        {
            Date = s.StayStart,
            StayStart = s.StayStart,
            StayEnd = s.StayEnd,
            SegmentType = s.SegmentType,
            DepartureBefore17 = s.DepartureBefore17,
            ArrivalAfter12 = s.ArrivalAfter12,
            GeneralHours = s.GeneralHours,
            EveningHours = s.EveningHours,
            NightHours = s.NightHours,
            GeneralToeslag = s.GeneralToeslag,
            EveningToeslag = s.EveningToeslag,
            NightToeslag = s.NightToeslag,
            FixedToeslag = s.FixedToeslag,
            TravelAllowance = s.TravelAllowance
        }).ToList();

        var deductionRules = await _context.DeductionRules
            .Where(d =>
                d.UserId == userId &&
                d.IsActive &&
                d.StartDate <= endOfMonth &&
                (d.EndDate == null || d.EndDate >= startOfMonth)
            )
            .ToListAsync();

        var totalHours = workDays.Sum(w =>
        {
            try
            {
                var start = TimeSpan.Parse(w.StartTime);
                var end = TimeSpan.Parse(w.EndTime);
                var breakTime = TimeSpan.Parse(w.ExtraBreakTime);
                return (int)((end - start - breakTime).TotalHours);
            }
            catch
            {
                Console.WriteLine($"⚠️ Saat hesaplamasında hata: {w.Date}");
                return 0;
            }
        });

        var hourlyWage = scaleEntry.HourlyWage100;
        var grossSalary = scaleEntry.MonthlySalary;
        var toeslag = truckSegments.Sum(s => s.TotalToeslag);
        var travelCost = truckSegments.Sum(s => s.TravelAllowance);
        var deductions = deductionRules.Sum(d => d.AppliedAmount);
        var netSalary = grossSalary - deductions + toeslag + travelCost;

        var overtimeHours130 = totalHours > 174 ? totalHours - 174 : 0;
        var saturdayHours150 = await _context.WorkEntries
            .Where(w => w.UserId == userId && w.Date.Month == month && w.Date.Year == year)
            .SumAsync(w => w.Hours150);
        var sundayHours200 = await _context.WorkEntries
            .Where(w => w.UserId == userId && w.Date.Month == month && w.Date.Year == year)
            .SumAsync(w => w.Hours200);

        var dto = new PayrollDto
        {
            Month = month,
            Year = year,
            Name = user.FullName,
            SalaryLevel = user.SalaryLevel,
            HourlyWage = hourlyWage,
            MonthlySalary = scaleEntry.MonthlySalary,
            WeeklyDays = 4,
            DailyHours = 8,
            TotalHours = totalHours,
            GrossSalary = grossSalary,
            Deductions = deductions,
            Toeslag = toeslag,
            NetSalary = netSalary,
            WorkEntries = workDays,
            TruckStaySegments = truckSegmentDtos,
            DeductionRules = deductionRules,
            OvertimeHours130 = overtimeHours130,
            SaturdayHours150 = saturdayHours150,
            SundayHours200 = sundayHours200
        };

        Console.WriteLine("✅ DTO başarıyla oluşturuldu");
        return dto;
    }

  
}
