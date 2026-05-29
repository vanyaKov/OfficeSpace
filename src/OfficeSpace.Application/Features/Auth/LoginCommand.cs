using MediatR;
using Microsoft.EntityFrameworkCore;
using OfficeSpace.Application.Common.Exceptions;
using OfficeSpace.Application.Common.Interfaces;
using OfficeSpace.Application.Common.Services;
using OfficeSpace.Application.DTOs;

namespace OfficeSpace.Application.Features.Auth;

public record LoginCommand(LoginRequest Request) : IRequest<AuthResponse>;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly IApplicationDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly AuthTokenIssuer _tokenIssuer;

    public LoginCommandHandler(
        IApplicationDbContext db,
        IPasswordHasher passwordHasher,
        AuthTokenIssuer tokenIssuer)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _tokenIssuer = tokenIssuer;
    }

    public async Task<AuthResponse> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var email = command.Request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken)
            ?? throw new UnauthorizedAppException("Invalid email or password.");

        if (!_passwordHasher.Verify(command.Request.Password, user.PasswordHash))
            throw new UnauthorizedAppException("Invalid email or password.");

        var response = await _tokenIssuer.IssueForUserAsync(user, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        return response;
    }
}
