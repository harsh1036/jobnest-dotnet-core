namespace JobNest.Domain.Entities;

public class Job
{
    public long Id { get; set; }
    public long? RecruiterId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string? Salary { get; set; }
    public string? ExpLevel { get; set; }
    public int AptitudeCutoff { get; set; } = 70;
    public string Skills { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Deadline { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
