using System.ComponentModel.DataAnnotations;

namespace EventManagementAPI.DTOs;

/// <summary>
/// Request body for user registration.
/// </summary>
public class RegisterRequest
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;

    [StringLength(50)]
    [RegularExpression("^(Admin|Organizer|Attendee)$", ErrorMessage = "Role must be Admin, Organizer, or Attendee")]
    public string? Role { get; set; }
}

/// <summary>
/// Request body for user login.
/// </summary>
public class LoginRequest
{
    [Required]
    [StringLength(255, MinimumLength = 3)]
    public string Identifier { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Authentication response payload.
/// </summary>
public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
