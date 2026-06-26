using EventManagementAPI.DTOs;
using EventManagementAPI.Models;
using EventManagementAPI.Repositories;

namespace EventManagementAPI.Services;

/// <summary>
/// Event service implementation
/// Contains business logic for event management
/// </summary>
public class EventService : IEventService
{
    private readonly IUnitOfWork _unitOfWork;

    public EventService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<EventResponse?> GetEventByIdAsync(int eventId, CancellationToken cancellationToken = default)
    {
        var @event = await _unitOfWork.Events.GetByIdAsync(eventId, cancellationToken);
        return @event == null ? null : MapToResponse(@event);
    }

    public async Task<IEnumerable<EventResponse>> GetEventsAsync(EventFilter filter, CancellationToken cancellationToken = default)
    {
        filter ??= new EventFilter();
        var events = await _unitOfWork.Events.GetAllAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();
            events = events.Where(e =>
                e.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrWhiteSpace(e.Description) && e.Description.Contains(search, StringComparison.OrdinalIgnoreCase)));
        }

        if (!string.IsNullOrWhiteSpace(filter.Location))
        {
            var location = filter.Location.Trim();
            events = events.Where(e => !string.IsNullOrWhiteSpace(e.Location) && e.Location.Contains(location, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            var status = filter.Status.Trim();
            events = events.Where(e => string.Equals(e.Status, status, StringComparison.OrdinalIgnoreCase));
        }

        if (filter.StartFrom.HasValue)
            events = events.Where(e => e.StartDate >= filter.StartFrom.Value);

        if (filter.StartTo.HasValue)
            events = events.Where(e => e.StartDate <= filter.StartTo.Value);

        if (filter.OrganizerId.HasValue)
            events = events.Where(e => e.OrganizerId == filter.OrganizerId.Value);

        return events
            .OrderBy(e => e.StartDate)
            .Select(MapToResponse);
    }

    public async Task<(IEnumerable<EventResponse> Items, int TotalCount)> GetEventsPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _unitOfWork.Events.GetPagedAsync(pageNumber, pageSize, cancellationToken);
        return (items.Select(MapToResponse), totalCount);
    }

    public async Task<IEnumerable<EventResponse>> GetEventsByOrganizerAsync(string organizerId, CancellationToken cancellationToken = default)
    {
        if (!int.TryParse(organizerId, out var orgId))
            return Enumerable.Empty<EventResponse>();

        var events = await _unitOfWork.Events.FindAsync(e => e.OrganizerId == orgId, cancellationToken);
        return events.Select(MapToResponse);
    }

    public async Task<EventResponse> CreateEventAsync(CreateEvent createEvent, string organizerId, CancellationToken cancellationToken = default)
    {
        if (createEvent == null)
            throw new ArgumentNullException(nameof(createEvent));

        if (string.IsNullOrWhiteSpace(organizerId))
            throw new ArgumentException("Organizer ID is required", nameof(organizerId));

        if (!int.TryParse(organizerId, out var orgId))
            throw new ArgumentException("Invalid organizer ID format", nameof(organizerId));

        if (createEvent.StartDate >= createEvent.EndDate)
            throw new ArgumentException("Event start date must be before end date");

        var @event = new Event
        {
            Title = createEvent.Title,
            Description = createEvent.Description,
            StartDate = createEvent.StartDate,
            EndDate = createEvent.EndDate,
            Location = createEvent.Location,
            MaxAttendees = createEvent.MaxAttendees,
            OrganizerId = orgId,
            Status = "Scheduled",
            CurrentAttendees = 0
        };

        await _unitOfWork.Events.AddAsync(@event, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToResponse(@event);
    }

    public async Task<EventResponse> UpdateEventAsync(
        int eventId,
        UpdateEvent updateEvent,
        string requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        if (!int.TryParse(requesterUserId, out var requesterId))
            throw new UnauthorizedAccessException("Invalid user context");

        var @event = await _unitOfWork.Events.GetByIdAsync(eventId, cancellationToken)
            ?? throw new KeyNotFoundException($"Event with ID {eventId} not found");

        if (!isAdmin && @event.OrganizerId != requesterId)
            throw new UnauthorizedAccessException("You are not allowed to update this event");

        // Update only provided properties
        if (!string.IsNullOrWhiteSpace(updateEvent.Title))
            @event.Title = updateEvent.Title;

        if (updateEvent.Description != null)
            @event.Description = updateEvent.Description;

        if (updateEvent.StartDate.HasValue && updateEvent.EndDate.HasValue)
        {
            if (updateEvent.StartDate >= updateEvent.EndDate)
                throw new ArgumentException("Event start date must be before end date");

            @event.StartDate = updateEvent.StartDate.Value;
            @event.EndDate = updateEvent.EndDate.Value;
        }

        if (updateEvent.Location != null)
            @event.Location = updateEvent.Location;

        if (updateEvent.MaxAttendees.HasValue)
        {
            if (updateEvent.MaxAttendees.Value < @event.CurrentAttendees)
                throw new ArgumentException("Maximum attendees cannot be lower than current attendees", nameof(updateEvent.MaxAttendees));

            @event.MaxAttendees = updateEvent.MaxAttendees;
        }

        if (!string.IsNullOrWhiteSpace(updateEvent.Status))
            @event.Status = updateEvent.Status;

        await _unitOfWork.Events.UpdateAsync(@event, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToResponse(@event);
    }

    public async Task<bool> DeleteEventAsync(int eventId, string requesterUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        if (!int.TryParse(requesterUserId, out var requesterId))
            throw new UnauthorizedAccessException("Invalid user context");

        var @event = await _unitOfWork.Events.GetByIdAsync(eventId, cancellationToken);
        if (@event == null)
            return false;

        if (!isAdmin && @event.OrganizerId != requesterId)
            throw new UnauthorizedAccessException("You are not allowed to delete this event");

        await _unitOfWork.Events.RemoveAsync(@event, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> RegisterAttendeeAsync(int eventId, CancellationToken cancellationToken = default)
    {
        var @event = await _unitOfWork.Events.GetByIdAsync(eventId, cancellationToken)
            ?? throw new KeyNotFoundException($"Event with ID {eventId} not found");

        if (@event.MaxAttendees.HasValue && @event.CurrentAttendees >= @event.MaxAttendees)
            throw new InvalidOperationException("Event is at full capacity");

        @event.CurrentAttendees++;
        await _unitOfWork.Events.UpdateAsync(@event, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> UnregisterAttendeeAsync(int eventId, CancellationToken cancellationToken = default)
    {
        var @event = await _unitOfWork.Events.GetByIdAsync(eventId, cancellationToken)
            ?? throw new KeyNotFoundException($"Event with ID {eventId} not found");

        if (@event.CurrentAttendees > 0)
        {
            @event.CurrentAttendees--;
            await _unitOfWork.Events.UpdateAsync(@event, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return true;
    }

    /// <summary>
    /// Maps Event entity to EventResponse
    /// </summary>
    private static EventResponse MapToResponse(Event @event)
    {
        return new EventResponse
        {
            Id = @event.Id,
            Title = @event.Title,
            Description = @event.Description,
            StartDate = @event.StartDate,
            EndDate = @event.EndDate,
            Location = @event.Location,
            MaxAttendees = @event.MaxAttendees,
            CurrentAttendees = @event.CurrentAttendees,
            OrganizerId = @event.OrganizerId,
            Status = @event.Status,
            CreatedAt = @event.CreatedAt,
            UpdatedAt = @event.UpdatedAt
        };
    }
}
