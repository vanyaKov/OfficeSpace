using AutoMapper;
using OfficeSpace.Application.DTOs;
using OfficeSpace.Domain.Entities;

namespace OfficeSpace.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>()
            .ConstructUsing(s => new UserDto(
                s.Id,
                s.Email,
                s.FullName,
                s.UserRoles.Select(ur => ur.Role.Name).ToList()));

        CreateMap<Office, OfficeDto>()
            .ConstructUsing(o => new OfficeDto(o.Id, o.Name, o.Address, o.Floor));

        CreateMap<Resource, ResourceDto>()
            .ConstructUsing(r => new ResourceDto(
                r.Id,
                r.Name,
                r.Description,
                r.Type,
                r.IsActive,
                r.OfficeId,
                r.Office.Name));

        CreateMap<Booking, BookingDto>()
            .ConstructUsing(b => new BookingDto(
                b.Id,
                b.UserId,
                b.User.FullName,
                b.ResourceId,
                b.Resource.Name,
                b.Resource.Type.ToString(),
                b.StartUtc,
                b.EndUtc,
                b.Notes,
                b.IsCancelled));
    }
}
