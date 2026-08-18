using System.ComponentModel.DataAnnotations;

namespace JobNest.Application.DTOs.Requests;

public sealed class JobPostRequest
{
    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Company { get; set; } = string.Empty;

    [Required]
    public string Location { get; set; } = string.Empty;

    public string? Salary { get; set; }
    public string? ExpLevel { get; set; }
    public int? AptitudeCutoff { get; set; }

    [Required]
    public string Skills { get; set; } = string.Empty;

    public string? Description { get; set; }
    public string? Deadline { get; set; }
}
