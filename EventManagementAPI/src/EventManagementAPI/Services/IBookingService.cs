using EventManagementAPI.DTOs;

namespace EventManagementAPI.Services;

/// <summary>
/// Booking service abstraction.
/// </summary>
public interface IBookingService
{
    Task<BookingResponse> CreateBookingAsync(CreateBooking request, string userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<BookingResponse>> GetUserBookingsAsync(string userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<BookingManagementResponse>> GetOrganizerBookingsAsync(string organizerId, CancellationToken cancellationToken = default);
    Task<BookingResponse> UpdateBookingStatusAsync(int bookingId, string status, CancellationToken cancellationToken = default);
    Task<BookingManagementResponse> ManageBookingAsync(int bookingId, ManageBookingRequest request, string managerUserId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<bool> DeleteBookingAsync(int bookingId, string requesterUserId, bool isAdmin, CancellationToken cancellationToken = default);
}
