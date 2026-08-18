using System.ComponentModel.DataAnnotations;

namespace JobNest.Application.DTOs.Requests;

public sealed class SubmitAttemptRequest
{
    [Required]
    public List<AttemptAnswerRequest> Answers { get; set; } = new();
}

public sealed class AttemptAnswerRequest
{
    public long QuestionId { get; set; }
    public long? SelectedOptionId { get; set; }
}
