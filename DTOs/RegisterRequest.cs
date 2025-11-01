public class RegisterRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string FullName { get; set; }

    // Kullanıcıdan gelen skala kodu (örn: "D6")
    public string SalaryLevel { get; set; }
}
