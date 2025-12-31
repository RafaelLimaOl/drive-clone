using DriveClone.Models;
using DriveClone.Models.Response;
using DriveClone.Models.UserRequest;

namespace DriveClone.Interface;

public interface IAuthService
{
    Task<User?> RegisterAsync(UserRequest request);
    Task<TokenResponse?> LoginAsync(UserRequest request);
    Task<TokenResponse?> RefreshTokenAsync(RefreshTokenRequest request);
}
