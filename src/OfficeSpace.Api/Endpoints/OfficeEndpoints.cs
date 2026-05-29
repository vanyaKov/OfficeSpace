using MediatR;
using Microsoft.AspNetCore.Authorization;
using OfficeSpace.Application.DTOs;
using OfficeSpace.Application.Features.Offices;
using OfficeSpace.Domain.Enums;

namespace OfficeSpace.Api.Endpoints;

public static class OfficeEndpoints
{
    public static RouteGroupBuilder MapOfficeEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/offices").WithTags("Offices").RequireAuthorization();

        group.MapGet("/", async (IMediator mediator, CancellationToken ct) =>
            Results.Ok(await mediator.Send(new GetOfficesQuery(), ct)))
            .WithName("GetOffices")
            .Produces<IReadOnlyList<OfficeDto>>();

        group.MapPost("/", async (CreateOfficeRequest request, IMediator mediator, CancellationToken ct) =>
        {
            var created = await mediator.Send(new CreateOfficeCommand(request), ct);
            return Results.Created($"/api/offices/{created.Id}", created);
        })
        .RequireAuthorization(policy => policy.RequireRole(RoleName.Admin))
        .WithName("CreateOffice")
        .Produces<OfficeDto>(StatusCodes.Status201Created);

        group.MapPut("/{id:guid}", async (Guid id, UpdateOfficeRequest request, IMediator mediator, CancellationToken ct) =>
            Results.Ok(await mediator.Send(new UpdateOfficeCommand(id, request), ct)))
        .RequireAuthorization(policy => policy.RequireRole(RoleName.Admin))
        .WithName("UpdateOffice")
        .Produces<OfficeDto>();

        return group;
    }
}
