using MediatR;
using Microsoft.EntityFrameworkCore;
using OfficeSpace.Application.Common.Exceptions;
using OfficeSpace.Application.Common.Interfaces;
using OfficeSpace.Application.DTOs;
using OfficeSpace.Domain.Entities;
using OfficeSpace.Domain.Enums;

namespace OfficeSpace.Application.Features.Users;

public record UpdateUserRoleCommand(Guid UserId, string RoleName) : IRequest<UserDto>;

public class UpdateUserRoleCommandHandler : IRequestHandler<UpdateUserRoleCommand, UserDto>
{
    private readonly IApplicationDbContext _db;

    public UpdateUserRoleCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task<UserDto> Handle(UpdateUserRoleCommand command, CancellationToken cancellationToken)
    {
        if (command.RoleName is not (RoleName.User or RoleName.Admin))
            throw new AppException("Invalid role name.");

        var user = await _db.Users
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.Id == command.UserId, cancellationToken)
            ?? throw new NotFoundException("User not found.");

        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name == command.RoleName, cancellationToken)
            ?? throw new NotFoundException("Role not found.");

        _db.UserRoles.RemoveRange(user.UserRoles);
        _db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });

        await _db.SaveChangesAsync(cancellationToken);

        return new UserDto(user.Id, user.Email, user.FullName, new[] { command.RoleName });
    }
}
