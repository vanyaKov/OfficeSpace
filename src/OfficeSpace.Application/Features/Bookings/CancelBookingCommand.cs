using MediatR;
using Microsoft.EntityFrameworkCore;
using OfficeSpace.Application.Common.Exceptions;
using OfficeSpace.Application.Common.Interfaces;
using OfficeSpace.Domain.Enums;

namespace OfficeSpace.Application.Features.Bookings;

public record CancelBookingCommand(Guid BookingId) : IRequest<Unit>;

public class CancelBookingCommandHandler : IRequestHandler<CancelBookingCommand, Unit>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _clock;

    public CancelBookingCommandHandler(
        IApplicationDbContext db,
        ICurrentUserService currentUser,
        IDateTimeProvider clock)
    {
        _db = db;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task<Unit> Handle(CancelBookingCommand command, CancellationToken cancellationToken)
    {
        var booking = await _db.Bookings
            .FirstOrDefaultAsync(b => b.Id == command.BookingId, cancellationToken)
            ?? throw new NotFoundException("Booking not found.");

        if (booking.IsCancelled)
            throw new ConflictException("Booking is already cancelled.");

        var isAdmin = _currentUser.IsInRole(RoleName.Admin);
        if (!isAdmin && booking.UserId != _currentUser.UserId)
            throw new ForbiddenException();

        booking.CancelledAt = _clock.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
