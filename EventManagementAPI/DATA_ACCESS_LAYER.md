# Data Access Layer - Implementation Guide

## Overview

The EventManagementAPI implements a comprehensive data access layer using the **Repository Pattern** and **Unit of Work Pattern** for clean separation of concerns and testability.

---

## Architecture

```
Controllers (HTTP)
    ↓
Services (Business Logic)
    ↓
Unit of Work (Transactions)
    ↓
Repositories (CRUD Operations)
    ↓
Entity Framework Core (ORM)
    ↓
SQLite Database
```

---

## 1. Generic Repository Pattern

### IRepository<T> Interface
**File**: `Repositories/IRepository.cs`

**Characteristics**:
- Generic interface for all entities
- Type-safe CRUD operations
- Async/await throughout
- Pagination support
- Filtering with predicates

**Methods**:
| Method | Purpose | Returns |
|--------|---------|---------|
| `GetByIdAsync(id)` | Get entity by primary key | `Task<T?>` |
| `GetAllAsync()` | Get all entities | `Task<IEnumerable<T>>` |
| `GetPagedAsync(page, size)` | Get paginated results | `Task<(Items, TotalCount)>` |
| `FindAsync(predicate)` | Find by condition | `Task<IEnumerable<T>>` |
| `FindByExpressionAsync(expr)` | LINQ expression search | `Task<IEnumerable<T>>` |
| `AddAsync(entity)` | Add single entity | `Task` |
| `AddRangeAsync(entities)` | Add multiple entities | `Task` |
| `UpdateAsync(entity)` | Update entity | `Task` |
| `RemoveAsync(entity)` | Delete single entity | `Task` |
| `RemoveRangeAsync(entities)` | Delete multiple entities | `Task` |
| `AnyAsync(predicate)` | Check if any match | `Task<bool>` |
| `CountAsync()` | Count all entities | `Task<int>` |
| `CountAsync(predicate)` | Count matching entities | `Task<int>` |

---

### Repository<T> Implementation
**File**: `Repositories/Repository.cs`

**Features**:
- Generic implementation for all BaseEntity types
- Lazy initialization of DbSet
- Automatic change tracking
- Support for soft deletes (via query filters)
- Fully asynchronous operations

**Key Methods**:

```csharp
// Get single entity
var @event = await unitOfWork.Events.GetByIdAsync(1);

// Get all with pagination
var (events, total) = await unitOfWork.Events.GetPagedAsync(1, 10);

// Find with predicate
var upcomingEvents = await unitOfWork.Events.FindAsync(
    e => e.StartDate > DateTime.UtcNow
);

// Add new entity
var newEvent = new Event { Title = "..." };
await unitOfWork.Events.AddAsync(newEvent);
await unitOfWork.SaveChangesAsync();

// Update entity
@event.Title = "Updated Title";
await unitOfWork.Events.UpdateAsync(@event);
await unitOfWork.SaveChangesAsync();

// Delete (soft delete)
await unitOfWork.Events.RemoveAsync(@event);
await unitOfWork.SaveChangesAsync();

// Check existence
bool exists = await unitOfWork.Events.AnyAsync(
    e => e.Id == eventId && !e.IsDeleted
);

// Count
int totalEvents = await unitOfWork.Events.CountAsync();
int confirmedBookings = await unitOfWork.Bookings.CountAsync(
    b => b.Status == "Confirmed"
);
```

---

## 2. Unit of Work Pattern

### IUnitOfWork Interface
**File**: `Repositories/IUnitOfWork.cs`

**Responsibilities**:
- Coordinate multiple repositories
- Manage database transactions
- Ensure data consistency

**Repositories Managed**:
```csharp
public interface IUnitOfWork : IAsyncDisposable
{
    IRepository<Event> Events { get; }
    IRepository<User> Users { get; }
    IRepository<Booking> Bookings { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
```

---

### UnitOfWork Implementation
**File**: `Repositories/UnitOfWork.cs`

**Features**:
- Lazy-loads repositories on first access
- Manages database transactions
- Ensures ACID compliance
- Automatic resource cleanup

**Usage Examples**:

