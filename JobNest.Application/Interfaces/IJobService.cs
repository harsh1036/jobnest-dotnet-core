using JobNest.Application.DTOs.Requests;
using JobNest.Application.DTOs.Responses;

namespace JobNest.Application.Interfaces;

public interface IJobService
{
    Task<List<JobResponse>> GetAllJobsAsync(string? search, string? location, long? candidateUserId, CancellationToken cancellationToken = default);
    Task<List<JobResponse>> GetRecommendedJobsForCandidateAsync(long candidateUserId, CancellationToken cancellationToken = default);
    Task<JobResponse> CreateJobAsync(long recruiterId, JobPostRequest request, CancellationToken cancellationToken = default);
    Task<List<JobResponse>> GetJobsByRecruiterAsync(long recruiterId, CancellationToken cancellationToken = default);
    Task<JobResponse> GetJobByIdAsync(long id, long? candidateUserId, CancellationToken cancellationToken = default);
}
