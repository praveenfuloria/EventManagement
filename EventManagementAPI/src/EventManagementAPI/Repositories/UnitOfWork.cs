using EventManagementAPI.Data;
using EventManagementAPI.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace EventManagementAPI.Repositories;

/// <summary>
/// Unit of Work implementation coordinating multiple repositories
/// Manages transactional consistency across the data layer
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IRepository<Event>? _eventRepository;
    private IDbContextTransaction? _transaction;

    private IRepository<User>? _userRepository;
    private IRepository<Booking>? _bookingRepository;

    public UnitOfWork(AppDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Lazy-loads the Events repository
    /// </summary>
    public IRepository<Event> Events
    {
        get
        {
            _eventRepository ??= new Repository<Event>(_context);
            return _eventRepository;
        }
    }

    /// <summary>
    /// Lazy-loads the Users repository
    /// </summary>
    public IRepository<User> Users
    {
        get
        {
            _userRepository ??= new Repository<User>(_context);
            return _userRepository;
        }
    }

    /// <summary>
    /// Lazy-loads the Bookings repository
    /// </summary>
    public IRepository<Booking> Bookings
    {
        get
        {
            _bookingRepository ??= new Repository<Booking>(_context);
            return _bookingRepository;
        }

    }
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await SaveChangesAsync(cancellationToken);
            if (_transaction != null)
            {
                await _transaction.CommitAsync(cancellationToken);
            }
        }
        catch
        {
            await RollbackTransactionAsync(cancellationToken);
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync(cancellationToken);
            }
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_transaction != null)
        {
            await _transaction.DisposeAsync();
        }

        await _context.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
