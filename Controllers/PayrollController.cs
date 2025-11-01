using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/payroll")]
    public class PayrollController : ControllerBase
    {
        private readonly IPayrollService _payrollService;

        public PayrollController(IPayrollService payrollService)
        {
            _payrollService = payrollService;
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<PayrollDto>> GetPayrollForCurrentUser([FromQuery] int? month, [FromQuery] int? year)
        {
            if (month == null || year == null)
            {
                Console.WriteLine("❌ Ay veya yıl parametresi eksik");
                return BadRequest("Month and year must be provided.");
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            Console.WriteLine($"📌 Gelen userId: {userId}");
            Console.WriteLine($"📞 Servis çağrıldı: userId={userId}, month={month}, year={year}");
            Console.WriteLine($"📅 Ay: {month}, Yıl: {year}");

            var dto = await _payrollService.GetPayrollForUserAsync(userId, month.Value, year.Value);
            if (dto == null)
            {
                Console.WriteLine("❌ DTO null, kullanıcıya ait bordro bulunamadı");
                return NotFound();
            }

            Console.WriteLine("✅ DTO bulundu, bordro gönderiliyor");
            return Ok(dto);
        }




        private int GetUserIdFromClaims()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        }

    }

}
