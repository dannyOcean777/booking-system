using BookingSystem.Api.Auth;
using BookingSystem.Application.AvailabilityExceptions.Commands.CreateAvailabilityException;
using BookingSystem.Application.AvailabilityExceptions.Commands.DeleteAvailabilityException;
using BookingSystem.Application.AvailabilityExceptions.Commands.UpdateAvailabilityExceptionReason;
using BookingSystem.Application.AvailabilityExceptions.Queries.GetAllAvailabilityExceptions;
using BookingSystem.Application.AvailabilityExceptions.Queries.GetAvailabilityExceptionById;
using BookingSystem.Shared.Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.Api.Controllers;

public record CreateAvailabilityExceptionRequest(DateOnly Date, string? Reason);
public record UpdateAvailabilityExceptionReasonRequest(string? Reason);

// Staff-only: one-off closed days (holidays, sick days, ...). Affects what
// ServicesController's GetAvailableSlots returns, but customers never see
// these rows directly, only their effect.
[ApiController]
[Route("api/backoffice/availability-exceptions")]
[Authorize(Policy = JwtSchemes.Backoffice)]
public class BackofficeAvailabilityExceptionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public BackofficeAvailabilityExceptionsController(IMediator mediator)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var exceptions = await _mediator.Send(new GetAllAvailabilityExceptionsQuery(), cancellationToken);
        return Ok(exceptions);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var exception = await _mediator.Send(new GetAvailabilityExceptionByIdQuery(id), cancellationToken);
        return Ok(exception);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAvailabilityExceptionRequest request, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(new CreateAvailabilityExceptionCommand(request.Date, request.Reason), cancellationToken);
        return Created($"api/backoffice/availability-exceptions/{id}", new { id });
    }

    [HttpPut("{id:guid}/reason")]
    public async Task<IActionResult> UpdateReason(Guid id, [FromBody] UpdateAvailabilityExceptionReasonRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateAvailabilityExceptionReasonCommand(id, request.Reason), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteAvailabilityExceptionCommand(id), cancellationToken);
        return NoContent();
    }
}
