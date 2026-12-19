using Microsoft.AspNetCore.Identity;
using TaskManagerAPI.Data;
using TaskManagerAPI.Dtos;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly IPasswordHasher<User> _hasher;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext db , IPasswordHasher<User> hasher, IConfiguration config)
        {
            _db = db;
            _hasher = hasher;
            _config = config;
        }
        public Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
