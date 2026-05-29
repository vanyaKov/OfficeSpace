using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OfficeSpace.Application.Common.Interfaces;
using OfficeSpace.Application.DTOs;

namespace OfficeSpace.Application.Features.Bookings;

public record GetMyBookingsQuery(bool IncludeCancelled = false) : IRequest<IReadOnlyList<BookingDto>>;

public class GetMyBookingsQueryHandler : IRequestHandler<GetMyBookingsQuery, IReadOnlyList<BookingDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IMapper _mapper;

    public GetMyBookingsQueryHandler(IApplicationDbContext db, ICurrentUserService currentUser, IMapper mapper)
    {
        _db = db;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<BookingDto>> Handle(GetMyBookingsQuery query, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId!.Value;

        var q = _db.Bookings
            .AsNoTracking()
            .Where(b => b.UserId == userId);

        if (!query.IncludeCancelled)
            q = q.Where(b => b.CancelledAt == null);

        return await q
            .Include(b => b.User)
            .Include(b => b.Resource)
            .OrderByDescending(b => b.StartUtc)
            .ProjectTo<BookingDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}
