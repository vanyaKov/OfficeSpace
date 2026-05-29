using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficeSpace.Application.DTOs;
using OfficeSpace.Application.Features.Bookings;
using OfficeSpace.Domain.Enums;

namespace OfficeSpace.Api.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public BookingsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("my")]
    public Task<IReadOnlyList<BookingDto>> GetMy(
        [FromQuery] bool includeCancelled = false,
        CancellationToken ct = default) =>
        _mediator.Send(new GetMyBookingsQuery(includeCancelled), ct);

    [HttpGet]
    [Authorize(Roles = RoleName.Admin)]
    public Task<IReadOnlyList<BookingDto>> GetAll(
        [FromQuery] bool activeOnly = true,
        CancellationToken ct = default) =>
        _mediator.Send(new GetAllBookingsQuery(activeOnly), ct);

    [HttpPost]
    public Task<BookingDto> Create([FromBody] CreateBookingRequest request, CancellationToken ct) =>
        _mediator.Send(new CreateBookingCommand(request), ct);

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new CancelBookingCommand(id), ct);
        return NoContent();
    }
}
