using EventManagementAPI.Authentication;
using EventManagementAPI.DTOs;
using EventManagementAPI.Models;

namespace EventManagementAPI.Services;

/// <summary>
/// Authentication service implementation for register and login workflows.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUserService _userService;
    private readonly IPasswordHasherService _passwordHasherService;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        IUserService userService,
        IPasswordHasherService passwordHasherService,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        _passwordHasherService = passwordHasherService ?? throw new ArgumentNullException(nameof(passwordHasherService));
        _jwtTokenGenerator = jwtTokenGenerator ?? throw new ArgumentNullException(nameof(jwtTokenGenerator));
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        if (await _userService.ExistsByEmailAsync(request.Email, cancellationToken))
            throw new InvalidOperationException("Email is already registered");

        if (await _userService.ExistsByUsernameAsync(request.Username, cancellationToken))
            throw new InvalidOperationException("Username is already taken");

        var role = string.IsNullOrWhiteSpace(request.Role) ? "Attendee" : request.Role.Trim();

        var user = new User
        {
            Username = request.Username.Trim(),
            Email = request.Email.Trim(),
            Role = role,
            IsDeleted = false
        };

        user.PasswordHash = _passwordHasherService.HashPassword(user, request.Password);

        user = await _userService.CreateAsync(user, cancellationToken);

        var token = _jwtTokenGenerator.GenerateToken(
            user.Id.ToString(),
            user.Email,
            new[] { user.Role });

        return new AuthResponse
        {
            Token = token,
            Role = user.Role
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var identifier = request.Identifier.Trim();
        var user = await _userService.GetByEmailAsync(identifier, cancellationToken)
            ?? await _userService.GetByUsernameAsync(identifier, cancellationToken);

        if (user is null)
            throw new UnauthorizedAccessException("Invalid email or password");

        var isPasswordValid = _passwordHasherService.VerifyPassword(user, user.PasswordHash, request.Password);
        if (!isPasswordValid)
            throw new UnauthorizedAccessException("Invalid email or password");

        var token = _jwtTokenGenerator.GenerateToken(
            user.Id.ToString(),
            user.Email,
            new[] { user.Role });

        return new AuthResponse
        {
            Token = token,
            Role = user.Role
        };
    }
}
