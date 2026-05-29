using FluentValidation;
using OfficeSpace.Application.Features.Resources;

namespace OfficeSpace.Application.Features.Resources.Validators;

public class CreateResourceCommandValidator : AbstractValidator<CreateResourceCommand>
{
    public CreateResourceCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.OfficeId).NotEmpty();
        RuleFor(x => x.Request.Type).IsInEnum();
    }
}

public class UpdateResourceCommandValidator : AbstractValidator<UpdateResourceCommand>
{
    public UpdateResourceCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.OfficeId).NotEmpty();
        RuleFor(x => x.Request.Type).IsInEnum();
    }
}
