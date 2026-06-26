# Entity Management - Quick Reference Guide

## Database Tables Overview

```
Users Table
├── PrimaryKey: Id
├── Unique: Username, Email
└── Relationships: 
    ├── OrganizedEvents (1:N → Events)
    └── Bookings (1:N → Bookings)

Events Table (Modified)
├── PrimaryKey: Id
├── ForeignKey: OrganizerId → Users.Id (optional, SetNull)
└── Relationships:
    ├── Organizer (N:1 ← User)
    └── Bookings (1:N → Bookings)

Bookings Table
├── PrimaryKey: Id
├── ForeignKeys: 
│   ├── UserId → Users.Id (cascade delete)
│   └── EventId → Events.Id (cascade delete)
└── Relationships:
    ├── User (N:1)
    └── Event (N:1)
```

## Sample SQL Queries

### Get all events with their organizer
```sql
SELECT e.*, u.Username as OrganizerName
FROM Events e
LEFT JOIN Users u ON e.OrganizerId = u.Id
WHERE e.IsDeleted = 0
ORDER BY e.StartDate;
```

### Get all bookings for an event with attendee details
```sql
SELECT b.*, u.Username, e.Title as EventTitle
FROM Bookings b
INNER JOIN Users u ON b.UserId = u.Id
INNER JOIN Events e ON b.EventId = e.Id
WHERE b.EventId = 1 AND b.IsDeleted = 0;
```

### Get total bookings and attendee count by event
```sql
SELECT 
    e.Id,
    e.Title,
    COUNT(b.Id) as TotalBookings,
    SUM(b.NumberOfSeats) as TotalAttendees
FROM Events e
LEFT JOIN Bookings b ON e.Id = b.EventId AND b.IsDeleted = 0
WHERE e.IsDeleted = 0
GROUP BY e.Id, e.Title;
```

### Get all events organized by a specific user
```sql
SELECT *
FROM Events
WHERE OrganizerId = 1 AND IsDeleted = 0
ORDER BY StartDate;
```

## Seed Data Reference

### Users
| Id | Username | Role | Email |
|----|----------|------|-------|
| 1 | john_organizer | Organizer | john@example.com |
| 2 | jane_attendee | Attendee | jane@example.com |
| 3 | admin_user | Admin | admin@example.com |
| 4 | bob_attendee | Attendee | bob@example.com |

### Events
| Id | Title | Organizer | Attendees |
|----|-------|-----------|-----------|
| 1 | Tech Conference 2025 | john_organizer (1) | 2 |
| 2 | Web Development Workshop | john_organizer (1) | 1 |
| 3 | Networking Meetup | john_organizer (1) | 0 |

### Bookings
| Id | User | Event | Seats | Status |
|----|------|-------|-------|--------|
| 1 | jane_attendee (2) | Tech Conference (1) | 1 | Confirmed |
| 2 | bob_attendee (4) | Tech Conference (1) | 2 | Confirmed |
| 3 | jane_attendee (2) | Workshop (2) | 1 | Confirmed |

## Entity Relationships in EF Core

### One User → Many Events (as Organizer)
```csharp
var organizerWithEvents = dbContext.Users
    .Include(u => u.OrganizedEvents)
    .FirstOrDefault(u => u.Id == 1);

// Results in SQL:
// SELECT * FROM Users WHERE Id = 1
// SELECT * FROM Events WHERE OrganizerId = 1 AND IsDeleted = 0
```

### One Event → Many Bookings
```csharp
var eventWithBookings = dbContext.Events
    .Include(e => e.Bookings)
    .ThenInclude(b => b.User)
    .FirstOrDefault(e => e.Id == 1);

// Results in SQL:
// SELECT * FROM Events WHERE Id = 1
// SELECT * FROM Bookings WHERE EventId = 1 AND IsDeleted = 0
// SELECT * FROM Users WHERE Id IN (...)
```

### All Bookings with User and Event
```csharp
var allBookings = dbContext.Bookings
    .Include(b => b.User)
    .Include(b => b.Event)
    .ToList();
```

### Deleted Cascade Behavior
```csharp
// When deleting a User, all their Bookings are cascade deleted
// When deleting an Event, all its Bookings are cascade deleted
// When deleting an Event Organizer (User), the Event's OrganizerId is set to NULL

var user = dbContext.Users.FirstOrDefault(u => u.Id == 2);
dbContext.Users.Remove(user);
await dbContext.SaveChangesAsync();
// Result: All bookings for user 2 are deleted
```

## Clean Architecture Benefits

