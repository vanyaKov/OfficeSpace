using MediatR;
using Microsoft.EntityFrameworkCore;
using OfficeSpace.Application.Common.Exceptions;
using OfficeSpace.Application.Common.Interfaces;

namespace OfficeSpace.Application.Features.Resources;

public record DeleteResourceCommand(Guid Id) : IRequest<Unit>;

public class DeleteResourceCommandHandler : IRequestHandler<DeleteResourceCommand, Unit>
{
    private readonly IApplicationDbContext _db;

    public DeleteResourceCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task<Unit> Handle(DeleteResourceCommand command, CancellationToken cancellationToken)
    {
        var resource = await _db.Resources.FirstOrDefaultAsync(r => r.Id == command.Id, cancellationToken)
            ?? throw new NotFoundException("Resource not found.");

        var hasFutureBookings = await _db.Bookings.AnyAsync(
            b => b.ResourceId == command.Id && b.CancelledAt == null && b.EndUtc > DateTime.UtcNow,
            cancellationToken);

        if (hasFutureBookings)
            throw new ConflictException("Cannot delete resource with active future bookings.");

        _db.Resources.Remove(resource);
        await _db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
