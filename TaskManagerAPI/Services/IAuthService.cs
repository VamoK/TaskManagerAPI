using TaskManagerAPI.Dtos;

namespace TaskManagerAPI.Services
{
    /// <summary>
    /// Contract for registering and logging in users.
    /// The service knows nothing about HTTP: it returns null on failure,
    /// and the controller decides which status code to send.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Creates a new account and returns a token for it.
        /// Returns null if the email is already registered.
        /// </summary>
        Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);

        /// <summary>
        /// Checks the credentials and returns a token if they are correct.
        /// Returns null if the email or password is wrong.
        /// </summary>
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    }
}