using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficeSpace.Application.DTOs;
using OfficeSpace.Application.Features.Users;
using OfficeSpace.Domain.Enums;

namespace OfficeSpace.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = RoleName.Admin)]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public Task<IReadOnlyList<UserDto>> GetAll(CancellationToken ct) =>
        _mediator.Send(new GetUsersQuery(), ct);

    [HttpPut("{id:guid}/role")]
    public Task<UserDto> UpdateRole(Guid id, [FromBody] UpdateRoleRequest request, CancellationToken ct) =>
        _mediator.Send(new UpdateUserRoleCommand(id, request.RoleName), ct);
}

public record UpdateRoleRequest(string RoleName);
