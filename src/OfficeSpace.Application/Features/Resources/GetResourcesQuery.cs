using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OfficeSpace.Application.Common.Interfaces;
using OfficeSpace.Application.DTOs;
using OfficeSpace.Domain.Enums;

namespace OfficeSpace.Application.Features.Resources;

public record GetResourcesQuery(ResourceType? Type = null, bool ActiveOnly = true)
    : IRequest<IReadOnlyList<ResourceDto>>;

public class GetResourcesQueryHandler : IRequestHandler<GetResourcesQuery, IReadOnlyList<ResourceDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public GetResourcesQueryHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<ResourceDto>> Handle(GetResourcesQuery query, CancellationToken cancellationToken)
    {
        var q = _db.Resources.AsNoTracking().Include(r => r.Office).AsQueryable();
        if (query.ActiveOnly)
            q = q.Where(r => r.IsActive);
        if (query.Type.HasValue)
            q = q.Where(r => r.Type == query.Type.Value);

        return await q
            .OrderBy(r => r.Name)
            .ProjectTo<ResourceDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}
