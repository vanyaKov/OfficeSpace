using MediatR;
using Microsoft.EntityFrameworkCore;
using OfficeSpace.Application.Common.Exceptions;
using OfficeSpace.Application.Common.Interfaces;
using OfficeSpace.Application.Common.Services;
using OfficeSpace.Application.DTOs;
using OfficeSpace.Domain.Entities;

namespace OfficeSpace.Application.Features.Auth;

public record RefreshTokenCommand(RefreshTokenRequest Request) : IRequest<AuthResponse>;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    private readonly IApplicationDbContext _db;
    private readonly IJwtTokenService _jwt;
    private readonly IDateTimeProvider _clock;
    private readonly AuthTokenIssuer _tokenIssuer;

    public RefreshTokenCommandHandler(
        IApplicationDbContext db,
        IJwtTokenService jwt,
        IDateTimeProvider clock,
        AuthTokenIssuer tokenIssuer)
    {
        _db = db;
        _jwt = jwt;
        _clock = clock;
        _tokenIssuer = tokenIssuer;
    }

    public async Task<AuthResponse> Handle(RefreshTokenCommand command, CancellationToken cancellationToken)
    {
        var hash = _jwt.HashRefreshToken(command.Request.RefreshToken);
        var stored = await _db.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == hash, cancellationToken)
            ?? throw new UnauthorizedAppException("Invalid refresh token.");

        if (!stored.IsActive)
            throw new UnauthorizedAppException("Refresh token expired or revoked.");

        stored.RevokedAt = _clock.UtcNow;
        var response = await _tokenIssuer.IssueForUserAsync(stored.User, cancellationToken);
        stored.ReplacedByTokenHash = _jwt.HashRefreshToken(response.RefreshToken);

        await _db.SaveChangesAsync(cancellationToken);
        return response;
    }
}
