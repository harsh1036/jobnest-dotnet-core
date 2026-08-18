namespace JobNest.Application.DTOs.Responses;

public sealed class AptitudeTestResponse
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsActive { get; set; }
    public List<AptitudeQuestionResponse> Questions { get; set; } = new();
}

public sealed class AptitudeQuestionResponse
{
    public long Id { get; set; }
    public string Section { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public int Points { get; set; }
    public List<AptitudeOptionResponse> Options { get; set; } = new();
}

public sealed class AptitudeOptionResponse
{
    public long Id { get; set; }
    public string Text { get; set; } = string.Empty;
}
