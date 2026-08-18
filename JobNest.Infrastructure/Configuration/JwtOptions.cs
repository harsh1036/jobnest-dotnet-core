namespace JobNest.Infrastructure.Configuration;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Issuer { get; set; } = "JobNest";
    public string Audience { get; set; } = "JobNest.Client";
    public string Secret { get; set; } = "dev-secret-change-me-dev-secret-change-me";
    public int ExpirationSeconds { get; set; } = 86400;
}
