using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OfficeSpace.Application.Common.Exceptions;
using OfficeSpace.Application.Common.Interfaces;
using OfficeSpace.Application.DTOs;

namespace OfficeSpace.Application.Features.Offices;

public record UpdateOfficeCommand(Guid Id, UpdateOfficeRequest Request) : IRequest<OfficeDto>;

public class UpdateOfficeCommandHandler : IRequestHandler<UpdateOfficeCommand, OfficeDto>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public UpdateOfficeCommandHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<OfficeDto> Handle(UpdateOfficeCommand command, CancellationToken cancellationToken)
    {
        var office = await _db.Offices.FirstOrDefaultAsync(o => o.Id == command.Id, cancellationToken)
            ?? throw new NotFoundException("Office not found.");

        var req = command.Request;
        office.Name = req.Name.Trim();
        office.Address = req.Address.Trim();
        office.Floor = req.Floor;

        await _db.SaveChangesAsync(cancellationToken);

        return _mapper.Map<OfficeDto>(office);
    }
}
