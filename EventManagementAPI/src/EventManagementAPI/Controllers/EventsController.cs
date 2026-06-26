using EventManagementAPI.DTOs;
using EventManagementAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventManagementAPI.Controllers;

/// <summary>
/// Events API controller
/// Handles HTTP requests for event management operations
/// </summary>
[ApiController]
[Route("api/events")]
[Produces("application/json")]
public class EventController : ControllerBase
{
    private readonly IEventService _eventService;
    private readonly ILogger<EventController> _logger;

    public EventController(IEventService eventService, ILogger<EventController> logger)
    {
        _eventService = eventService ?? throw new ArgumentNullException(nameof(eventService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Gets events using public search/filter criteria
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns>List of matching events</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<EventResponse>>> GetAll([FromQuery] EventFilter filter, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching events with filter criteria");
        var events = await _eventService.GetEventsAsync(filter, cancellationToken);
        return Ok(events);
    }

    /// <summary>
    /// Gets events with pagination
    /// </summary>
    /// <param name="pageNumber">Page number (1-based)</param>
    /// <param name="pageSize">Number of items per page</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Paginated list of events</returns>
    [HttpGet("paged")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<object>> GetPaged(int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1 || pageSize < 1)
            return BadRequest("Page number and page size must be greater than 0");

        _logger.LogInformation("Fetching events - Page: {PageNumber}, Size: {PageSize}", pageNumber, pageSize);
        var (events, totalCount) = await _eventService.GetEventsPagedAsync(pageNumber, pageSize, cancellationToken);

        return Ok(new
        {
            items = events,
            pageNumber,
            pageSize,
            totalCount,
            totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        });
    }

    /// <summary>
    /// Gets a specific event by ID
    /// </summary>
    /// <param name="id">Event ID</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Event details</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EventResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching event with ID: {EventId}", id);
        var @event = await _eventService.GetEventByIdAsync(id, cancellationToken);

        if (@event == null)
            return NotFound(new { message = $"Event with ID {id} not found" });

        return Ok(@event);
    }

    /// <summary>
    /// Gets events organized by the current user
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns>List of events organized by the user</returns>
    [Authorize]
    [HttpGet("organizer/my-events")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<EventResponse>>> GetMyEvents(CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(new { message = "User ID not found in token" });

        _logger.LogInformation("Fetching events for organizer: {OrganizerId}", userId);
        var events = await _eventService.GetEventsByOrganizerAsync(userId, cancellationToken);
        return Ok(events);
    }

    /// <summary>
    /// Creates a new event
    /// </summary>
    /// <param name="createEventDto">Event creation data</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Created event</returns>
    [Authorize(Roles = "Organizer,Admin")]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<EventResponse>> Create([FromBody] CreateEvent createEventDto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(new { message = "User ID not found in token" });

        _logger.LogInformation("Creating new event for organizer: {OrganizerId}", userId);
        var createdEvent = await _eventService.CreateEventAsync(createEventDto, userId, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = createdEvent.Id }, createdEvent);
    }

    /// <summary>
    /// Updates an existing event
    /// </summary>
    /// <param name="id">Event ID</param>
    /// <param name="updateEventDto">Event update data</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Updated event</returns>
    [Authorize(Roles = "Organizer,Admin")]
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EventResponse>> Update(int id, [FromBody] UpdateEvent updateEventDto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(new { message = "User ID not found in token" });

        var isAdmin = User.IsInRole("Admin");

        _logger.LogInformation("Updating event with ID: {EventId}", id);

        try
        {
            var updatedEvent = await _eventService.UpdateEventAsync(id, updateEventDto, userId, isAdmin, cancellationToken);
            return Ok(updatedEvent);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = $"Event with ID {id} not found" });
        }
    }

    /// <summary>
    /// Deletes an event
    /// </summary>
    /// <param name="id">Event ID</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Success/failure response</returns>
    [Authorize(Roles = "Organizer,Admin")]
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(new { message = "User ID not found in token" });

        var isAdmin = User.IsInRole("Admin");

        _logger.LogInformation("Deleting event with ID: {EventId}", id);

        bool deleted;
        try
        {
            deleted = await _eventService.DeleteEventAsync(id, userId, isAdmin, cancellationToken);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }

        if (!deleted)
            return NotFound(new { message = $"Event with ID {id} not found" });

        return NoContent();
    }

    /// <summary>
    /// Registers the current user as an attendee for an event
    /// </summary>
    /// <param name="id">Event ID</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Success/failure response</returns>
    [Authorize]
    [HttpPost("{id}/register")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RegisterAttendee(int id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Registering attendee for event ID: {EventId}", id);

        try
        {
            var registered = await _eventService.RegisterAttendeeAsync(id, cancellationToken);
            if (!registered)
                return NotFound(new { message = $"Event with ID {id} not found" });

            return Ok(new { message = "Successfully registered for event" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = $"Event with ID {id} not found" });
        }
    }

    /// <summary>
    /// Unregisters the current user as an attendee from an event
    /// </summary>
    /// <param name="id">Event ID</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Success/failure response</returns>
    [Authorize]
    [HttpPost("{id}/unregister")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UnregisterAttendee(int id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Unregistering attendee from event ID: {EventId}", id);

        try
        {
            var unregistered = await _eventService.UnregisterAttendeeAsync(id, cancellationToken);
            if (!unregistered)
                return NotFound(new { message = $"Event with ID {id} not found" });

            return Ok(new { message = "Successfully unregistered from event" });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = $"Event with ID {id} not found" });
        }
    }
}
