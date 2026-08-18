namespace JobNest.Application.DTOs.Responses;

public sealed class JobResponse
{
    public long Id { get; set; }
    public long? RecruiterId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string? Salary { get; set; }
    public string? ExpLevel { get; set; }
    public int AptitudeCutoff { get; set; }
    public string Skills { get; set; } = string.Empty;
    public List<string> SkillList { get; set; } = new();
    public string? Description { get; set; }
    public string? Deadline { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? MatchScore { get; set; }
    public List<string> MatchedSkills { get; set; } = new();
    public List<string> MissingSkills { get; set; } = new();
}
