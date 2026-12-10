using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Auth;

public class SendEmailRequest
{
    [Required, EmailAddress, StringLength(254)]
    public string To { get; set; } = string.Empty;

    [Required, StringLength(200, MinimumLength = 1)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Body { get; set; } = string.Empty;
}