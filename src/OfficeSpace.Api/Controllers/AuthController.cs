using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficeSpace.Application.DTOs;
using OfficeSpace.Application.Features.Auth;

namespace OfficeSpace.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator) => _mediator = mediator;

    [HttpPost("register")]
    [AllowAnonymous]
    public Task<AuthResponse> Register([FromBody] RegisterRequest request, CancellationToken ct) =>
        _mediator.Send(new RegisterCommand(request), ct);

    [HttpPost("login")]
    [AllowAnonymous]
    public Task<AuthResponse> Login([FromBody] LoginRequest request, CancellationToken ct) =>
        _mediator.Send(new LoginCommand(request), ct);

    [HttpPost("refresh")]
    [AllowAnonymous]
    public Task<AuthResponse> Refresh([FromBody] RefreshTokenRequest request, CancellationToken ct) =>
        _mediator.Send(new RefreshTokenCommand(request), ct);
}
