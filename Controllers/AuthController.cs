using Azure.Core;
using backend.DTOs;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography; // ✅ refresh token için

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var success = await _userService.RegisterAsync(request);

            if (!success)
                return BadRequest(new { message = "Bu email adresi zaten kayıtlı." });

            return Ok(new { message = "Kayıt başarılı." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _userService.ValidateUserAsync(request.Email, request.Password);

            if (user == null)
                return BadRequest(new { message = "Email veya şifre hatalı." });

            var accessToken = _userService.GenerateJwtToken(user); // ✅ access token üretildi
            var refreshToken = GenerateRefreshToken();             // ✅ refresh token üretildi

            return Ok(new
            {
                token = accessToken,
                refreshToken = refreshToken,
                userId = user.Id,
                message = "Giriş başarılı"
            });
        }

        [Authorize]
        [HttpPut("update")]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserRequest request)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();

            var result = await _userService.UpdateUserAsync(int.Parse(userId), request);
            if (!result) return BadRequest(new { message = "Güncelleme başarısız." });

            return Ok(new { message = "Bilgiler başarıyla güncellendi." });
        }

        [HttpPost("refresh")]
        public IActionResult RefreshToken([FromBody] string refreshToken)
        {
            if (string.IsNullOrEmpty(refreshToken))
                return BadRequest(new { message = "Refresh token eksik." });

            var dummyUser = new User { Id = 1, Email = "dummy@example.com" }; // 🔧 Gerçek kullanıcıyı bulmalısın
            var newAccessToken = _userService.GenerateJwtToken(dummyUser);    // ✅ doğru çağrı

            return Ok(new { token = newAccessToken });
        }



        // ✅ Refresh token üretici
        private string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
                return Convert.ToBase64String(randomBytes);
            }
        }
    }
}
