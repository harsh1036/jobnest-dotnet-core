namespace JobNest.Domain.Entities;

public class AptitudeTest
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationMinutes { get; set; } = 30;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<AptitudeQuestion> Questions { get; set; } = new List<AptitudeQuestion>();
}
