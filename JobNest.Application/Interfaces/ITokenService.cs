using JobNest.Domain.Entities;

namespace JobNest.Application.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}
