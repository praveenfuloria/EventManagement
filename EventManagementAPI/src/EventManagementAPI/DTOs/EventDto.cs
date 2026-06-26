using System.ComponentModel.DataAnnotations;

namespace EventManagementAPI.DTOs;

/// <summary>
/// DTO for creating a new event
/// </summary>
public class CreateEvent
{
    /// <summary>
    /// Event title
    /// </summary>
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Event description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Event start date and time (UTC)
    /// </summary>
    [Required]
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Event end date and time (UTC)
    /// </summary>
    [Required]
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Event location
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// Maximum attendees (null for unlimited)
    /// </summary>
    [Range(1, int.MaxValue)]
    public int? MaxAttendees { get; set; }
}

/// <summary>
/// DTO for updating an existing event
/// </summary>
public class UpdateEvent
{
    /// <summary>
    /// Event title
    /// </summary>
    [StringLength(200, MinimumLength = 3)]
    public string? Title { get; set; }

    /// <summary>
    /// Event description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Event start date and time (UTC)
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Event end date and time (UTC)
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Event location
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// Maximum attendees (null for unlimited)
    /// </summary>
    [Range(1, int.MaxValue)]
    public int? MaxAttendees { get; set; }

    /// <summary>
    /// Event status
    /// </summary>
    public string? Status { get; set; }
}

/// <summary>
/// DTO for reading event data
/// </summary>
public class EventResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Location { get; set; }
    public int? MaxAttendees { get; set; }
    public int CurrentAttendees { get; set; }
    public int? OrganizerId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// Public event filtering query parameters.
/// </summary>
public class EventFilter
{
    public string? Search { get; set; }
    public string? Location { get; set; }
    public string? Status { get; set; }
    public DateTime? StartFrom { get; set; }
    public DateTime? StartTo { get; set; }
    public int? OrganizerId { get; set; }
}
