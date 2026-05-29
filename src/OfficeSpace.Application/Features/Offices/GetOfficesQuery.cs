using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OfficeSpace.Application.Common.Interfaces;
using OfficeSpace.Application.DTOs;

namespace OfficeSpace.Application.Features.Offices;

public record GetOfficesQuery : IRequest<IReadOnlyList<OfficeDto>>;

public class GetOfficesQueryHandler : IRequestHandler<GetOfficesQuery, IReadOnlyList<OfficeDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public GetOfficesQueryHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<OfficeDto>> Handle(GetOfficesQuery query, CancellationToken cancellationToken) =>
        await _db.Offices.AsNoTracking()
            .OrderBy(o => o.Name)
            .ProjectTo<OfficeDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
}
