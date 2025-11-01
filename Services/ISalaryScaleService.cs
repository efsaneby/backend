namespace backend.Services
{
    public interface ISalaryScaleService
    {
        Task<SalaryScaleEntry?> GetByCodeAndStepAsync(string scaleCode, int step, int year);
    }
}
