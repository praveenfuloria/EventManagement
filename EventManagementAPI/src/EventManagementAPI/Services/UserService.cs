using EventManagementAPI.Models;
using EventManagementAPI.Repositories;

namespace EventManagementAPI.Services;

/// <summary>
/// User service implementation.
/// </summary>
public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;

    public UserService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var users = await _unitOfWork.Users.FindAsync(
            u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase),
            cancellationToken);

        return users.FirstOrDefault();
    }

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var users = await _unitOfWork.Users.FindAsync(
            u => string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase),
            cancellationToken);

        return users.FirstOrDefault();
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.Users.AnyAsync(
            u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase),
            cancellationToken);
    }

    public async Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.Users.AnyAsync(
            u => string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase),
            cancellationToken);
    }

    public async Task<User> CreateAsync(User user, CancellationToken cancellationToken = default)
    {
        user.CreatedAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return user;
    }
}
