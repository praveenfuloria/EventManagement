using EventManagementAPI.DTOs;

namespace EventManagementAPI.Services;

/// <summary>
/// Authentication service abstraction.
/// </summary>
public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
