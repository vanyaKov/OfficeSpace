using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficeSpace.Application.DTOs;
using OfficeSpace.Application.Features.Resources;
using OfficeSpace.Domain.Enums;

namespace OfficeSpace.Api.Controllers;

[ApiController]
[Route("api/resources")]
[Authorize]
public class ResourcesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ResourcesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public Task<IReadOnlyList<ResourceDto>> GetAll(
        [FromQuery] ResourceType? type,
        [FromQuery] bool activeOnly = true,
        CancellationToken ct = default) =>
        _mediator.Send(new GetResourcesQuery(type, activeOnly), ct);

    [HttpPost]
    [Authorize(Roles = RoleName.Admin)]
    public Task<ResourceDto> Create([FromBody] CreateResourceRequest request, CancellationToken ct) =>
        _mediator.Send(new CreateResourceCommand(request), ct);

    [HttpPut("{id:guid}")]
    [Authorize(Roles = RoleName.Admin)]
    public Task<ResourceDto> Update(Guid id, [FromBody] UpdateResourceRequest request, CancellationToken ct) =>
        _mediator.Send(new UpdateResourceCommand(id, request), ct);

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = RoleName.Admin)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteResourceCommand(id), ct);
        return NoContent();
    }
}
