using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.Dtos;
using TaskManagerAPI.Services;

namespace TaskManagerAPI.Controllers
{
    /// <summary>
    /// Public endpoints for creating an account and logging in.
    /// There is no [Authorize] here, because users need to reach these before they have a token.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// POST api/auth/register
        /// Creates an account and returns a token.
        /// Returns 409 Conflict if the email is already registered.
        /// </summary>
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(dto);

            if (result == null) return Conflict("An account with this email already exists");

            return Ok(result);
        }

        /// <summary>
        /// POST api/auth/login
        /// Returns a token if the credentials are correct.
        /// Returns 401 Unauthorized otherwise, with the same message for a wrong email or password.
        /// </summary>
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            if (result == null) return Unauthorized("Invalid email or password");

            return Ok(result);
        }
    }
}