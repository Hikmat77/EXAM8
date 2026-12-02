using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Auth;

public class AuthRequest
{
    [Required, EmailAddress, StringLength(150)]
    public string Username { get; set; } = string.Empty;

    [Required, StringLength(128, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}
