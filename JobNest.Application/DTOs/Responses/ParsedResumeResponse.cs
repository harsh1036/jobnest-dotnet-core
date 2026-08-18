namespace JobNest.Application.DTOs.Responses;

public sealed class ParsedResumeResponse
{
    public long ResumeId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Headline { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public List<string> Skills { get; set; } = new();
    public List<string> Experience { get; set; } = new();
    public List<string> Education { get; set; } = new();
    public int AtsScore { get; set; }
    public DateTime UploadedAt { get; set; }
}
