using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OfficeSpace.Application.Common.Interfaces;
using OfficeSpace.Application.DTOs;
using OfficeSpace.Domain.Entities;

namespace OfficeSpace.Application.Features.Offices;

public record CreateOfficeCommand(CreateOfficeRequest Request) : IRequest<OfficeDto>;

public class CreateOfficeCommandHandler : IRequestHandler<CreateOfficeCommand, OfficeDto>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public CreateOfficeCommandHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<OfficeDto> Handle(CreateOfficeCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;
        var office = new Office
        {
            Id = Guid.NewGuid(),
            Name = req.Name.Trim(),
            Address = req.Address.Trim(),
            Floor = req.Floor
        };

        _db.Offices.Add(office);
        await _db.SaveChangesAsync(cancellationToken);

        var created = await _db.Offices.AsNoTracking()
            .FirstAsync(o => o.Id == office.Id, cancellationToken);

        return _mapper.Map<OfficeDto>(created);
    }
}
