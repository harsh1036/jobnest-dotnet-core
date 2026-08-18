namespace JobNest.Domain.Entities;

public class Resume
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string ParsedJson { get; set; } = "{}";
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}
