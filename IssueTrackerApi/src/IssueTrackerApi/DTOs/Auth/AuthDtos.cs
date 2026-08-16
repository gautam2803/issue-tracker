using System.ComponentModel.DataAnnotations;
using IssueTrackerApi.Models.Enums;

namespace IssueTrackerApi.DTOs.Auth;

public class RegisterDto
{
    [Required, MinLength(3), MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;

    // Optional — defaults to Reporter if omitted. In a real production system
    // you would NOT let a client pick Admin here; only allow role elevation
    // via an existing Admin's endpoint. Kept simple for a portfolio project.
    public UserRole Role { get; set; } = UserRole.Reporter;
}

public class LoginDto
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
