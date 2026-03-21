namespace api.Services
{
    using System.Threading.Tasks;
    using api.DTOs.Auth;

    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
    }
}