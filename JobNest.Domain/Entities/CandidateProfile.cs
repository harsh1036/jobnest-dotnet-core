namespace JobNest.Domain.Entities;

public class CandidateProfile
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string? Headline { get; set; }
    public string? Location { get; set; }
    public string? Bio { get; set; }
    public string? TechStack { get; set; }
    public string? ExperienceLevel { get; set; }
    public string? GithubUrl { get; set; }
    public string? LinkedinUrl { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? ResumeFileName { get; set; }
    public bool ProfileCompleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}
