namespace JobNest.Domain.Entities;

public class AptitudeQuestion
{
    public long Id { get; set; }
    public long TestId { get; set; }
    public string Section { get; set; } = "GENERAL";
    public string Text { get; set; } = string.Empty;
    public int Points { get; set; } = 1;

    public AptitudeTest Test { get; set; } = null!;
    public ICollection<AptitudeOption> Options { get; set; } = new List<AptitudeOption>();
}
