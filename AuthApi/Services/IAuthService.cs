using AuthApi.Models;

namespace AuthApi.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(AuthModel model);
        Task<AuthResponse> RegisterAsync(AuthRequest model);
    }
}