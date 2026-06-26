using EventManagementAPI.DTOs;
using EventManagementAPI.Models;
using EventManagementAPI.Repositories;

namespace EventManagementAPI.Services;

/// <summary>
/// Booking service implementation.
/// </summary>
public class BookingService : IBookingService
{
    private readonly IUnitOfWork _unitOfWork;
    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Confirmed",
        "Cancelled",
        "Attended",
        "Postponed"
    };

    public BookingService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<BookingResponse> CreateBookingAsync(CreateBooking request, string userId, CancellationToken cancellationToken = default)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        if (!int.TryParse(userId, out var userIdValue))
            throw new UnauthorizedAccessException("Invalid user context");

        var user = await _unitOfWork.Users.GetByIdAsync(userIdValue, cancellationToken)
            ?? throw new UnauthorizedAccessException("User not found");

        var @event = await _unitOfWork.Events.GetByIdAsync(request.EventId, cancellationToken)
            ?? throw new KeyNotFoundException($"Event with ID {request.EventId} not found");

        if (request.NumberOfSeats < 1)
            throw new ArgumentException("Number of seats must be at least 1", nameof(request.NumberOfSeats));

        if (@event.MaxAttendees.HasValue && @event.CurrentAttendees + request.NumberOfSeats > @event.MaxAttendees.Value)
            throw new InvalidOperationException("Event does not have enough available seats");

        var existingBooking = await _unitOfWork.Bookings.AnyAsync(
            b => b.UserId == userIdValue && b.EventId == request.EventId && b.Status != "Cancelled",
            cancellationToken);

        if (existingBooking)
            throw new InvalidOperationException("User already has an active booking for this event");

        var booking = new Booking
        {
            UserId = user.Id,
            EventId = request.EventId,
            NumberOfSeats = request.NumberOfSeats,
            Notes = request.Notes,
            Status = "Confirmed",
            IsDeleted = false
        };

        @event.CurrentAttendees += request.NumberOfSeats;

        await _unitOfWork.Bookings.AddAsync(booking, cancellationToken);
        await _unitOfWork.Events.UpdateAsync(@event, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToResponse(booking);
    }

    public async Task<IEnumerable<BookingResponse>> GetUserBookingsAsync(string userId, CancellationToken cancellationToken = default)
    {
        if (!int.TryParse(userId, out var userIdValue))
            throw new UnauthorizedAccessException("Invalid user context");

        var bookings = await _unitOfWork.Bookings.FindAsync(b => b.UserId == userIdValue, cancellationToken);

        return bookings
            .OrderByDescending(b => b.CreatedAt)
            .Select(MapToResponse);
    }

    public async Task<IEnumerable<BookingManagementResponse>> GetOrganizerBookingsAsync(string organizerId, CancellationToken cancellationToken = default)
    {
        if (!int.TryParse(organizerId, out var organizerIdValue))
            throw new UnauthorizedAccessException("Invalid user context");

        var organizerEvents = await _unitOfWork.Events.FindAsync(e => e.OrganizerId == organizerIdValue, cancellationToken);
        var eventIds = organizerEvents.Select(e => e.Id).ToList();
        if (eventIds.Count == 0)
            return Enumerable.Empty<BookingManagementResponse>();

        var bookings = await _unitOfWork.Bookings.FindAsync(b => eventIds.Contains(b.EventId), cancellationToken);
        if (!bookings.Any())
            return Enumerable.Empty<BookingManagementResponse>();

        var userIds = bookings.Select(b => b.UserId).Distinct().ToList();
        var users = await _unitOfWork.Users.FindAsync(u => userIds.Contains(u.Id), cancellationToken);

        var userLookup = users.ToDictionary(u => u.Id);
        var eventLookup = organizerEvents.ToDictionary(e => e.Id);

        return bookings
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => MapToManagementResponse(b, userLookup, eventLookup));
    }

    public async Task<BookingResponse> UpdateBookingStatusAsync(int bookingId, string status, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(status))
            throw new ArgumentException("Booking status is required", nameof(status));

        if (!AllowedStatuses.Contains(status))
            throw new ArgumentException("Invalid booking status. Allowed values: Confirmed, Cancelled, Attended, Postponed", nameof(status));

        var booking = await _unitOfWork.Bookings.GetByIdAsync(bookingId, cancellationToken)
            ?? throw new KeyNotFoundException($"Booking with ID {bookingId} not found");

        var @event = await _unitOfWork.Events.GetByIdAsync(booking.EventId, cancellationToken)
            ?? throw new KeyNotFoundException($"Event with ID {booking.EventId} not found");

        var normalizedStatus = status.Trim();
        if (!string.Equals(booking.Status, normalizedStatus, StringComparison.OrdinalIgnoreCase))
        {
            var movingToCancelled = string.Equals(normalizedStatus, "Cancelled", StringComparison.OrdinalIgnoreCase);
            var movingFromCancelled = string.Equals(booking.Status, "Cancelled", StringComparison.OrdinalIgnoreCase);

            if (movingToCancelled && !movingFromCancelled)
                @event.CurrentAttendees = Math.Max(0, @event.CurrentAttendees - booking.NumberOfSeats);

            if (movingFromCancelled && !movingToCancelled)
            {
                if (@event.MaxAttendees.HasValue && @event.CurrentAttendees + booking.NumberOfSeats > @event.MaxAttendees.Value)
                    throw new InvalidOperationException("Event does not have enough available seats");

                @event.CurrentAttendees += booking.NumberOfSeats;
            }

            booking.Status = normalizedStatus;
            await _unitOfWork.Events.UpdateAsync(@event, cancellationToken);
            await _unitOfWork.Bookings.UpdateAsync(booking, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return MapToResponse(booking);
    }

    public async Task<BookingManagementResponse> ManageBookingAsync(
        int bookingId,
        ManageBookingRequest request,
        string managerUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        if (!int.TryParse(managerUserId, out var managerIdValue))
            throw new UnauthorizedAccessException("Invalid user context");

        var booking = await _unitOfWork.Bookings.GetByIdAsync(bookingId, cancellationToken)
            ?? throw new KeyNotFoundException($"Booking with ID {bookingId} not found");

        var @event = await _unitOfWork.Events.GetByIdAsync(booking.EventId, cancellationToken)
            ?? throw new KeyNotFoundException($"Event with ID {booking.EventId} not found");

        if (!isAdmin && @event.OrganizerId != managerIdValue)
            throw new UnauthorizedAccessException("You are not allowed to manage this booking");

        var normalizedStatus = string.IsNullOrWhiteSpace(request.Status)
            ? booking.Status
            : request.Status.Trim();

        if (!AllowedStatuses.Contains(normalizedStatus))
            throw new ArgumentException("Invalid booking status. Allowed values: Confirmed, Cancelled, Attended, Postponed", nameof(request.Status));

        var targetSeats = request.NumberOfSeats ?? booking.NumberOfSeats;
        if (targetSeats < 1)
            throw new ArgumentException("Number of seats must be at least 1", nameof(request.NumberOfSeats));

        var previousContribution = IsActiveStatus(booking.Status) ? booking.NumberOfSeats : 0;
        var newContribution = IsActiveStatus(normalizedStatus) ? targetSeats : 0;
        var additionalRequiredSeats = newContribution - previousContribution;

        if (additionalRequiredSeats > 0 && @event.MaxAttendees.HasValue && @event.CurrentAttendees + additionalRequiredSeats > @event.MaxAttendees.Value)
            throw new InvalidOperationException("Event does not have enough available seats");

        if (additionalRequiredSeats != 0)
            @event.CurrentAttendees = Math.Max(0, @event.CurrentAttendees + additionalRequiredSeats);

        booking.Status = normalizedStatus;
        booking.NumberOfSeats = targetSeats;

        if (request.Notes != null)
            booking.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();

        await _unitOfWork.Events.UpdateAsync(@event, cancellationToken);
        await _unitOfWork.Bookings.UpdateAsync(booking, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var attendee = await _unitOfWork.Users.GetByIdAsync(booking.UserId, cancellationToken);
        return MapToManagementResponse(
            booking,
            new Dictionary<int, User> { [booking.UserId] = attendee ?? new User { Id = booking.UserId, Username = "Unknown", Email = "" } },
            new Dictionary<int, Event> { [@event.Id] = @event });
    }

    public async Task<bool> DeleteBookingAsync(int bookingId, string requesterUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        if (!int.TryParse(requesterUserId, out var requesterId))
            throw new UnauthorizedAccessException("Invalid user context");

        var booking = await _unitOfWork.Bookings.GetByIdAsync(bookingId, cancellationToken);
        if (booking is null)
            return false;

        var @event = await _unitOfWork.Events.GetByIdAsync(booking.EventId, cancellationToken);

        var isBookingOwner = booking.UserId == requesterId;
        var isOwningOrganizer = @event is not null && @event.OrganizerId == requesterId;
        if (!isAdmin && !isBookingOwner && !isOwningOrganizer)
            throw new UnauthorizedAccessException("You are not allowed to cancel this booking");

        if (@event is not null && !string.Equals(booking.Status, "Cancelled", StringComparison.OrdinalIgnoreCase))
        {
            @event.CurrentAttendees = Math.Max(0, @event.CurrentAttendees - booking.NumberOfSeats);
            await _unitOfWork.Events.UpdateAsync(@event, cancellationToken);
        }

        await _unitOfWork.Bookings.RemoveAsync(booking, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static BookingResponse MapToResponse(Booking booking)
    {
        return new BookingResponse
        {
            Id = booking.Id,
            UserId = booking.UserId,
            EventId = booking.EventId,
            Status = booking.Status,
            NumberOfSeats = booking.NumberOfSeats,
            Notes = booking.Notes,
            CreatedAt = booking.CreatedAt,
            UpdatedAt = booking.UpdatedAt
        };
    }

    private static BookingManagementResponse MapToManagementResponse(
        Booking booking,
        IReadOnlyDictionary<int, User> userLookup,
        IReadOnlyDictionary<int, Event> eventLookup)
    {
        userLookup.TryGetValue(booking.UserId, out var user);
        eventLookup.TryGetValue(booking.EventId, out var @event);

        return new BookingManagementResponse
        {
            Id = booking.Id,
            UserId = booking.UserId,
            Username = user?.Username ?? "Unknown",
            UserEmail = user?.Email ?? string.Empty,
            EventId = booking.EventId,
            EventTitle = @event?.Title ?? $"Event #{booking.EventId}",
            Status = booking.Status,
            NumberOfSeats = booking.NumberOfSeats,
            Notes = booking.Notes,
            CreatedAt = booking.CreatedAt,
            UpdatedAt = booking.UpdatedAt
        };
    }

    private static bool IsActiveStatus(string status)
    {
        return !string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase);
    }
}
