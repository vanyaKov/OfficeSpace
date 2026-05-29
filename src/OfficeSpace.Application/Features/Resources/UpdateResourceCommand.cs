using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OfficeSpace.Application.Common.Exceptions;
using OfficeSpace.Application.Common.Interfaces;
using OfficeSpace.Application.DTOs;

namespace OfficeSpace.Application.Features.Resources;

public record UpdateResourceCommand(Guid Id, UpdateResourceRequest Request) : IRequest<ResourceDto>;

public class UpdateResourceCommandHandler : IRequestHandler<UpdateResourceCommand, ResourceDto>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public UpdateResourceCommandHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<ResourceDto> Handle(UpdateResourceCommand command, CancellationToken cancellationToken)
    {
        var resource = await _db.Resources.FirstOrDefaultAsync(r => r.Id == command.Id, cancellationToken)
            ?? throw new NotFoundException("Resource not found.");

        if (!await _db.Offices.AnyAsync(o => o.Id == command.Request.OfficeId, cancellationToken))
            throw new NotFoundException("Office not found.");

        var req = command.Request;
        resource.Name = req.Name.Trim();
        resource.Description = req.Description;
        resource.Type = req.Type;
        resource.OfficeId = req.OfficeId;
        resource.IsActive = req.IsActive;

        await _db.SaveChangesAsync(cancellationToken);

        var updated = await _db.Resources.AsNoTracking()
            .Include(r => r.Office)
            .FirstAsync(r => r.Id == resource.Id, cancellationToken);

        return _mapper.Map<ResourceDto>(updated);
    }
}
