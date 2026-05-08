using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Application.DTOs;
using UserService.Application.Features.Users.GetUser;
using UserService.Application.Features.Users.UpdateUser;

namespace UserService.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetUser(Guid id, CancellationToken ct)
    {
        if (!IsOwnerOrAdmin(id))
            return Forbid();

        var result = await _mediator.Send(new GetUserQuery(id), ct);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserRequest req, CancellationToken ct)
    {
        if (!IsOwnerOrAdmin(id))
            return Forbid();

        var result = await _mediator.Send(new UpdateUserCommand(id, req.FirstName, req.LastName), ct);
        return Ok(result);
    }

    private bool IsOwnerOrAdmin(Guid targetId)
    {
        var callerId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? User.FindFirstValue("sub");

        return User.IsInRole("Admin")
            || (callerId is not null && Guid.TryParse(callerId, out var callerGuid) && callerGuid == targetId);
    }
}
