using FluentValidation;
using OfficeSpace.Application.DTOs;
using OfficeSpace.Application.Features.Auth;

namespace OfficeSpace.Application.Features.Auth.Validators;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Request.Email).NotEmpty().EmailAddress().MaximumLength(100);
        RuleFor(x => x.Request.FullName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.Password).NotEmpty().MinimumLength(8).MaximumLength(25);
    }
}

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Request.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Request.Password).NotEmpty();
    }
}

public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.Request.RefreshToken).NotEmpty();
    }
}
