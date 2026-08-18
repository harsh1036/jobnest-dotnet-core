using System.Net;
using JobNest.Application.Common;
using JobNest.Application.DTOs.Requests;
using JobNest.Application.DTOs.Responses;
using JobNest.Application.Interfaces;
using JobNest.Domain.Entities;
using JobNest.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace JobNest.Infrastructure.Services;

public sealed class AuthService(JobNestDbContext dbContext, ITokenService tokenService) : IAuthService
{
    private readonly PasswordHasher<User> _passwordHasher = new();

    public async Task<AuthResponse> SignupAsync(SignupRequest request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await dbContext.Users.AnyAsync(x => x.Email == email, cancellationToken))
        {
            throw new AppException(HttpStatusCode.Conflict, "Email is already registered");
        }

        var user = new User
        {
            Name = request.Name.Trim(),
            Email = email,
            Role = request.Role,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);

        return BuildResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Email == email, cancellationToken)
                   ?? throw new AppException(HttpStatusCode.Unauthorized, "Invalid email or password");

        var verify = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verify == PasswordVerificationResult.Failed)
        {
            throw new AppException(HttpStatusCode.Unauthorized, "Invalid email or password");
        }

        return BuildResponse(user);
    }

    private AuthResponse BuildResponse(User user)
    {
        return new AuthResponse
        {
            Token = tokenService.GenerateToken(user),
            User = new AuthUserResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            }
        };
    }
}
