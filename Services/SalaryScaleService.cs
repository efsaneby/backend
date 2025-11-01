
using backend.Data;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
    public class SalaryScaleService : ISalaryScaleService
    {
        private readonly AppDbContext _context;

        public SalaryScaleService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<SalaryScaleEntry?> GetByCodeAndStepAsync(string scaleCode, int step, int year)
        {
            return await _context.SalaryScaleEntries
                .FirstOrDefaultAsync(e => e.ScaleCode == scaleCode && e.Step == step && e.Year == year);
        }
    }
}
