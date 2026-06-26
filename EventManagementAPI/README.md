# Event Management API

## Overview

A **monolithic ASP.NET Core Web API** built with **.NET 9** following **Clean Architecture** principles. This API provides comprehensive event management capabilities with JWT authentication, SQLite persistence, and a well-organized layered architecture.

## Architecture

### Layers

1. **Controllers** - HTTP request handling and routing
2. **Services** - Business logic and domain operations
3. **Repositories** - Data access abstraction
4. **Unit of Work** - Transaction management and coordination
5. **Models** - Domain entities
6. **Data** - Entity Framework Core configuration and migrations

## Project Structure

```
EventManagementAPI/
├── src/
│   └── EventManagementAPI/
│       ├── Controllers/
│       │   └── EventsController.cs
│       ├── Models/
│       │   ├── BaseEntity.cs
│       │   └── Event.cs
│       ├── Data/
│       │   ├── AppDbContext.cs
│       │   ├── AppDbContextFactory.cs
│       │   └── EntityConfigurations/
│       │       └── EventConfiguration.cs
│       ├── Services/
│       │   ├── IEventService.cs
│       │   └── EventService.cs
│       ├── Repositories/
│       │   ├── IRepository.cs
│       │   ├── Repository.cs
│       │   ├── IUnitOfWork.cs
│       │   └── UnitOfWork.cs
│       ├── Authentication/
│       │   ├── JwtSettings.cs
│       │   └── JwtTokenGenerator.cs
│       ├── Middleware/
│       │   └── ExceptionHandlingMiddleware.cs
│       ├── DTOs/
│       │   └── EventDto.cs
│       ├── Program.cs
│       ├── appsettings.json
│       └── appsettings.Development.json
└── EventManagementAPI.sln
```

## Key Features

- ✅ **Clean Architecture** - Separation of concerns across layers
- ✅ **JWT Authentication** - Secure token-based authentication
- ✅ **Entity Framework Core** - ORM with Fluent API configuration
- ✅ **SQLite Database** - Lightweight relational database
- ✅ **Unit of Work Pattern** - Transaction management and repository coordination
- ✅ **Generic Repository** - Reusable data access patterns
- ✅ **Soft Deletes** - Logical deletion with query filters
- ✅ **Audit Properties** - CreatedAt, UpdatedAt, DeletedAt tracking
- ✅ **Global Exception Handling** - Centralized error management
- ✅ **API Documentation** - Swagger/OpenAPI integration
- ✅ **CORS Support** - Cross-origin resource sharing
- ✅ **Async/Await** - Fully asynchronous operations
- ✅ **Dependency Injection** - Built-in ASP.NET Core DI container

## Technology Stack

- **.NET 9.0**
- **ASP.NET Core Web API**
- **Entity Framework Core 9.0**
- **SQLite 3**
- **JWT Bearer Authentication**
- **Swagger/Swashbuckle**

## Getting Started

### Prerequisites

- .NET 9 SDK or later
- Visual Studio 2022 / Visual Studio Code
- SQL Explorer or any SQLite viewer (optional)

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd EventManagementAPI
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the solution**
   ```bash
   dotnet build
   ```

### Database Setup

1. **Create migrations** (if needed)
   ```bash
   dotnet ef migrations add InitialCreate --project src/EventManagementAPI
   ```

2. **Apply migrations**
   ```bash
   dotnet ef database update --project src/EventManagementAPI
   ```

### Running the Application

```bash
cd src/EventManagementAPI
dotnet run
```

The API will be available at `https://localhost:5001` or `http://localhost:5000`

### Development Mode

```bash
dotnet run --launch-profile https
```

## API Endpoints

### Base URL
```
https://localhost:5001/api/v1
```

### Events Endpoints

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|----------------|
| GET | `/events` | Get all events | No |
| GET | `/events?pageNumber=1&pageSize=10` | Get events (paginated) | No |
| GET | `/events/{id}` | Get event by ID | No |
| GET | `/events/organizer/my-events` | Get current user's events | Yes |
| POST | `/events` | Create new event | Yes |
| PUT | `/events/{id}` | Update event | Yes |
| DELETE | `/events/{id}` | Delete event | Yes |
| POST | `/events/{id}/register` | Register as attendee | Yes |
| POST | `/events/{id}/unregister` | Unregister as attendee | Yes |
| GET | `/health` | Health check | No |

### Authentication

1. **Generate JWT Token** (implement login endpoint)
   - Send credentials to your authentication service
   - Receive JWT token

2. **Use Token in Requests**
   ```
   Authorization: Bearer <your-jwt-token>
   ```

## Configuration

### JWT Settings (appsettings.json)

```json
"JwtSettings": {
  "SecretKey": "your-super-secret-key-that-is-at-least-32-characters-long!!!",
  "Issuer": "EventManagementAPI",
  "Audience": "EventManagementAPIUsers",
  "ExpirationMinutes": 60
}
```

### Connection String

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=EventManagement.db"
}
```

## Dependency Injection Setup

Services are configured in `Program.cs`:

```csharp
// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// JWT and Authentication
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => { ... });

// Repositories and Services
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IEventService, EventService>();
```

## Models

### BaseEntity
```csharp
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}
```

### Event
```csharp
public class Event : BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Location { get; set; }
    public int? MaxAttendees { get; set; }
    public int CurrentAttendees { get; set; }
    public string OrganizerId { get; set; }
    public string Status { get; set; }
}
```

## Testing

### Swagger UI
Navigate to `https://localhost:5001` (or `http://localhost:5000` for development)

### Example Requests

**Get All Events:**
```bash
curl -X GET "https://localhost:5001/api/v1/events" \
  -H "accept: application/json"
```

**Create Event (Requires JWT):**
```bash
curl -X POST "https://localhost:5001/api/v1/events" \
  -H "Authorization: Bearer <your-token>" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Tech Conference 2025",
    "description": "Annual tech conference",
    "startDate": "2025-06-15T09:00:00Z",
    "endDate": "2025-06-15T17:00:00Z",
    "location": "San Francisco, CA",
    "maxAttendees": 500
  }'
```

## Middleware

### Exception Handling Middleware
Centralized exception handling with appropriate HTTP status codes

### Authentication Middleware
JWT Bearer token validation and claims extraction

## Soft Delete Implementation

The `AppDbContext` implements soft deletes through:
1. `IsDeleted` flag on entities
2. `DeletedAt` timestamp
3. Query filter to exclude deleted records by default

## Best Practices Implemented

- ✅ **Async/Await Throughout** - Non-blocking operations
- ✅ **Dependency Injection** - Loose coupling and testability
- ✅ **Repository Pattern** - Data access abstraction
- ✅ **Unit of Work Pattern** - Transaction management
- ✅ **DTO Pattern** - Input/output data transfer objects
- ✅ **Fluent API** - Type-safe EF Core configuration
- ✅ **Logging** - Built-in Microsoft.Extensions.Logging
- ✅ **Exception Handling** - Global middleware for consistent error responses
- ✅ **SOLID Principles** - Single responsibility, dependency inversion
- ✅ **API Documentation** - OpenAPI/Swagger integration

## Future Enhancements

- [ ] User identity management and registration
- [ ] Event categories and tags
- [ ] Attendee management and notifications
- [ ] Event reviews and ratings
- [ ] Search and filtering capabilities
- [ ] Unit tests and integration tests
- [ ] Docker containerization
- [ ] CI/CD pipeline
- [ ] Performance caching (Redis)
- [ ] API versioning strategies

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Support

For questions or issues, please contact the development team or open an issue in the repository.

---

**Built with ❤️ following Clean Architecture principles**
