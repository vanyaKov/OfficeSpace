using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OfficeSpace.Application.Common.Exceptions;
using OfficeSpace.Application.Common.Interfaces;
using OfficeSpace.Application.DTOs;
using OfficeSpace.Domain.Entities;

namespace OfficeSpace.Application.Features.Bookings;

public record CreateBookingCommand(CreateBookingRequest Request) : IRequest<BookingDto>;

public class CreateBookingCommandHandler : IRequestHandler<CreateBookingCommand, BookingDto>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IBookingConflictChecker _conflicts;
    private readonly IDateTimeProvider _clock;
    private readonly IMapper _mapper;

    public CreateBookingCommandHandler(
        IApplicationDbContext db,
        ICurrentUserService currentUser,
        IBookingConflictChecker conflicts,
        IDateTimeProvider clock,
        IMapper mapper)
    {
        _db = db;
        _currentUser = currentUser;
        _conflicts = conflicts;
        _clock = clock;
        _mapper = mapper;
    }

    public async Task<BookingDto> Handle(CreateBookingCommand command, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId
            ?? throw new UnauthorizedAppException();

        var req = command.Request;
        var resource = await _db.Resources
            .FirstOrDefaultAsync(r => r.Id == req.ResourceId && r.IsActive, cancellationToken)
            ?? throw new NotFoundException("Resource not found or inactive.");

        if (await _conflicts.HasConflictAsync(req.ResourceId, req.StartUtc, req.EndUtc, cancellationToken: cancellationToken))
            throw new ConflictException("Resource is already booked for the selected time.");

        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ResourceId = req.ResourceId,
            StartUtc = req.StartUtc,
            EndUtc = req.EndUtc,
            Notes = req.Notes,
            CreatedAt = _clock.UtcNow
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync(cancellationToken);

        var created = await _db.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Include(b => b.Resource)
            .FirstAsync(b => b.Id == booking.Id, cancellationToken);

        return _mapper.Map<BookingDto>(created);
    }
}
