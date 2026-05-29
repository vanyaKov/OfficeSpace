using OfficeSpace.Domain.Entities;

namespace OfficeSpace.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string GenerateAccessToken(User user, IEnumerable<string> roles);
    string GenerateRefreshToken();
    string HashRefreshToken(string token);
}
