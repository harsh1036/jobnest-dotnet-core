namespace JobNest.Application.DTOs.Requests;

public sealed class ProfileUpdateRequest
{
    public string? Headline { get; set; }
    public string? Location { get; set; }
    public string? Bio { get; set; }
    public List<string>? TechStack { get; set; }
    public string? ExperienceLevel { get; set; }
    public string? GithubUrl { get; set; }
    public string? LinkedinUrl { get; set; }
}
