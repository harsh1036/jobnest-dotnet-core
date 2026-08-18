namespace JobNest.Domain.Entities;

public class AttemptAnswer
{
    public long Id { get; set; }
    public long AttemptId { get; set; }
    public long QuestionId { get; set; }
    public long? SelectedOptionId { get; set; }
    public bool IsCorrect { get; set; }
    public int ScoreAwarded { get; set; }

    public TestAttempt Attempt { get; set; } = null!;
    public AptitudeQuestion Question { get; set; } = null!;
    public AptitudeOption? SelectedOption { get; set; }
}
