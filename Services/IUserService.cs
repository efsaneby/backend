using backend.DTOs;
using backend.Models;

namespace backend.Services
{
    public interface IUserService
    {
        Task<bool> RegisterAsync(RegisterRequest request);
        Task<User> ValidateUserAsync(string email, string password);
        string GenerateJwtToken(User user);
        Task<bool> UpdateUserAsync(int userId, UpdateUserRequest request);


    }
}
