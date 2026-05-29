using FluentValidation;
using OfficeSpace.Application.Features.Bookings;

namespace OfficeSpace.Application.Features.Bookings.Validators;

public class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingCommandValidator()
    {
        RuleFor(x => x.Request.ResourceId).NotEmpty();
        RuleFor(x => x.Request)
            .Must(r => r.EndUtc > r.StartUtc)
            .WithMessage("End time must be after start time.");
        RuleFor(x => x.Request.StartUtc)
            .GreaterThanOrEqualTo(_ => DateTime.UtcNow.AddMinutes(-5))
            .WithMessage("Cannot book in the past.");
        RuleFor(x => x.Request)
            .Must(r => (r.EndUtc - r.StartUtc).TotalHours <= 12)
            .WithMessage("Booking cannot exceed 12 hours.");
    }
}
