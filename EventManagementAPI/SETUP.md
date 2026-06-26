# EventManagementAPI - Setup & Quick Start Guide

## Quick Start

### 1. Prerequisites
- .NET 9 SDK: https://dotnet.microsoft.com/download/dotnet/9.0
- Visual Studio 2022 or VS Code
- Git

### 2. Clone & Restore
```bash
cd EventManagementAPI
dotnet restore
```

### 3. Build & Run
```bash
cd src/EventManagementAPI
dotnet run
```

Access Swagger UI: `https://localhost:5001`

---

## Complete Setup Steps

### Step 1: Database Initialization

#### Option A: Automatic Migration (Uncomment in Program.cs)
Uncomment lines 95-100 in `Program.cs` to auto-apply migrations on startup:
```csharp
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
    }
}
```

#### Option B: Manual Migration
```bash
# Create initial migration
dotnet ef migrations add InitialCreate `
  --project src/EventManagementAPI

# Apply migration to database
dotnet ef database update `
  --project src/EventManagementAPI
```

### Step 2: Configure JWT Settings

1. **Development** (`appsettings.Development.json`):
   - Default settings are pre-configured for testing
   - Token expiration: 24 hours (1440 minutes)

2. **Production** (`appsettings.json`):
   - Update `SecretKey` with a strong, unique key (minimum 32 characters)
   - Update `Issuer` and `Audience` with your domain
   - Reduce `ExpirationMinutes` (e.g., 60 minutes)

### Step 3: Environment Variables (.env)

Copy `.env.example` to `.env`:
```bash
cp .env.example .env
```

Update with your values:
```
DATABASE_CONNECTION_STRING=Data Source=EventManagement.db
JWT_SECRET_KEY=<your-32-char-secret-key>
ASPNETCORE_ENVIRONMENT=Development
```

### Step 4: Run the Application

#### Development Mode
```bash
dotnet run --launch-profile https
```

#### Production Mode
```bash
dotnet run --configuration Release
```

#### Docker
```bash
docker-compose up --build
```

---

## API Usage Examples

### 1. Get All Events
```bash
curl -X GET "https://localhost:5001/api/v1/events" \
  -H "accept: application/json"
```

### 2. Get Paginated Events
```bash
curl -X GET "https://localhost:5001/api/v1/events/paged?pageNumber=1&pageSize=10" \
  -H "accept: application/json"
```

### 3. Create Event (Requires JWT Token)
```bash
# First, generate a token (implement auth endpoint)
TOKEN="your-jwt-token-here"

curl -X POST "https://localhost:5001/api/v1/events" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Tech Conference",
    "description": "Annual tech conference",
    "startDate": "2025-06-15T09:00:00Z",
    "endDate": "2025-06-15T17:00:00Z",
    "location": "San Francisco",
    "maxAttendees": 500
  }'
```

### 4. Update Event
```bash
curl -X PUT "https://localhost:5001/api/v1/events/1" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Tech Conference 2025 - Updated",
    "status": "InProgress"
  }'
```

### 5. Register Attendee
```bash
curl -X POST "https://localhost:5001/api/v1/events/1/register" \
  -H "Authorization: Bearer $TOKEN"
```

### 6. Delete Event
```bash
curl -X DELETE "https://localhost:5001/api/v1/events/1" \
  -H "Authorization: Bearer $TOKEN"
```

---

## Project Structure Overview

```
EventManagementAPI/
├── src/EventManagementAPI/           # Main project
│   ├── Controllers/                  # HTTP endpoints
│   ├── Services/                     # Business logic
│   ├── Repositories/                 # Data access
│   ├── Models/                       # Domain entities
│   ├── Data/                         # EF Core DbContext
│   ├── DTOs/                         # Data transfer objects
│   ├── Authentication/               # JWT handling
│   ├── Middleware/                   # Custom middleware
│   ├── Program.cs                    # App configuration
│   └── Properties/launchSettings.json # Debug profiles
├── EventManagementAPI.sln            # Solution file
├── Dockerfile                        # Docker image
├── docker-compose.yml                # Docker composition
├── .env.example                      # Environment template
├── README.md                         # Full documentation
└── SETUP.md                          # This file
```

---

## Key Configuration Files

### appsettings.json
- Connection strings
- JWT settings (production)
- Logging configuration

### appsettings.Development.json
- JWT settings (development)
- Extended logging (Debug level)

### Program.cs
- Dependency injection setup
- Database configuration
- Authentication middleware
- CORS policy
- Swagger configuration

---

## Dependency Injection Container

All services are registered in `Program.cs`:

```csharp
// DbContext
builder.Services.AddDbContext<AppDbContext>(...)

// Authentication
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>()

// Business Logic
builder.Services.AddScoped<IEventService, EventService>()

// Data Access
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>()
```

