using System.Net;
using JobNest.Application.Common;
using JobNest.Application.DTOs.Requests;
using JobNest.Application.DTOs.Responses;
using JobNest.Application.Interfaces;
using JobNest.Domain.Entities;
using JobNest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobNest.Infrastructure.Services;

public sealed class ProfileService(JobNestDbContext dbContext) : IProfileService
{
    private const long MaxImageSize = 5 * 1024 * 1024;
    private const long MaxResumeSize = 10 * 1024 * 1024;

    public async Task<CandidateProfileResponse> GetProfileAsync(long userId, CancellationToken cancellationToken = default)
    {
        var user = await FindUserAsync(userId, cancellationToken);
        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);
        return BuildResponse(profile, user);
    }

    public async Task<CandidateProfileResponse> UpdateProfileAsync(long userId, ProfileUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var user = await FindUserAsync(userId, cancellationToken);
        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);

        if (request.Headline is not null) profile.Headline = request.Headline.Trim();
        if (request.Location is not null) profile.Location = request.Location.Trim();
        if (request.Bio is not null) profile.Bio = request.Bio.Trim();

        if (request.TechStack is not null)
        {
            profile.TechStack = string.Join(',', request.TechStack.Select(x => x.Trim()).Where(x => !string.IsNullOrWhiteSpace(x)));
        }

        if (request.ExperienceLevel is not null)
        {
            var level = request.ExperienceLevel.Trim().ToUpperInvariant();
            if (!string.IsNullOrWhiteSpace(level) && level is not ("ENTRY" or "MID" or "SENIOR"))
            {
                throw new AppException(HttpStatusCode.BadRequest, "Experience level must be ENTRY, MID, or SENIOR");
            }

            profile.ExperienceLevel = level;
        }

        if (request.GithubUrl is not null)
        {
            profile.GithubUrl = ValidateUrl(request.GithubUrl, "GitHub URL");
        }

        if (request.LinkedinUrl is not null)
        {
            profile.LinkedinUrl = ValidateUrl(request.LinkedinUrl, "LinkedIn URL");
        }

        profile.ProfileCompleted = !string.IsNullOrWhiteSpace(profile.Headline)
                                 && !string.IsNullOrWhiteSpace(profile.TechStack)
                                 && !string.IsNullOrWhiteSpace(profile.ExperienceLevel);
        profile.UpdatedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);
        return BuildResponse(profile, user);
    }

    public async Task<CandidateProfileResponse> UploadProfileImageAsync(long userId, IFormFile file, CancellationToken cancellationToken = default)
    {
        var user = await FindUserAsync(userId, cancellationToken);
        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);

        if (file is null || file.Length == 0)
            throw new AppException(HttpStatusCode.BadRequest, "Image file is required");

        if (file.Length > MaxImageSize)
            throw new AppException(HttpStatusCode.BadRequest, "Image file size must be less than 5 MB");

        if (string.IsNullOrWhiteSpace(file.ContentType) || !file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            throw new AppException(HttpStatusCode.BadRequest, "File must be an image (JPEG, PNG, GIF, or WebP)");

        var fileName = await SaveFileAsync(file, "profiles", userId, cancellationToken);
        profile.ProfileImageUrl = $"/uploads/profiles/{fileName}";
        profile.UpdatedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);
        return BuildResponse(profile, user);
    }

    public async Task<CandidateProfileResponse> UploadResumeAsync(long userId, IFormFile file, CancellationToken cancellationToken = default)
    {
        var user = await FindUserAsync(userId, cancellationToken);
        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);

        if (file is null || file.Length == 0)
            throw new AppException(HttpStatusCode.BadRequest, "Resume file is required");

        if (file.Length > MaxResumeSize)
            throw new AppException(HttpStatusCode.BadRequest, "Resume file size must be less than 10 MB");

        if (string.IsNullOrWhiteSpace(file.FileName) || !file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            throw new AppException(HttpStatusCode.BadRequest, "Resume must be a PDF file");

        await SaveFileAsync(file, "resumes", userId, cancellationToken);
        profile.ResumeFileName = file.FileName;
        profile.UpdatedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);
        return BuildResponse(profile, user);
    }

    private static string ValidateUrl(string url, string label)
    {
        var value = url.Trim();
        if (!string.IsNullOrWhiteSpace(value)
            && !value.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            && !value.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            throw new AppException(HttpStatusCode.BadRequest, $"{label} must start with http:// or https://");
        }

        return value;
    }

    private async Task<User> FindUserAsync(long userId, CancellationToken cancellationToken)
    {
        return await dbContext.Users.FirstOrDefaultAsync(x => x.Id == userId, cancellationToken)
               ?? throw new AppException(HttpStatusCode.NotFound, "User not found");
    }

    private async Task<CandidateProfile> GetOrCreateProfileAsync(long userId, CancellationToken cancellationToken)
    {
        var profile = await dbContext.CandidateProfiles.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
        if (profile is not null)
        {
            return profile;
        }

        profile = new CandidateProfile { UserId = userId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        dbContext.CandidateProfiles.Add(profile);
        await dbContext.SaveChangesAsync(cancellationToken);
        return profile;
    }

    private static async Task<string> SaveFileAsync(IFormFile file, string subFolder, long userId, CancellationToken cancellationToken)
    {
        var directory = Path.Combine("uploads", subFolder);
        Directory.CreateDirectory(directory);

        var extension = Path.GetExtension(file.FileName);
        var fileName = $"user_{userId}_{Guid.NewGuid():N}"[..22] + extension;
        var absolutePath = Path.Combine(directory, fileName);

        await using var stream = File.Create(absolutePath);
        await file.CopyToAsync(stream, cancellationToken);
        return fileName;
    }

    private static CandidateProfileResponse BuildResponse(CandidateProfile profile, User user)
    {
        var skills = string.IsNullOrWhiteSpace(profile.TechStack)
            ? []
            : profile.TechStack.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

        var fields = new[]
        {
            !string.IsNullOrWhiteSpace(profile.Headline),
            !string.IsNullOrWhiteSpace(profile.Location),
            !string.IsNullOrWhiteSpace(profile.Bio),
            !string.IsNullOrWhiteSpace(profile.TechStack),
            !string.IsNullOrWhiteSpace(profile.ExperienceLevel),
            !string.IsNullOrWhiteSpace(profile.GithubUrl),
            !string.IsNullOrWhiteSpace(profile.LinkedinUrl),
            !string.IsNullOrWhiteSpace(profile.ProfileImageUrl),
            !string.IsNullOrWhiteSpace(profile.ResumeFileName)
        };

        var completion = (int)Math.Round((double)fields.Count(x => x) / fields.Length * 100);

        return new CandidateProfileResponse
        {
            Id = profile.Id,
            UserId = profile.UserId,
            Name = user.Name,
            Email = user.Email,
            Headline = profile.Headline,
            Location = profile.Location,
            Bio = profile.Bio,
            TechStack = skills,
            ExperienceLevel = profile.ExperienceLevel,
            GithubUrl = profile.GithubUrl,
            LinkedinUrl = profile.LinkedinUrl,
            ProfileImageUrl = profile.ProfileImageUrl,
            ResumeFileName = profile.ResumeFileName,
            ProfileCompleted = profile.ProfileCompleted,
            CompletionPercentage = completion
        };
    }
}
