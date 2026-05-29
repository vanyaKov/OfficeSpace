using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OfficeSpace.Application.Common.Interfaces;
using OfficeSpace.Application.DTOs;

namespace OfficeSpace.Application.Features.Bookings;

public record GetAllBookingsQuery(bool ActiveOnly = true) : IRequest<IReadOnlyList<BookingDto>>;

public class GetAllBookingsQueryHandler : IRequestHandler<GetAllBookingsQuery, IReadOnlyList<BookingDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public GetAllBookingsQueryHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<BookingDto>> Handle(GetAllBookingsQuery query, CancellationToken cancellationToken)
    {
        var q = _db.Bookings.AsNoTracking();
        if (query.ActiveOnly)
            q = q.Where(b => b.CancelledAt == null && b.EndUtc >= DateTime.UtcNow);

        return await q
            .Include(b => b.User)
            .Include(b => b.Resource)
            .OrderBy(b => b.StartUtc)
            .ProjectTo<BookingDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}
