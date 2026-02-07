using System.ComponentModel.DataAnnotations;

namespace JWTAuthenticationAPI.Models
{
    // Refresh Token Request DTO
    public class RefreshTokenRequest
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