### Separation of Concerns
✅ Models define domain entities  
✅ Configurations manage database mapping  
✅ Services contain business logic  
✅ Controllers handle HTTP requests  

### Scalability
✅ Easy to add new entities  
✅ Flexible relationship configuration  
✅ Query filters for consistent behavior  

### Maintainability
✅ Centralized entity configuration  
✅ Clear relationship definitions  
✅ Automatic timestamp updates  
✅ Consistent soft delete behavior  

### Testability
✅ Repository pattern enables mocking  
✅ DTOs separate data contracts  
✅ Dependency injection support  

## Adding New Features

### Add User Registration
```csharp
// In UserService
public async Task<UserDto> RegisterAsync(RegisterUserDto dto)
{
    if (await Users.AnyAsync(u => u.Email == dto.Email))
        throw new InvalidOperationException("Email already in use");

    var user = new User
    {
        Username = dto.Username,
        Email = dto.Email,
        PasswordHash = HashPassword(dto.Password),
        Role = "Attendee"
    };

    await UnitOfWork.Users.AddAsync(user);
    await UnitOfWork.SaveChangesAsync();
    return MapToDto(user);
}
```

### Update Event Organizer
```csharp
// In EventService
public async Task<EventDto> ChangeOrganizerAsync(int eventId, int newOrganizerId)
{
    var @event = await UnitOfWork.Events.GetByIdAsync(eventId);
    var newOrganizer = await UnitOfWork.Users.GetByIdAsync(newOrganizerId);

    if (newOrganizer == null)
        throw new KeyNotFoundException("Organizer not found");

    @event.OrganizerId = newOrganizerId;
    await UnitOfWork.Events.UpdateAsync(@event);
    await UnitOfWork.SaveChangesAsync();

    return MapToDto(@event);
}
```

### Check Event Capacity
```csharp
// In BookingService
public async Task<bool> CanRegisterAsync(int eventId, int numberOfSeats)
{
    var @event = await UnitOfWork.Events.GetByIdAsync(eventId);
    
    if (!@event.MaxAttendees.HasValue)
        return true; // Unlimited capacity

    var totalBookedSeats = @event.Bookings.Sum(b => b.NumberOfSeats);
    return (totalBookedSeats + numberOfSeats) <= @event.MaxAttendees;
}
```

## Performance Tips

### Use Query Projections
```csharp
// Good - Only select needed fields
var bookingDetails = dbContext.Bookings
    .Where(b => b.EventId == 1)
    .Select(b => new 
    { 
        b.Id, 
        UserName = b.User.Username,
        EventTitle = b.Event.Title
    })
    .ToList();

// Avoid - Loads entire entities
var bookings = dbContext.Bookings
    .Include(b => b.User)
    .Include(b => b.Event)
    .Where(b => b.EventId == 1)
    .ToList();
```

### Use Pagination
```csharp
// Always paginate large result sets
int pageNumber = 1;
int pageSize = 20;

var (bookings, total) = await UnitOfWork.Bookings
    .GetPagedAsync(pageNumber, pageSize);

var totalPages = (total + pageSize - 1) / pageSize;
```

### Efficient Updates
```csharp
// Instead of loading and updating
var user = await dbContext.Users.FindAsync(userId);
user.Email = newEmail;
await dbContext.SaveChangesAsync();

// Use direct update for better performance
await dbContext.Users
    .Where(u => u.Id == userId)
    .ExecuteUpdateAsync(s => s.SetProperty(u => u.Email, newEmail));
```

## Common Issues & Solutions

### Issue: Foreign Key Constraints
**Problem**: Can't delete user because they have events
**Solution**: Set cascade delete or orphan events first
```csharp
// Check EventConfiguration.cs - OrganizerId uses SetNull
// So events remain but have NULL organizer
```

### Issue: Null Organizer
**Problem**: Events without organizer (OrganizerId = NULL)
**Solution**: Add migration to set default or handle in code
```csharp
if (@event.OrganizerId == null)
    return "Unassigned Event";
```

### Issue: Missing Seed Data
**Problem**: Database empty after migration
**Solution**: Seed data is in AppDbContext.SeedData()
**Verify**: Check EventManagement.db exists and has data

---

## Next Steps

1. **Create UserService/Controller** for user management
2. **Create BookingService/Controller** for booking management
3. **Add password hashing** to User model
4. **Create DTOs** for each entity
5. **Add unit tests** for relationships
6. **Implement caching** for frequently accessed data

---

**For detailed information, see ENTITIES_UPDATE.md**
