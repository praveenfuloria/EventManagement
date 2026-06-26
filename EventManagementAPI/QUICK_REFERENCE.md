# Quick Reference - Data Access Layer

## 🔧 Installation

Already done! Add to your controller/service:
```csharp
public class MyService
{
    private readonly IUnitOfWork _unitOfWork;
    
    public MyService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
}
```

---

## 📚 Repository Methods

### Single Entity Operations
```csharp
var entity = await _unitOfWork.Events.GetByIdAsync(id);
await _unitOfWork.Events.AddAsync(entity);
await _unitOfWork.Events.UpdateAsync(entity);
await _unitOfWork.Events.RemoveAsync(entity);
```

### Multiple Entities
```csharp
var all = await _unitOfWork.Events.GetAllAsync();
var (items, total) = await _unitOfWork.Events.GetPagedAsync(1, 10);
var filtered = await _unitOfWork.Events.FindAsync(e => e.Status == "Active");
await _unitOfWork.Events.RemoveRangeAsync(entities);
```

### Checks
```csharp
bool exists = await _unitOfWork.Events.AnyAsync(e => e.Id == 5);
int count = await _unitOfWork.Events.CountAsync();
int active = await _unitOfWork.Events.CountAsync(e => !e.IsDeleted);
```

### Save Changes
```csharp
await _unitOfWork.SaveChangesAsync();
```

---

## 🔄 Transactions

```csharp
try
{
    await _unitOfWork.BeginTransactionAsync();
    // Multiple operations...
    await _unitOfWork.CommitTransactionAsync();
}
catch
{
    await _unitOfWork.RollbackTransactionAsync();
    throw;
}
```

---

## 🗂️ Supported Repositories

```csharp
_unitOfWork.Events      // IRepository<Event>
_unitOfWork.Users       // IRepository<User>
_unitOfWork.Bookings    // IRepository<Booking>
```

---

## ⚡ Key Features

| Feature | Example |
|---------|---------|
| **Async** | `await _unitOfWork.Events.GetByIdAsync(id)` |
| **Pagination** | `GetPagedAsync(pageNumber, pageSize)` |
| **Filtering** | `FindAsync(e => e.Status == "Active")` |
| **Soft Delete** | `RemoveAsync(entity)` marks IsDeleted=true |
| **Transactions** | `BeginTransactionAsync()` / `CommitTransactionAsync()` |

---

## 🎯 Common Patterns

### List with Pagination
```csharp
var (events, total) = await _unitOfWork.Events.GetPagedAsync(1, 10);
var pages = (total + 9) / 10;
return Ok(new { items = events, pages });
```

### Find or 404
```csharp
var entity = await _unitOfWork.Events.GetByIdAsync(id)
    ?? throw new KeyNotFoundException("Not found");
```

### Create and Save
```csharp
var entity = new Event { Title = "New" };
await _unitOfWork.Events.AddAsync(entity);
await _unitOfWork.SaveChangesAsync();
return CreatedAtAction(nameof(Get), new { id = entity.Id }, entity);
```

### Update
```csharp
var entity = await _unitOfWork.Events.GetByIdAsync(id);
entity.Title = dto.Title;
await _unitOfWork.Events.UpdateAsync(entity);
await _unitOfWork.SaveChangesAsync();
```

### Delete (Soft)
```csharp
var entity = await _unitOfWork.Events.GetByIdAsync(id);
await _unitOfWork.Events.RemoveAsync(entity);
await _unitOfWork.SaveChangesAsync();
```

---

## 📋 Files Created/Modified

| File | Purpose |
|------|---------|
| `Repositories/IRepository.cs` | Generic interface |
| `Repositories/Repository.cs` | Generic implementation |
| `Repositories/IUnitOfWork.cs` | Transaction interface |
| `Repositories/UnitOfWork.cs` | Transaction implementation |
| `Program.cs` | DI registration |

---

## ✅ Build Status

```
✅ Compilation successful
✅ Zero errors
✅ Zero warnings
✅ Ready for use
```

---

## 📖 Full Documentation

- [DATA_ACCESS_LAYER.md](DATA_ACCESS_LAYER.md) - Complete guide
- [DATA_ACCESS_LAYER_COMPLETE.md](DATA_ACCESS_LAYER_COMPLETE.md) - Details
- [PHASE3_VERIFICATION.md](PHASE3_VERIFICATION.md) - Checklist
- [PHASE3_SUMMARY.md](PHASE3_SUMMARY.md) - Overview

---

## 🚀 Usage in Service

```csharp
public class EventService : IEventService
{
    private readonly IUnitOfWork _unitOfWork;

    public EventService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<EventDto> CreateAsync(CreateEventDto dto, int userId)
    {
        var entity = new Event 
        { 
            Title = dto.Title, 
            OrganizerId = userId 
        };
        await _unitOfWork.Events.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(entity);
    }

    public async Task<(List<EventDto>, int)> GetPagedAsync(int page, int size)
    {
        var (entities, total) = await _unitOfWork.Events.GetPagedAsync(page, size);
        return (entities.Select(MapToDto).ToList(), total);
    }
}
```

---

## 🛡️ Error Handling

```csharp
try
{
    var entity = await _unitOfWork.Events.GetByIdAsync(id);
    if (entity == null)
        throw new KeyNotFoundException("Event not found");
    
    // Process...
    await _unitOfWork.SaveChangesAsync();
}
catch (KeyNotFoundException ex)
{
    return NotFound(new { message = ex.Message });
}
catch (DbUpdateException ex)
{
    return BadRequest(new { message = "Database error" });
}
```

---

## ✨ Performance Tips

- Use `GetPagedAsync()` instead of `GetAllAsync()` for large datasets
- Use `AnyAsync()` to check existence instead of `GetAllAsync()`
- Use `CountAsync()` for counting instead of loading all entities
- Use `FindAsync()` with specific predicates to filter early
- Transactions group multiple operations into atomic units

---

**Status**: ✅ Production Ready  
**All 5 Tasks**: ✅ Complete  
**Build**: ✅ Success  
**Documentation**: ✅ Comprehensive  
