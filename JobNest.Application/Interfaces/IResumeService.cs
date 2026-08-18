using JobNest.Application.DTOs.Responses;

namespace JobNest.Application.Interfaces;

public interface IResumeService
{
    Task<ParsedResumeResponse> UploadAndParseResumeAsync(long userId, IFormFile file, CancellationToken cancellationToken = default);
    Task<ParsedResumeResponse> GetLatestResumeAsync(long userId, CancellationToken cancellationToken = default);
}
