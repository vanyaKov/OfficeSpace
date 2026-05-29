using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OfficeSpace.Application.Common.Interfaces;
using OfficeSpace.Application.DTOs;
using OfficeSpace.Domain.Entities;

namespace OfficeSpace.Application.Common.Services;

public class AuthTokenIssuer
{
    private readonly IApplicationDbContext _db;
    private readonly IJwtTokenService _jwt;
    private readonly IDateTimeProvider _clock;
    private readonly IMapper _mapper;

    public AuthTokenIssuer(
        IApplicationDbContext db,
        IJwtTokenService jwt,
        IDateTimeProvider clock,
        IMapper mapper)
    {
        _db = db;
        _jwt = jwt;
        _clock = clock;
        _mapper = mapper;
    }

    public async Task<AuthResponse> IssueForUserAsync(User user, CancellationToken cancellationToken)
    {
        var loaded = await _db.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstAsync(u => u.Id == user.Id, cancellationToken);

        var roles = loaded.UserRoles.Select(ur => ur.Role.Name).ToList();
        var refreshPlain = _jwt.GenerateRefreshToken();

        _db.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = _jwt.HashRefreshToken(refreshPlain),
            CreatedAt = _clock.UtcNow,
            ExpiresAt = _clock.UtcNow.AddDays(7)
        });

        return new AuthResponse(
            _jwt.GenerateAccessToken(loaded, roles),
            refreshPlain,
            _clock.UtcNow.AddMinutes(30),
            _mapper.Map<UserDto>(loaded));
    }
}
