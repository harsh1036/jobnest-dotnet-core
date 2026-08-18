using System.ComponentModel.DataAnnotations;
using JobNest.Domain.Enums;

namespace JobNest.Application.DTOs.Requests;

public sealed class SignupRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public Role Role { get; set; }
}
