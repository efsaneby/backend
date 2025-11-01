using backend.Data;
using backend.DTOs;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace backend.Controllers
{
    [Route("api/truckstay")]
    [ApiController]
    [Authorize]
    public class TruckStayController : ControllerBase
    {
        private readonly ITruckStayService _truckStayService;
        private readonly AppDbContext _context;

        public TruckStayController(ITruckStayService truckStayService, AppDbContext context)
        {
            _truckStayService = truckStayService;
            _context = context;
        }

        [HttpPost("calculate")]
        public IActionResult CalculateTruckStay([FromBody] TruckStayDto dto)
        {
            Console.WriteLine("✅ TruckStayController'a istek geldi.");

            if (dto == null)
                return BadRequest("İstek gövdesi eksik.");

            var result = _truckStayService.Calculate(dto);

            Console.WriteLine($"✅ Hesaplama tamamlandı. Toplam toeslag: €{result.TotalToeslag:F2}");

            return Ok(result);
        }

        [HttpPost("save")]
        public IActionResult CalculateAndSaveTruckStay([FromBody] TruckStayDto dto)
        {
            Console.WriteLine("✅ TruckStayController/save'a istek geldi.");

            if (dto == null)
                return BadRequest("İstek gövdesi eksik.");

            var userId = GetUserId();
            var result = _truckStayService.Calculate(dto);

            foreach (var seg in result.Segments)
            {
                var segment = new TruckStaySegment
                {
                    UserId = userId,
                    StayStart = seg.StayStart,
                    StayEnd = seg.StayEnd,
                    SegmentType = seg.SegmentType,
                    DepartureBefore17 = seg.DepartureBefore17,
                    ArrivalAfter12 = seg.ArrivalAfter12,
                    GeneralHours = seg.GeneralHours,
                    EveningHours = seg.EveningHours,
                    NightHours = seg.NightHours,
                    GeneralToeslag = seg.GeneralToeslag,
                    EveningToeslag = seg.EveningToeslag,
                    NightToeslag = seg.NightToeslag,
                    FixedToeslag = seg.FixedToeslag,
                    TotalToeslag = seg.TotalToeslag,
                    TravelAllowance = seg.TravelAllowance
                };

                _context.TruckStaySegments.Add(segment);
            }

            try
            {
                _context.SaveChanges();
            }
            catch (Exception segEx)
            {
                Console.WriteLine("❌ Segmentler eklenemedi: " + segEx.Message);
                return StatusCode(500, "Segmentler eklenemedi.");
            }

            Console.WriteLine($"✅ Segmentler eklendi. Gün sayısı={result.Segments.Count}, Toplam toeslag=€{result.TotalToeslag:F2}");

            return Ok(new { totalToeslag = result.TotalToeslag });
        }

        [HttpGet("segments")]
        public IActionResult GetTruckStaySegments()
        {
            var userId = GetUserId();
            Console.WriteLine($"📦 Segment bazlı Truck Stay verisi isteniyor: userId={userId}");

            var segments = _context.TruckStaySegments
                .Where(s => s.UserId == userId)
                .OrderBy(s => s.StayStart)
                .Select(s => new
                {
                    s.Id,
                    s.StayStart,
                    s.StayEnd,
                    s.SegmentType,
                    s.GeneralHours,
                    s.EveningHours,
                    s.NightHours,
                    s.GeneralToeslag,
                    s.EveningToeslag,
                    s.NightToeslag,
                    s.FixedToeslag,
                    s.TotalToeslag
                })
                .ToList();

            return Ok(segments);
        }

        [HttpDelete("group/{segmentId}")]
        public IActionResult DeleteTruckStayGroup(int segmentId)
        {
            Console.WriteLine($"🔔 Silme isteği alındı: segmentId={segmentId}");

            var segment = _context.TruckStaySegments
                .FirstOrDefault(s => s.Id == segmentId);

            if (segment == null)
            {
                Console.WriteLine($"❌ Segment bulunamadı: segmentId={segmentId}");
                return NotFound();
            }

            var userId = segment.UserId;
            Console.WriteLine($"✅ Segment bulundu: Id={segment.Id}, UserId={userId}, Type={segment.SegmentType}");

            var startDate = _context.TruckStaySegments
                .Where(s => s.UserId == userId && s.SegmentType == "first")
                .OrderByDescending(s => s.StayStart)
                .Select(s => s.StayStart.Date)
                .FirstOrDefault();

            if (startDate == default)
            {
                Console.WriteLine("⚠️ 'first' segment bulunamadı, startDate olarak segmentin StayStart kullanılacak.");
                startDate = segment.StayStart.Date;
            }

            var endDate = _context.TruckStaySegments
                .Where(s => s.UserId == userId && s.SegmentType == "last")
                .OrderByDescending(s => s.StayEnd)
                .Select(s => s.StayEnd.Date)
                .FirstOrDefault();

            if (endDate == default)
            {
                Console.WriteLine("⚠️ 'last' segment bulunamadı, endDate olarak segmentin StayEnd kullanılacak.");
                endDate = segment.StayEnd.Date;
            }

            Console.WriteLine($"📅 Grup tarih aralığı: {startDate} → {endDate}");

            var startDateTime = startDate.Date;
            var endDateTime = endDate.Date.AddDays(1);

            var segments = _context.TruckStaySegments
                .Where(s => s.UserId == userId &&
                       s.StayStart >= startDateTime &&
                       s.StayStart < endDateTime)
                .ToList();

            if (!segments.Any())
            {
                Console.WriteLine($"❌ Silinecek segment bulunamadı: userId={userId}, tarih aralığı={startDateTime} → {endDateTime}");
                return NotFound();
            }

            Console.WriteLine($"🧹 Silinecek {segments.Count} segment bulundu:");
            foreach (var s in segments)
            {
                Console.WriteLine($"   - Id={s.Id}, Start={s.StayStart}, Type={s.SegmentType}");
                _context.TruckStaySegments.Remove(s);
                Console.WriteLine($"   ✅ Silme kuyruğuna alındı: {s.Id}");
            }

            _context.SaveChanges();
            Console.WriteLine($"✅ Silme işlemi tamamlandı: {segments.Count} segment silindi.");
            return Ok();
        }


        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            return int.Parse(userIdClaim.Value);
        }
    }
}
