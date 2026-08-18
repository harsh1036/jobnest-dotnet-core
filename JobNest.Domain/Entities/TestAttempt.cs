namespace JobNest.Domain.Entities;

public class TestAttempt
{
    public long Id { get; set; }
    public long TestId { get; set; }
    public long UserId { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SubmittedAt { get; set; }
    public int? TotalScore { get; set; }
    public int MaxScore { get; set; }
    public string Status { get; set; } = "IN_PROGRESS";

    public AptitudeTest Test { get; set; } = null!;
    public User User { get; set; } = null!;
    public ICollection<AttemptAnswer> Answers { get; set; } = new List<AttemptAnswer>();
}
