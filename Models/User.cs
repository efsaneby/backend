using backend.Models;
using System.ComponentModel.DataAnnotations;

public class User
{
    public int Id { get; set; }

    [Required]
    public string Email { get; set; }

    [Required]
    public string PasswordHash { get; set; }

    public string FullName { get; set; }

    // ✅ Kullanıcıdan alınan skala kodu (örn: "D6")
    public string SalaryLevel { get; set; }

    // Refresh token alanları
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }

    // İlişkiler
    public ICollection<WorkEntry> WorkEntries { get; set; }
    public ICollection<TruckStaySegment> TruckStaySegments { get; set; }
}
