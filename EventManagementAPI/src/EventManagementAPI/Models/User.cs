namespace EventManagementAPI.Models;

/// <summary>
/// User domain model
/// Represents registered users in the system
/// </summary>
public class User : BaseEntity
{
    /// <summary>
    /// User's unique username
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Hashed password
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// User email address
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// User's role (e.g., Admin, Organizer, Attendee)
    /// </summary>
    public string Role { get; set; } = "Attendee";

    /// <summary>
    /// Navigation property - Events organized by this user
    /// </summary>
    public ICollection<Event> OrganizedEvents { get; set; } = new List<Event>();

    /// <summary>
    /// Navigation property - Bookings made by this user
    /// </summary>
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