```csharp
// Create and register user
public async Task RegisterUserAsync(RegisterUserDto dto)
{
    await using var uow = _unitOfWork; // or injected
    
    try
    {
        await uow.BeginTransactionAsync();
        
        var user = new User 
        { 
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = HashPassword(dto.Password)
        };
        
        await uow.Users.AddAsync(user);
        await uow.CommitTransactionAsync();
    }
    catch
    {
        await uow.RollbackTransactionAsync();
        throw;
    }
}

// Complex operation with multiple entities
public async Task CreateEventWithBookingsAsync(
    CreateEventDto eventDto, 
    int[] userIds)
{
    await using var uow = _unitOfWork;
    
    try
    {
        await uow.BeginTransactionAsync();
        
        // Create event
        var @event = new Event { /*...*/ };
        await uow.Events.AddAsync(@event);
        await uow.SaveChangesAsync();
        
        // Create bookings
        var bookings = userIds.Select(uid => new Booking 
        { 
            UserId = uid, 
            EventId = @event.Id 
        });
        await uow.Bookings.AddRangeAsync(bookings);
        
        await uow.CommitTransactionAsync();
    }
    catch
    {
        await uow.RollbackTransactionAsync();
        throw;
    }
}
```

---

## 3. Dependency Injection Setup

### Registration in Program.cs

```csharp
// 1.1 Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite(connectionString);
});

// 1.5 Add Repository and Service Dependencies
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IEventService, EventService>();

// Additional services as needed
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IBookingService, BookingService>();
```

**Registration Notes**:
- ✅ `AddScoped` - One instance per HTTP request
- ✅ DbContext per request for thread safety
- ✅ Repositories lazy-loaded by UnitOfWork
- ✅ No explicit repository registration needed

---

## 4. Supported Entities

### User Repository
```csharp
// Access users
var user = await uow.Users.GetByIdAsync(userId);
var users = await uow.Users.GetAllAsync();
var activeUsers = await uow.Users.FindAsync(
    u => !u.IsDeleted
);
```

### Event Repository
```csharp
// Access events
var @event = await uow.Events.GetByIdAsync(eventId);
var upcomingEvents = await uow.Events.FindAsync(
    e => e.StartDate > DateTime.UtcNow && !e.IsDeleted
);
var (pagedEvents, total) = await uow.Events.GetPagedAsync(1, 10);
```

### Booking Repository
```csharp
// Access bookings
var booking = await uow.Bookings.GetByIdAsync(bookingId);
var eventBookings = await uow.Bookings.FindAsync(
    b => b.EventId == eventId && b.Status == "Confirmed"
);
var bookingCount = await uow.Bookings.CountAsync();
```

---

## 5. Key Features

### ✅ Async/Await Throughout
- All methods are asynchronous
- Non-blocking database operations
- Better scalability and responsiveness

### ✅ Soft Delete Support
- Query filters exclude deleted records by default
- Entities marked with `IsDeleted = true`
- Maintains data integrity and audit trail

### ✅ Pagination
```csharp
var pageNumber = 1;
var pageSize = 20;
var (items, totalCount) = await repository.GetPagedAsync(pageNumber, pageSize);

var totalPages = (totalCount + pageSize - 1) / pageSize;
```

### ✅ Filtering with Predicates
```csharp
// Simple predicate
var confirmed = await uow.Bookings.FindAsync(
    b => b.Status == "Confirmed"
);

// Complex condition
var recentBookings = await uow.Bookings.FindAsync(
    b => b.CreatedAt > DateTime.UtcNow.AddDays(-7) 
         && b.Status == "Confirmed"
);
```

### ✅ Transaction Support
```csharp
try
{
    await uow.BeginTransactionAsync();
    // Multiple operations
    await uow.CommitTransactionAsync();
}
catch
{
    await uow.RollbackTransactionAsync();
    throw;
}
```

### ✅ Bulk Operations
```csharp
// Add multiple
var entities = new[] { entity1, entity2, entity3 };
await repository.AddRangeAsync(entities);

// Remove multiple
await repository.RemoveRangeAsync(entities);
```

---

## 6. Best Practices

### ✅ Always Use Async Methods
```csharp
// Good
var user = await uow.Users.GetByIdAsync(1);

// Bad - Don't block synchronously
var user = uow.Users.GetByIdAsync(1).Result;
```

### ✅ Handle Null Returns
```csharp
var @event = await uow.Events.GetByIdAsync(id);
if (@event == null)
    throw new KeyNotFoundException($"Event {id} not found");
```

### ✅ Use Pagination for Large Datasets
```csharp
// Good - Paginated
var (events, total) = await uow.Events.GetPagedAsync(page, pageSize);

// Bad - Loads all into memory
var events = await uow.Events.GetAllAsync();
```

