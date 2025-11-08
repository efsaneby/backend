using backend.Data;
using backend.DTOs;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Security.Claims;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkLogController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IOvertimeService _overtimeService;

        public WorkLogController(AppDbContext context, IOvertimeService overtimeService)
        {
            _context = context;
            _overtimeService = overtimeService;
        }

        [HttpPost("overtime/save")]
        public IActionResult SaveWorkEntry([FromBody] WorkDayCreateDto dto)
        {
            Console.WriteLine("✅ WorkLogController'a istek geldi.");

            if (dto == null)
                return BadRequest("İstek gövdesi eksik.");

            if (!ModelState.IsValid)
            {
                Console.WriteLine("❌ ModelState geçersiz:");
                foreach (var kvp in ModelState)
                {
                    foreach (var error in kvp.Value.Errors)
                    {
                        Console.WriteLine($"🔍 {kvp.Key}: {error.ErrorMessage}");
                    }
                }
                return BadRequest(ModelState);
            }

            // ✅ Kullanıcı ID'si JWT'den alınır
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                return Unauthorized("Kullanıcı kimliği alınamadı.");

            var user = _context.Users.Find(userId);
            if (user == null)
                return NotFound("Kullanıcı bulunamadı.");

            if (!DateTime.TryParseExact(dto.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
                return BadRequest("Tarih formatı geçersiz.");

            parsedDate = DateTime.SpecifyKind(parsedDate.Date, DateTimeKind.Local);

            if (!TimeSpan.TryParse(dto.StartTime, out var startTime) ||
                !TimeSpan.TryParse(dto.EndTime, out var endTime) ||
                !TimeSpan.TryParse(dto.ExtraBreakTime, out var extraBreak))
            {
                return BadRequest("Saat formatı geçersiz.");
            }

            Console.WriteLine($"🧪 Kullanıcı ID: {user.Id}, SalaryLevel: {user.SalaryLevel}");

            var scaleCode = new string(user.SalaryLevel.TakeWhile(char.IsLetter).ToArray()); // "D"
            var stepPart = new string(user.SalaryLevel.SkipWhile(char.IsLetter).ToArray());  // "6"

            if (!int.TryParse(stepPart, out var step))
            {
                Console.WriteLine($"❌ SalaryLevel adımı parse edilemedi: {user.SalaryLevel}");
                return BadRequest("Kullanıcının scale adımı geçersiz.");
            }

            var scaleEntry = _context.SalaryScaleEntries
                .Where(s => s.ScaleCode == scaleCode && s.Step == step)
                .OrderByDescending(s => s.Year)
                .FirstOrDefault();

            if (scaleEntry == null)
            {
                Console.WriteLine($"❌ Scale eşleşmesi bulunamadı: Code={scaleCode}, Step={step}");
                return BadRequest("Kullanıcının scale bilgisi bulunamadı.");
            }

            var hourlyWage = (double)scaleEntry.HourlyWage100;


            var fullStart = parsedDate + startTime;
            var fullEnd = parsedDate + endTime;

            var standardBreak = TimeSpan.FromHours(1);
            var totalBreak = standardBreak + extraBreak;

            var currentMonthEntries = _context.WorkEntries
                .Where(w => w.UserId == userId && w.Date.Month == parsedDate.Month && w.Date.Year == parsedDate.Year)
                .ToList();

            double totalMonthHoursSoFar = currentMonthEntries.Sum(e => e.NetHours);

            var result = _overtimeService.Calculate(dto, totalMonthHoursSoFar, hourlyWage);

            var entry = new WorkEntry
            {
                UserId = userId,
                Date = parsedDate,
                StartTime = fullStart.TimeOfDay,
                EndTime = fullEnd.TimeOfDay,
                ExtraBreakTime = extraBreak,
                StandardBreakTime = standardBreak,
                TotalBreakTime = totalBreak,
                NetHours = result.NetHours,
                Hours100 = result.Hours100,
                Hours150 = result.Hours150,
                Hours200 = result.Hours200,
                IsHoliday = result.IsHoliday,
                DayType = result.DayType,
                NightHours = result.NightHours,
                NightToeslagAmount = result.NightToeslagAmount
            };

            try
            {
                _context.WorkEntries.Add(entry);
                _context.SaveChanges();
            }
            catch (Exception dbEx)
            {
                Console.WriteLine("❌ Veritabanı hatası: " + dbEx.Message);
                return StatusCode(500, "Veritabanı hatası: " + dbEx.Message);
            }

            Console.WriteLine($"✅ Kayıt eklendi: {parsedDate:yyyy-MM-dd} | ID={entry.Id} | Net={result.NetHours:F2}h");

            return Ok(new { entryId = entry.Id });
        }




        [HttpGet("entries/me")]
        public IActionResult GetWorkEntriesForCurrentUser()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                return Unauthorized("Kullanıcı kimliği alınamadı.");

            var entries = _context.WorkEntries
                .Where(e => e.UserId == userId)
                .OrderBy(e => e.Date)
                .Select(e => new {
                    e.Id,
                    e.Date,
                    e.StartTime,
                    e.EndTime,
                    e.NetHours,
                    e.TotalBreakTime,
                    e.Hours100,
                    e.Hours150,
                    e.Hours200,
                    e.DayType,
                    e.IsHoliday
                })
                .ToList();

            return Ok(entries);
        }


        [HttpDelete("overtime/by-date/{userId}/{date}")]
        public IActionResult DeleteWorkLogByDate(int userId, string date)
        {
            if (!DateTime.TryParse(date, out var targetDate))
            {
                Console.WriteLine($"❌ Geçersiz tarih formatı: {date}");
                return BadRequest("Invalid date format.");
            }

            Console.WriteLine($"📥 WorkLog silme isteği: userId={userId}, date={targetDate:yyyy-MM-dd}");

            var entry = _context.WorkEntries
                .FirstOrDefault(w => w.UserId == userId &&
                                     EF.Functions.DateDiffDay(w.Date, targetDate) == 0);

            if (entry == null)
            {
                Console.WriteLine("⚠️ WorkLog kaydı bulunamadı.");
                return NotFound();
            }

            _context.WorkEntries.Remove(entry);
            _context.SaveChanges();

            Console.WriteLine("✅ WorkLog kaydı silindi.");
            return Ok();
        }

        [HttpDelete("entry/{id}")]
        public async Task<IActionResult> DeleteWorkEntryById(int id)
        {
            Console.WriteLine($"📥 WorkEntry silme isteği: ID={id}");

            var entry = await _context.WorkEntries.FindAsync(id);
            if (entry == null)
            {
                Console.WriteLine("⚠️ WorkEntry bulunamadı.");
                return NotFound("Work entry not found.");
            }

            _context.WorkEntries.Remove(entry);
            await _context.SaveChangesAsync();

            Console.WriteLine("✅ WorkEntry silindi.");
            return Ok(new { success = true });

        }





    }
}
