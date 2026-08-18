namespace JobNest.Application.DTOs.Responses;

public sealed class TestAttemptResponse
{
    public long AttemptId { get; set; }
    public long TestId { get; set; }
    public long UserId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public int? TotalScore { get; set; }
    public int MaxScore { get; set; }
    public string Status { get; set; } = string.Empty;
}