### ✅ Dispose UnitOfWork Properly
```csharp
// Using statement (recommended)
await using var uow = new UnitOfWork(context);
// Use uow here

// Or in service with DI
[HttpPost]
public async Task<IActionResult> Create([FromBody] CreateEventDto dto)
{
    // DI handles disposal
}
```

### ✅ Use Transactions for Complex Operations
```csharp
try
{
    await uow.BeginTransactionAsync();
    
    // Multiple related operations
    await uow.Events.AddAsync(@event);
    await uow.Bookings.AddRangeAsync(bookings);
    await uow.Users.UpdateAsync(organizer);
    
    await uow.CommitTransactionAsync(); // All or nothing
}
catch
{
    await uow.RollbackTransactionAsync(); // Rollback all
    throw;
}
```

---

## 7. Performance Considerations

### Query Optimization
```csharp
// Good - Only what's needed
var eventBasics = await uow.Events
    .FindAsync(e => e.Status == "Scheduled")
    .Select(e => new { e.Id, e.Title })
    .ToListAsync();

// Avoid - Loads full entities
var events = await uow.Events.FindAsync(
    e => e.Status == "Scheduled"
);
```

### Counting Before Pagination
```csharp
// GetPagedAsync does this internally
var (items, totalCount) = await uow.Events.GetPagedAsync(1, 10);
// totalCount is already calculated efficiently
```

### Index Utilization
Indexes are configured in EntityConfigurations:
- `IX_Users_Username` (Unique)
- `IX_Users_Email` (Unique)
- `IX_Events_OrganizerId`
- `IX_Events_Status`
- `IX_Bookings_UserEvent` (Composite)

---

## 8. Error Handling

### Common Patterns
```csharp
// Entity not found
try
{
    var entity = await repository.GetByIdAsync(id) 
        ?? throw new KeyNotFoundException($"Entity {id} not found");
}
catch (KeyNotFoundException ex)
{
    return NotFound(new { message = ex.Message });
}

// Duplicate validation
var exists = await uow.Users.AnyAsync(
    u => u.Email == email
);
if (exists)
    throw new InvalidOperationException("Email already in use");

// Transaction failures
try
{
    await uow.CommitTransactionAsync();
}
catch (DbUpdateException ex)
{
    await uow.RollbackTransactionAsync();
    _logger.LogError(ex, "Database update failed");
    throw;
}
```

---

## 9. Testing Considerations

### Mocking Repositories
```csharp
// For unit tests
var mockUnitOfWork = new Mock<IUnitOfWork>();
mockUnitOfWork
    .Setup(uow => uow.Events.GetByIdAsync(It.IsAny<int>(), default))
    .ReturnsAsync(new Event { Id = 1, Title = "Test" });

var service = new EventService(mockUnitOfWork.Object);
```

### Integration Testing
```csharp
// Use test database
var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlite("DataSource=:memory:")
    .Options;

var context = new AppDbContext(options);
var uow = new UnitOfWork(context);

// Test actual repository behavior
var @event = new Event { Title = "Test" };
await uow.Events.AddAsync(@event);
await uow.SaveChangesAsync();

Assert.Equal(1, @event.Id);
```

---

## 10. Usage in Services

### Example: EventService
```csharp
public class EventService : IEventService
{
    private readonly IUnitOfWork _unitOfWork;

    public EventService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<EventDto> CreateEventAsync(
        CreateEventDto dto, 
        int organizerId,
        CancellationToken ct)
    {
        var @event = new Event
        {
            Title = dto.Title,
            OrganizerId = organizerId
        };

        await _unitOfWork.Events.AddAsync(@event, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToDto(@event);
    }

    public async Task<EventDto?> GetEventByIdAsync(
        int eventId, 
        CancellationToken ct)
    {
        var @event = await _unitOfWork.Events.GetByIdAsync(eventId, ct);
        return @event == null ? null : MapToDto(@event);
    }
}
```

---

## Summary

| Component | Purpose | Usage |
|-----------|---------|-------|
| **IRepository<T>** | CRUD abstraction | Direct access to single entity type |
| **Repository<T>** | Generic CRUD impl | Handles all database operations |
| **IUnitOfWork** | Transaction coordinator | Manage multiple repositories |
| **UnitOfWork** | Transaction impl | Coordinate atomic operations |
| **DI Container** | Lifecycle management | Scoped per request |

**Status**: ✅ Production Ready  
**Pattern**: Repository + Unit of Work  
**Async**: ✅ Full async support  
**Testing**: ✅ Mock-friendly  
**Performance**: ✅ Indexed queries  
