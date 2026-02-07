using System.ComponentModel.DataAnnotations;

namespace JWTAuthenticationAPI.Models
{
    // Login Request DTO
    public class LoginRequest
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
