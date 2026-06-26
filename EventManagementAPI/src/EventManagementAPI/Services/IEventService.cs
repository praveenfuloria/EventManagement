using EventManagementAPI.DTOs;

namespace EventManagementAPI.Services;

/// <summary>
/// Service interface for event operations
/// Defines business logic contracts
/// </summary>
public interface IEventService
{
    /// <summary>
    /// Gets an event by ID
    /// </summary>
    Task<EventResponse?> GetEventByIdAsync(int eventId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets events using public search/filter criteria
    /// </summary>
    Task<IEnumerable<EventResponse>> GetEventsAsync(EventFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets events with pagination
    /// </summary>
    Task<(IEnumerable<EventResponse> Items, int TotalCount)> GetEventsPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets events by organizer
    /// </summary>
    Task<IEnumerable<EventResponse>> GetEventsByOrganizerAsync(string organizerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new event
    /// </summary>
    Task<EventResponse> CreateEventAsync(CreateEvent createEvent, string organizerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing event
    /// </summary>
    Task<EventResponse> UpdateEventAsync(int eventId, UpdateEvent updateEvent, string requesterUserId, bool isAdmin, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an event
    /// </summary>
    Task<bool> DeleteEventAsync(int eventId, string requesterUserId, bool isAdmin, CancellationToken cancellationToken = default);

    /// <summary>
    /// Registers an attendee for an event
    /// </summary>
    Task<bool> RegisterAttendeeAsync(int eventId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Unregisters an attendee from an event
    /// </summary>
    Task<bool> UnregisterAttendeeAsync(int eventId, CancellationToken cancellationToken = default);
}
