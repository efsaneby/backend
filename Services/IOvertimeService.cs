using backend.DTOs;

namespace backend.Services
{
    public interface IOvertimeService
    {
        OvertimeCalculationResult Calculate(WorkDayCreateDto dto, double totalMonthHoursSoFar, double hourlyWage);
    }
}
