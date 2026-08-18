namespace JobNest.Domain.Entities;

public class AptitudeOption
{
    public long Id { get; set; }
    public long QuestionId { get; set; }
    public string Text { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }

    public AptitudeQuestion Question { get; set; } = null!;
}
