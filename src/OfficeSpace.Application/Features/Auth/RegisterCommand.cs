using MediatR;
using Microsoft.EntityFrameworkCore;
using OfficeSpace.Application.Common.Exceptions;
using OfficeSpace.Application.Common.Interfaces;
using OfficeSpace.Application.Common.Services;
using OfficeSpace.Application.DTOs;
using OfficeSpace.Domain.Entities;
using OfficeSpace.Domain.Enums;

namespace OfficeSpace.Application.Features.Auth;

public record RegisterCommand(RegisterRequest Request) : IRequest<AuthResponse>;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponse>
{
    private readonly IApplicationDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IDateTimeProvider _clock;
    private readonly AuthTokenIssuer _tokenIssuer;

    public RegisterCommandHandler(
        IApplicationDbContext db,
        IPasswordHasher passwordHasher,
        IDateTimeProvider clock,
        AuthTokenIssuer tokenIssuer)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _clock = clock;
        _tokenIssuer = tokenIssuer;
    }

    public async Task<AuthResponse> Handle(RegisterCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;
        var email = req.Email.Trim().ToLowerInvariant();

        if (await _db.Users.AnyAsync(u => u.Email == email, cancellationToken))
            throw new ConflictException("User with this email already exists.");

        var userRole = await _db.Roles.FirstOrDefaultAsync(r => r.Name == RoleName.User, cancellationToken)
            ?? throw new AppException("Default role is not configured.", 500);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            FullName = req.FullName.Trim(),
            PasswordHash = _passwordHasher.Hash(req.Password),
            CreatedAt = _clock.UtcNow
        };

        _db.Users.Add(user);
        _db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = userRole.Id });

        await _db.SaveChangesAsync(cancellationToken);

        var response = await _tokenIssuer.IssueForUserAsync(user, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        return response;
    }
}
