using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.Dtos
{
    /// <summary>
    /// Data a client sends to create a new account.
    /// </summary>
    public class RegisterDto
    {
        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = string.Empty;

        // Enforce a minimum length so very weak passwords are rejected with a 400
        [Required, StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters")]
        public string Password { get; set; } = string.Empty;
    }

    /// <summary>
    /// Data a client sends to log in.
    /// No length rules here: we only check whether the credentials match.
    /// </summary>
    public class LoginDto
    {
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    /// <summary>
    /// What the API returns after a successful register or login.
    /// </summary>
    public class AuthResponseDto
    {
        /// <summary>The signed JWT. The client sends it back in the Authorization header.</summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>When the token stops being valid, in UTC.</summary>
        public DateTime ExpiresAt { get; set; }
    }
}