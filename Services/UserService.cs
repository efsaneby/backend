using backend.Data;
using backend.DTOs;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace backend.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        public UserService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public string GenerateJwtToken(User user)
        {
            try
            {
                var claims = new[]
                {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.FullName)
        };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"],
                    audience: _configuration["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddHours(1),
                    signingCredentials: creds
                );

                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Token üretim hatası: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> RegisterAsync(RegisterRequest request)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

            if(existingUser != null)
                return false;

            var user = new User
            {
                Email = request.Email,
                PasswordHash = request.Password,
                FullName = request.FullName,
                SalaryLevel = request.SalaryLevel
            };

            try
            {
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                Console.WriteLine("✅ Kayıt başarılı");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Kayıt hatası: {ex.Message}");
                return false;
            }

        }

        public async Task<bool> UpdateUserAsync(int userId, UpdateUserRequest request)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            if (user.PasswordHash != request.CurrentPassword) return false;

            user.FullName = request.FullName;
            user.Email = request.Email;
            user.SalaryLevel = request.SalaryLevel;

            if (!string.IsNullOrEmpty(request.NewPassword))
                user.PasswordHash = request.NewPassword;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<User> ValidateUserAsync(string email, string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());

            if (user == null || user.PasswordHash != password)
                return null;

            return user;
        }

       


    }
}
