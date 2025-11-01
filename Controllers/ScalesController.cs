using backend.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScalesController : ControllerBase
    {
       
        private readonly AppDbContext _context;

        public ScalesController(AppDbContext context)
        {
            _context = context;
        }

        // 🔍 Skala listesini getir (yıl bazlı)
        [HttpGet("year/{year}")]
        public async Task<IActionResult> GetScalesByYear(int year)
        {
            var scales = await _context.SalaryScaleEntries
                .Where(s => s.Year == year)
                .OrderBy(s => s.ScaleCode).ThenBy(s => s.Step)
                .ToListAsync();

            return Ok(scales);
        }

        [HttpPost]
        public async Task<IActionResult> CreateScale(CreateScaleRequest request)
        {
            var exists = await _context.SalaryScaleEntries.AnyAsync(s =>
                s.ScaleCode == request.ScaleCode &&
                s.Step == request.Step &&
                s.Year == request.Year);

            if (exists)
                return Conflict("Bu skala zaten tanımlı");

            var scale = new SalaryScaleEntry
            {
                ScaleCode = request.ScaleCode,
                Step = request.Step,
                Year = request.Year,
                WeeklySalary = request.WeeklySalary,
                FourWeeklySalary = request.FourWeeklySalary,
                MonthlySalary = request.MonthlySalary,
                HourlyWage100 = request.HourlyWage100,
                HourlyWage130 = request.HourlyWage130,
                HourlyWage150 = request.HourlyWage150
            };

            _context.SalaryScaleEntries.Add(scale);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Skala başarıyla eklendi" });

        }

        [HttpGet]
        public async Task<IActionResult> GetScales()
        {
            var scales = await _context.SalaryScaleEntries.ToListAsync();
            return Ok(scales);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteScale(int id)
        {
            var scale = await _context.SalaryScaleEntries.FindAsync(id);
            if (scale == null)
                return NotFound();

            _context.SalaryScaleEntries.Remove(scale);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Skala silindi" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateScale(int id, [FromBody] SalaryScaleEntry updated)
        {
            var existing = await _context.SalaryScaleEntries.FindAsync(id);
            if (existing == null)
                return NotFound();

            // Alanları güncelle
            existing.ScaleCode = updated.ScaleCode;
            existing.Step = updated.Step;
            existing.Year = updated.Year;
            existing.WeeklySalary = updated.WeeklySalary;
            existing.FourWeeklySalary = updated.FourWeeklySalary;
            existing.MonthlySalary = updated.MonthlySalary;
            existing.HourlyWage100 = updated.HourlyWage100;
            existing.HourlyWage130 = updated.HourlyWage130;
            existing.HourlyWage150 = updated.HourlyWage150;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Skala güncellendi" });
        }

        [HttpGet("id/{id}")]
        public async Task<IActionResult> GetScale(int id)
        {
            var scale = await _context.SalaryScaleEntries.FindAsync(id);
            if (scale == null)
                return NotFound();

            return Ok(scale);
        }







    }
}
