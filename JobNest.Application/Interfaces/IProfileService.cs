using JobNest.Application.DTOs.Requests;
using JobNest.Application.DTOs.Responses;

namespace JobNest.Application.Interfaces;

public interface IProfileService
{
    Task<CandidateProfileResponse> GetProfileAsync(long userId, CancellationToken cancellationToken = default);
    Task<CandidateProfileResponse> UpdateProfileAsync(long userId, ProfileUpdateRequest request, CancellationToken cancellationToken = default);
    Task<CandidateProfileResponse> UploadProfileImageAsync(long userId, IFormFile file, CancellationToken cancellationToken = default);
    Task<CandidateProfileResponse> UploadResumeAsync(long userId, IFormFile file, CancellationToken cancellationToken = default);
}
