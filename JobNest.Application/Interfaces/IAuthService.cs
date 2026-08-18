using JobNest.Application.DTOs.Requests;
using JobNest.Application.DTOs.Responses;

namespace JobNest.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> SignupAsync(SignupRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
