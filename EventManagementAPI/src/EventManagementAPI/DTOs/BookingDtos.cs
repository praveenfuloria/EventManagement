using System.ComponentModel.DataAnnotations;

namespace EventManagementAPI.DTOs;

/// <summary>
/// DTO for creating a new booking.
/// </summary>
public class CreateBooking
{
    [Required]
    [Range(1, int.MaxValue)]
    public int EventId { get; set; }

    [Range(1, 100)]
    public int NumberOfSeats { get; set; } = 1;

    [StringLength(1000)]
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for returning booking data.
/// </summary>
public class BookingResponse
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int EventId { get; set; }
    public string Status { get; set; } = string.Empty;
    public int NumberOfSeats { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// DTO for organizer/admin booking management updates.
/// </summary>
public class ManageBookingRequest
{
    [StringLength(50)]
    public string? Status { get; set; }

    [Range(1, 100)]
    public int? NumberOfSeats { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for booking management view with attendee and event details.
/// </summary>
public class BookingManagementResponse
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public int EventId { get; set; }
    public string EventTitle { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int NumberOfSeats { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
