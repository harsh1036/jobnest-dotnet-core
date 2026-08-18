using JobNest.Domain.Enums;

namespace JobNest.Application.DTOs.Responses;

public sealed class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public AuthUserResponse User { get; set; } = new();
}

public sealed class AuthUserResponse
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Role Role { get; set; }
}
