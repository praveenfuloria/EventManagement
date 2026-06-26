using EventManagementAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace EventManagementAPI.Data;

/// <summary>
/// Application DbContext for Entity Framework Core configuration
/// Implements clean architecture data layer principles
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Events DbSet
    /// </summary>
    public DbSet<Event> Events { get; set; } = null!;

    /// <summary>
    /// Users DbSet
    /// </summary>
    public DbSet<User> Users { get; set; } = null!;

    /// <summary>
    /// Bookings DbSet
    /// </summary>
    public DbSet<Booking> Bookings { get; set; } = null!;

    /// <summary>
    /// Configures the model and applies all entity configurations
    /// </summary>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.ConfigureWarnings(w => 
            w.Ignore(RelationalEventId.PendingModelChangesWarning));
    }

    /// <summary>
    /// Configures the model and applies all entity configurations
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all entity configurations from the assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Seed sample data
        SeedData(modelBuilder);
    }

    /// <summary>
    /// Seeds sample data for testing and development
    /// </summary>
    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Users
        var users = new List<User>
        {
            new User
            {
                Id = 1,
                Username = "john_organizer",
                Email = "john@example.com",
                PasswordHash = "hash_john123", // In production, use proper hashing
                Role = "Organizer",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            },
            new User
            {
                Id = 2,
                Username = "jane_attendee",
                Email = "jane@example.com",
                PasswordHash = "hash_jane456",
                Role = "Attendee",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            },
            new User
            {
                Id = 3,
                Username = "admin_user",
                Email = "admin@example.com",
                PasswordHash = "hash_admin789",
                Role = "Admin",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            },
            new User
            {
                Id = 4,
                Username = "bob_attendee",
                Email = "bob@example.com",
                PasswordHash = "hash_bob101",
                Role = "Attendee",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            }
        };
        modelBuilder.Entity<User>().HasData(users);

        // Seed Events
        var now = DateTime.UtcNow;
        var events = new List<Event>
        {
            new Event
            {
                Id = 1,
                Title = "Tech Conference 2025",
                Description = "Annual technology conference with industry leaders",
                StartDate = now.AddDays(30),
                EndDate = now.AddDays(32),
                Location = "San Francisco, CA",
                MaxAttendees = 500,
                CurrentAttendees = 2,
                OrganizerId = 1,
                Status = "Scheduled",
                CreatedAt = now,
                UpdatedAt = now,
                IsDeleted = false
            },
            new Event
            {
                Id = 2,
                Title = "Web Development Workshop",
                Description = "Hands-on workshop for modern web development",
                StartDate = now.AddDays(15),
                EndDate = now.AddDays(15).AddHours(8),
                Location = "New York, NY",
                MaxAttendees = 50,
                CurrentAttendees = 1,
                OrganizerId = 1,
                Status = "Scheduled",
                CreatedAt = now,
                UpdatedAt = now,
                IsDeleted = false
            },
            new Event
            {
                Id = 3,
                Title = "Networking Meetup",
                Description = "Connect with professionals in your field",
                StartDate = now.AddDays(7),
                EndDate = now.AddDays(7).AddHours(3),
                Location = "Austin, TX",
                MaxAttendees = 100,
                CurrentAttendees = 0,
                OrganizerId = 1,
                Status = "Scheduled",
                CreatedAt = now,
                UpdatedAt = now,
                IsDeleted = false
            }
        };
        modelBuilder.Entity<Event>().HasData(events);

        // Seed Bookings
        var bookings = new List<Booking>
        {
            new Booking
            {
                Id = 1,
                UserId = 2,
                EventId = 1,
                Status = "Confirmed",
                NumberOfSeats = 1,
                Notes = "Looking forward to the keynote session",
                CreatedAt = now,
                UpdatedAt = now,
                IsDeleted = false
            },
            new Booking
            {
                Id = 2,
                UserId = 4,
                EventId = 1,
                Status = "Confirmed",
                NumberOfSeats = 2,
                Notes = "Bringing a colleague",
                CreatedAt = now,
                UpdatedAt = now,
                IsDeleted = false
            },
            new Booking
            {
                Id = 3,
                UserId = 2,
                EventId = 2,
                Status = "Confirmed",
                NumberOfSeats = 1,
                Notes = null,
                CreatedAt = now.AddDays(-5),
                UpdatedAt = now.AddDays(-5),
                IsDeleted = false
            }
        };
        modelBuilder.Entity<Booking>().HasData(bookings);
    }

    /// <summary>
    /// Override SaveChanges to handle audit properties
    /// </summary>
    public override int SaveChanges()
    {
        UpdateAuditProperties();
        return base.SaveChanges();
    }

    /// <summary>
    /// Override SaveChangesAsync to handle audit properties
    /// </summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateAuditProperties();
        return await base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Updates audit properties for entities being added or modified
    /// </summary>
    private void UpdateAuditProperties()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = now;
                    entry.Entity.UpdatedAt = now;
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedAt = now;
                    break;

                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedAt = now;
                    entry.Entity.UpdatedAt = now;
                    break;
            }
        }
    }
}
