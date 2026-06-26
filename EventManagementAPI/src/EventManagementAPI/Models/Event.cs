namespace EventManagementAPI.Models;

/// <summary>
/// Event domain model
/// </summary>
public class Event : BaseEntity
{
    /// <summary>
    /// Event title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Event description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Event start date and time (UTC)
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Event end date and time (UTC)
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Event location
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// Maximum attendees (null for unlimited)
    /// </summary>
    public int? MaxAttendees { get; set; }

    /// <summary>
    /// Current attendee count
    /// </summary>
    public int CurrentAttendees { get; set; }

    /// <summary>
    /// Event organizer user ID (Foreign Key)
    /// </summary>
    public int? OrganizerId { get; set; }

    /// <summary>
    /// Event status (e.g., Scheduled, InProgress, Completed, Cancelled)
    /// </summary>
    public string Status { get; set; } = "Scheduled";

    /// <summary>
    /// Navigation property - User who organized this event
    /// </summary>
    public User? Organizer { get; set; }

    /// <summary>
    /// Navigation property - Bookings for this event
    /// </summary>
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
