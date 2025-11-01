namespace backend.Services
{
    public interface IPayrollService
    {
        Task<PayrollDto?> GetPayrollForUserAsync(int userId, int month, int year);
    }
}
