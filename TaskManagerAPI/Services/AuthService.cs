using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TaskManagerAPI.Data;
using TaskManagerAPI.Dtos;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Services
{
    /// <summary>
    /// Handles user registration, login, password hashing, and JWT creation.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly ILogger<AuthService> _logger;
        private readonly IPasswordHasher<User> _hasher;   // ASP.NET Core's built-in salted password hasher
        private readonly IConfiguration _config;          // Reads the Jwt settings (key, issuer, audience, expiry)

        public AuthService(AppDbContext db, IPasswordHasher<User> hasher,
                   IConfiguration config, ILogger<AuthService> logger)
        {
            _db = db;
            _hasher = hasher;
            _config = config;
            _logger = logger;
        }

        public AuthService(AppDbContext db, IPasswordHasher<User> hasher, IConfiguration config)
        {
            _db = db;
            _hasher = hasher;
            _config = config;
        }

        /// <inheritdoc />
        public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
        {
            // Normalise the email so "Vamo@x.com" and "vamo@x.com" are the same account
            var email = dto.Email.Trim().ToLowerInvariant();

            // Reject the registration if the email is already taken
            if (await _db.Users.AnyAsync(u => u.Email == email))
            {
                _logger.LogWarning("Registration rejected: email already in use");
                return null;
            }
                

            var user = new User { Email = email, CreatedAt = DateTime.UtcNow };

            // Hash the password. Only the hash is saved, never the original password
            user.PasswordHash = _hasher.HashPassword(user, dto.Password);

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            _logger.LogInformation("New user registered with ID {UserId}", user.Id);
            // Log the user in straight away by returning a token
            return CreateToken(user);
        }

        /// <inheritdoc />
        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

            // Return null for "no such user" AND "wrong password", so an attacker
            // cannot use this API to discover which emails are registered
            if (user == null)
            {
                _logger.LogWarning("Failed login attempt for an unknown account");
                return null;
            }

            // Hash the typed password the same way and compare it with the stored hash
            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                _logger.LogWarning("Failed login attempt for user ID {UserId}", user.Id);
                return null;
            }

            _logger.LogInformation("User {UserId} logged in", user.Id);
            return CreateToken(user);
        }

        /// <summary>
        /// Builds and signs a JWT containing the user's ID and email.
        /// The token is signed, not encrypted, so it must never contain secrets.
        /// </summary>
        private AuthResponseDto CreateToken(User user)
        {
            // The signing key comes from user secrets. Anyone with this key could forge tokens
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

            // Token lifetime comes from appsettings.json, defaulting to 60 minutes
            var minutes = int.Parse(_config["Jwt:ExpiryMinutes"] ?? "60");
            var expires = DateTime.UtcNow.AddMinutes(minutes);

            var descriptor = new SecurityTokenDescriptor
            {
                // Claims are facts about the user stored inside the token.
                // The controllers will read NameIdentifier later to find out who is calling
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email)
                }),
                Expires = expires,
                Issuer = _config["Jwt:Issuer"],       // Who created the token
                Audience = _config["Jwt:Audience"],   // Who the token is meant for
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            };

            var token = new JsonWebTokenHandler().CreateToken(descriptor);

            return new AuthResponseDto { Token = token, ExpiresAt = expires };
        }
    }
}