namespace Project2026.Models
{
    public class JwtSettings
    {
        public string? SecretKey { get; set; }
        public int ExpirationInHours { get; set; }
        public string? Issuer { get; set; }
        public string? Audience { get; set; }
    }
}