---

## Architecture Layers

### 1. Controller Layer
- **File**: `Controllers/EventsController.cs`
- **Purpose**: HTTP request/response handling
- **Responsibility**: Routing, validation, authorization

### 2. Service Layer
- **Files**: `Services/IEventService.cs`, `Services/EventService.cs`
- **Purpose**: Business logic implementation
- **Responsibility**: Domain rules, calculations, validations

### 3. Repository Layer
- **Files**: `Repositories/IRepository.cs`, `Repositories/Repository.cs`
- **Purpose**: Generic data access abstraction
- **Responsibility**: CRUD operations, queries

### 4. Unit of Work
- **Files**: `Repositories/IUnitOfWork.cs`, `Repositories/UnitOfWork.cs`
- **Purpose**: Transaction management
- **Responsibility**: Coordinate multiple repositories, manage transactions

### 5. Data Layer
- **Files**: `Data/AppDbContext.cs`, `Data/EntityConfigurations/`
- **Purpose**: EF Core configuration
- **Responsibility**: Entity mapping, database schema

---

## Entity-Relationship Diagram

```
BaseEntity (Abstract)
├── Id (PK)
├── CreatedAt
├── UpdatedAt
├── IsDeleted
└── DeletedAt

Event (extends BaseEntity)
├── Title
├── Description
├── StartDate
├── EndDate
├── Location
├── MaxAttendees
├── CurrentAttendees
├── OrganizerId
└── Status
```

---

## Common Tasks

### Add a New Entity

1. **Create Model** in `Models/`:
```csharp
public class Venue : BaseEntity
{
    public string Name { get; set; }
    public string Address { get; set; }
}
```

2. **Create Configuration** in `Data/EntityConfigurations/`:
```csharp
public class VenueConfiguration : IEntityTypeConfiguration<Venue>
{
    public void Configure(EntityTypeBuilder<Venue> builder)
    {
        builder.ToTable("Venues", "dbo");
        builder.Property(v => v.Name).IsRequired().HasMaxLength(200);
    }
}
```

3. **Add DbSet** to `AppDbContext.cs`:
```csharp
public DbSet<Venue> Venues { get; set; } = null!;
```

4. **Create Service** in `Services/`:
```csharp
public interface IVenueService { }
public class VenueService : IVenueService { }
```

5. **Register in DI** in `Program.cs`:
```csharp
builder.Services.AddScoped<IVenueService, VenueService>();
```

### Add Migration
```bash
dotnet ef migrations add AddVenueEntity --project src/EventManagementAPI
dotnet ef database update --project src/EventManagementAPI
```

---

## Troubleshooting

### Issue: Database not found
**Solution**: Ensure `EventManagement.db` exists or run migrations:
```bash
dotnet ef database update --project src/EventManagementAPI
```

### Issue: JWT token not working
**Solution**: 
- Verify token format: `Bearer <token>`
- Check expiration time in `appsettings.json`
- Ensure `SecretKey` matches token generation key

### Issue: Port already in use
**Solution**: Change port in `launchSettings.json` or kill process:
```bash
# Windows
netstat -ano | findstr :5001
taskkill /PID <PID> /F

# Linux/Mac
lsof -i :5001
kill -9 <PID>
```

---

## Performance Tips

1. **Enable Query Caching**: Implement Redis for frequently accessed data
2. **Use Async Operations**: Already implemented throughout
3. **Index Frequently Queried Columns**: Already indexed (OrganizerId, Status, IsDeleted)
4. **Pagination**: Always paginate large result sets
5. **Lazy Loading**: Configure explicitly in DbContext

---

## Security Checklist

- [ ] Update JWT `SecretKey` (32+ characters)
- [ ] Set appropriate `ExpirationMinutes` (60 for production)
- [ ] Enable HTTPS in production
- [ ] Validate all user inputs
- [ ] Use parameterized queries (EF Core does this)
- [ ] Implement rate limiting
- [ ] Add authentication to sensitive endpoints
- [ ] Enable CORS for trusted origins only
- [ ] Use environment variables for secrets
- [ ] Regular security updates for NuGet packages

---

## Testing the API

### Using Swagger UI
1. Navigate to `https://localhost:5001`
2. Click "Authorize" button
3. Enter token in format: `Bearer <your-token>`
4. Try endpoints

### Using Postman
1. Create new collection
2. Add endpoints with auth header: `Authorization: Bearer <token>`
3. Set request body to JSON
4. Send requests

### Using cURL (see examples above)

---

## Next Steps

1. ✅ Setup complete
2. Generate JWT tokens (implement auth endpoint)
3. Test all endpoints
4. Add unit tests
5. Implement logging
6. Deploy to Azure/AWS
7. Monitor and optimize

---

**For detailed API documentation, see README.md**
