namespace JobNest.Application.DTOs.Responses;

public sealed class CandidateProfileResponse
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Headline { get; set; }
    public string? Location { get; set; }
    public string? Bio { get; set; }
    public List<string> TechStack { get; set; } = new();
    public string? ExperienceLevel { get; set; }
    public string? GithubUrl { get; set; }
    public string? LinkedinUrl { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? ResumeFileName { get; set; }
    public bool ProfileCompleted { get; set; }
    public int CompletionPercentage { get; set; }
}
