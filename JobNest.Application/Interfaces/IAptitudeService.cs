using JobNest.Application.DTOs.Requests;
using JobNest.Application.DTOs.Responses;

namespace JobNest.Application.Interfaces;

public interface IAptitudeService
{
    Task<List<AptitudeTestResponse>> GetActiveTestsAsync(CancellationToken cancellationToken = default);
    Task<AptitudeTestResponse> GetTestAsync(long testId, CancellationToken cancellationToken = default);
    Task<TestAttemptResponse> StartAttemptAsync(long testId, long userId, CancellationToken cancellationToken = default);
    Task<TestAttemptResponse> SubmitAttemptAsync(long attemptId, long userId, SubmitAttemptRequest request, CancellationToken cancellationToken = default);
}
