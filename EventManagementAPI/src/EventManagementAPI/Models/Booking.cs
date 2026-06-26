namespace EventManagementAPI.Models;

/// <summary>
/// Booking domain model
/// Represents event bookings/registrations by users
/// </summary>
public class Booking : BaseEntity
{
    /// <summary>
    /// User ID who made the booking
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Event ID being booked
    /// </summary>
    public int EventId { get; set; }

    /// <summary>
    /// Booking status (e.g., Confirmed, Cancelled, Attended)
    /// </summary>
    public string Status { get; set; } = "Confirmed";

    /// <summary>
    /// Number of seats booked
    /// </summary>
    public int NumberOfSeats { get; set; } = 1;

    /// <summary>
    /// Booking notes or special requests
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Navigation property - User who made this booking
    /// </summary>
    public User? User { get; set; }

    /// <summary>
    /// Navigation property - Event being booked
    /// </summary>
    public Event? Event { get; set; }
}
