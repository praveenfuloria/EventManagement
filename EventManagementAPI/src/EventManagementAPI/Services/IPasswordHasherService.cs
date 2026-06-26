using EventManagementAPI.Models;

namespace EventManagementAPI.Services;

/// <summary>
/// Abstraction for password hashing and verification.
/// </summary>
public interface IPasswordHasherService
{
    string HashPassword(User user, string password);
    bool VerifyPassword(User user, string hashedPassword, string providedPassword);
}
