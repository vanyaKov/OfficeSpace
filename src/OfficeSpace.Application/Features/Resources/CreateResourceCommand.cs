using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OfficeSpace.Application.Common.Exceptions;
using OfficeSpace.Application.Common.Interfaces;
using OfficeSpace.Application.DTOs;
using OfficeSpace.Domain.Entities;

namespace OfficeSpace.Application.Features.Resources;

public record CreateResourceCommand(CreateResourceRequest Request) : IRequest<ResourceDto>;

public class CreateResourceCommandHandler : IRequestHandler<CreateResourceCommand, ResourceDto>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public CreateResourceCommandHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<ResourceDto> Handle(CreateResourceCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;
        if (!await _db.Offices.AnyAsync(o => o.Id == req.OfficeId, cancellationToken))
            throw new NotFoundException("Office not found.");

        var resource = new Resource
        {
            Id = Guid.NewGuid(),
            Name = req.Name.Trim(),
            Description = req.Description,
            Type = req.Type,
            OfficeId = req.OfficeId,
            IsActive = req.IsActive
        };

        _db.Resources.Add(resource);
        await _db.SaveChangesAsync(cancellationToken);

        var created = await _db.Resources.AsNoTracking()
            .Include(r => r.Office)
            .FirstAsync(r => r.Id == resource.Id, cancellationToken);

        return _mapper.Map<ResourceDto>(created);
    }
}
