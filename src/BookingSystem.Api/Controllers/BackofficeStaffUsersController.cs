using BookingSystem.Api.Auth;
using BookingSystem.Application.StaffUsers.Commands.CreateStaffUser;
using BookingSystem.Application.StaffUsers.Commands.UpdateStaffUserEmail;
using BookingSystem.Application.StaffUsers.Commands.UpdateStaffUserPassword;
using BookingSystem.Application.StaffUsers.Queries.GetStaffUserById;
using BookingSystem.Shared.Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.Api.Controllers;

public record CreateStaffUserRequest(string Email, string Password);
public record UpdateStaffUserEmailRequest(string Email);
public record UpdateStaffUserPasswordRequest(string CurrentPassword, string NewPassword);

// There is only ever one StaffUser in the whole platform (single-tenant):
// every action but Create operates on "me" — the caller's own id, read from
// the JWT — rather than taking an id in the route. No separate GetById by an
// arbitrary id exists, or ever needs to.
[ApiController]
[Route("api/backoffice/staff-users")]
[Authorize(Policy = JwtSchemes.Backoffice)]
public class BackofficeStaffUsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public BackofficeStaffUsersController(IMediator mediator)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    // Bootstrap endpoint: creating the platform's one-and-only StaffUser has
    // no existing StaffUser to authenticate as yet, so this must be reachable
    // unauthenticated. Safe because CreateStaffUserCommandHandler rejects the
    // call with a 409 once a StaffUser already exists — it only
    // ever works once, for the very first setup.
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Create([FromBody] CreateStaffUserRequest request, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(new CreateStaffUserCommand(request.Email, request.Password), cancellationToken);
        return Created("api/backoffice/staff-users/me", new { id });
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMe(CancellationToken cancellationToken)
    {
        var staffUser = await _mediator.Send(new GetStaffUserByIdQuery(User.GetUserId()), cancellationToken);
        return Ok(staffUser);
    }

    [HttpPut("me/email")]
    public async Task<IActionResult> UpdateMyEmail([FromBody] UpdateStaffUserEmailRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateStaffUserEmailCommand(User.GetUserId(), request.Email), cancellationToken);
        return NoContent();
    }

    [HttpPut("me/password")]
    public async Task<IActionResult> UpdateMyPassword([FromBody] UpdateStaffUserPasswordRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateStaffUserPasswordCommand(User.GetUserId(), request.CurrentPassword, request.NewPassword), cancellationToken);
        return NoContent();
    }
}
