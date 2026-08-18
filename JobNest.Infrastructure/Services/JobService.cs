using System.Net;
using JobNest.Application.Common;
using JobNest.Application.DTOs.Requests;
using JobNest.Application.DTOs.Responses;
using JobNest.Application.Interfaces;
using JobNest.Domain.Entities;
using JobNest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobNest.Infrastructure.Services;

public sealed class JobService(JobNestDbContext dbContext) : IJobService
{
    public async Task<List<JobResponse>> GetAllJobsAsync(string? search, string? location, long? candidateUserId, CancellationToken cancellationToken = default)
    {
        var jobs = await dbContext.Jobs.OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
        var candidateSkills = await GetCandidateSkillsAsync(candidateUserId, cancellationToken);

        return jobs
            .Where(job => MatchesFilter(job, search, location))
            .Select(job => BuildJobResponse(job, candidateSkills))
            .ToList();
    }

    public async Task<List<JobResponse>> GetRecommendedJobsForCandidateAsync(long candidateUserId, CancellationToken cancellationToken = default)
    {
        var candidateSkills = await GetCandidateSkillsAsync(candidateUserId, cancellationToken);
        if (candidateSkills.Count == 0)
        {
            return [];
        }

        var jobs = await dbContext.Jobs.OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
        return jobs
            .Select(job => BuildJobResponse(job, candidateSkills))
            .Where(response => response.MatchedSkills.Count > 0)
            .OrderByDescending(response => response.MatchScore)
            .ToList();
    }

    public async Task<JobResponse> CreateJobAsync(long recruiterId, JobPostRequest request, CancellationToken cancellationToken = default)
    {
        var job = new Job
        {
            RecruiterId = recruiterId,
            Title = request.Title.Trim(),
            Company = request.Company.Trim(),
            Location = request.Location.Trim(),
            Salary = string.IsNullOrWhiteSpace(request.Salary) ? "Best in Industry" : request.Salary.Trim(),
            ExpLevel = string.IsNullOrWhiteSpace(request.ExpLevel) ? "0-2" : request.ExpLevel.Trim(),
            AptitudeCutoff = request.AptitudeCutoff ?? 70,
            Skills = request.Skills.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            Deadline = request.Deadline?.Trim() ?? string.Empty,
            CreatedAt = DateTime.UtcNow
        };

        dbContext.Jobs.Add(job);
        await dbContext.SaveChangesAsync(cancellationToken);

        return BuildJobResponse(job, []);
    }

    public async Task<List<JobResponse>> GetJobsByRecruiterAsync(long recruiterId, CancellationToken cancellationToken = default)
    {
        return await dbContext.Jobs
            .Where(x => x.RecruiterId == recruiterId)
            .OrderByDescending(x => x.CreatedAt)
            .Select(job => BuildJobResponse(job, []))
            .ToListAsync(cancellationToken);
    }

    public async Task<JobResponse> GetJobByIdAsync(long id, long? candidateUserId, CancellationToken cancellationToken = default)
    {
        var job = await dbContext.Jobs.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                  ?? throw new AppException(HttpStatusCode.NotFound, $"Job not found with ID: {id}");

        var candidateSkills = await GetCandidateSkillsAsync(candidateUserId, cancellationToken);
        return BuildJobResponse(job, candidateSkills);
    }

    private async Task<List<string>> GetCandidateSkillsAsync(long? candidateUserId, CancellationToken cancellationToken)
    {
        if (candidateUserId is null)
        {
            return [];
        }

        var profile = await dbContext.CandidateProfiles.FirstOrDefaultAsync(x => x.UserId == candidateUserId.Value, cancellationToken);
        if (profile is null || string.IsNullOrWhiteSpace(profile.TechStack))
        {
            return [];
        }

        return profile.TechStack.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
    }

    private static JobResponse BuildJobResponse(Job job, List<string> candidateSkills)
    {
        var skillList = string.IsNullOrWhiteSpace(job.Skills)
            ? []
            : job.Skills.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

        var matched = new List<string>();
        var missing = new List<string>();

        foreach (var required in skillList)
        {
            if (candidateSkills.Any(candidate => SkillMatched(required, candidate)))
            {
                matched.Add(required);
            }
            else
            {
                missing.Add(required);
            }
        }

        int? matchScore = null;
        if (skillList.Count > 0 && matched.Count > 0)
        {
            var ratio = (double)matched.Count / skillList.Count;
            matchScore = (int)Math.Round(55 + (ratio * 43));
            if (matchScore > 98)
            {
                matchScore = 98;
            }
        }

        return new JobResponse
        {
            Id = job.Id,
            RecruiterId = job.RecruiterId,
            Title = job.Title,
            Company = job.Company,
            Location = job.Location,
            Salary = job.Salary,
            ExpLevel = job.ExpLevel,
            AptitudeCutoff = job.AptitudeCutoff,
            Skills = job.Skills,
            SkillList = skillList,
            Description = job.Description,
            Deadline = job.Deadline,
            CreatedAt = job.CreatedAt,
            MatchScore = matchScore,
            MatchedSkills = matched,
            MissingSkills = missing
        };
    }

    private static string NormalizeSkill(string skill)
    {
        var lower = skill.ToLowerInvariant();
        if (lower.EndsWith(".js", StringComparison.Ordinal))
        {
            lower = lower[..^3];
        }

        return new string(lower.Where(c => char.IsLetterOrDigit(c) || c is '+' or '#').ToArray()).Trim();
    }

    private static bool SkillMatched(string required, string candidate)
    {
        var requiredNormalized = NormalizeSkill(required);
        var candidateNormalized = NormalizeSkill(candidate);

        return requiredNormalized == candidateNormalized
               || requiredNormalized.Contains(candidateNormalized, StringComparison.Ordinal)
               || candidateNormalized.Contains(requiredNormalized, StringComparison.Ordinal);
    }

    private static bool MatchesFilter(Job job, string? search, string? location)
    {
        if (!string.IsNullOrWhiteSpace(search))
        {
            var value = search.Trim();
            var matchTitle = job.Title.Contains(value, StringComparison.OrdinalIgnoreCase);
            var matchCompany = job.Company.Contains(value, StringComparison.OrdinalIgnoreCase);
            var matchSkills = !string.IsNullOrWhiteSpace(job.Skills) && job.Skills.Contains(value, StringComparison.OrdinalIgnoreCase);
            if (!matchTitle && !matchCompany && !matchSkills)
            {
                return false;
            }
        }

        if (!string.IsNullOrWhiteSpace(location))
        {
            var value = location.Trim();
            if (string.IsNullOrWhiteSpace(job.Location) || !job.Location.Contains(value, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        return true;
    }
}
