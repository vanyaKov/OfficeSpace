using FluentValidation;
using OfficeSpace.Application.Features.Users;
using OfficeSpace.Domain.Enums;

namespace OfficeSpace.Application.Features.Users.Validators;

public class UpdateUserRoleCommandValidator : AbstractValidator<UpdateUserRoleCommand>
{
    public UpdateUserRoleCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.RoleName)
            .Must(r => r == RoleName.User || r == RoleName.Admin)
            .WithMessage("Role must be User or Admin.");
    }
}
