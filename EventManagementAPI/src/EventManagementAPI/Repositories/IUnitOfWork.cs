using EventManagementAPI.Models;

namespace EventManagementAPI.Repositories;

/// <summary>
/// Unit of Work interface for coordinating multiple repositories
/// Ensures transactional consistency across operations
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    /// <summary>
    /// Gets the Events repository
    /// </summary>
    IRepository<Event> Events { get; }

    /// <summary>
    /// Gets the Users repository
    /// </summary>
    IRepository<User> Users { get; }

    /// <summary>
    /// Gets the Bookings repository
    /// </summary>
    IRepository<Booking> Bookings { get; }

    /// <summary>
    /// Saves all changes made in the unit of work to the database
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Begins a database transaction
    /// </summary>
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Commits the current database transaction
    /// </summary>
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Rolls back the current database transaction
    /// </summary>
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
