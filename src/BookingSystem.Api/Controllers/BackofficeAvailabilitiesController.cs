using BookingSystem.Api.Auth;
using BookingSystem.Application.Availabilities.Commands.CreateAvailability;
using BookingSystem.Application.Availabilities.Commands.DeleteAvailability;
using BookingSystem.Application.Availabilities.Commands.UpdateAvailabilityTimeRange;
using BookingSystem.Application.Availabilities.Commands.UpdateAvailabilityWeekday;
using BookingSystem.Application.Availabilities.Queries.GetAllAvailabilities;
using BookingSystem.Application.Availabilities.Queries.GetAvailabilityById;
using BookingSystem.Domain.Enums;
using BookingSystem.Shared.Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.Api.Controllers;

public record CreateAvailabilityRequest(Weekday Weekday, TimeOnly StartTime, TimeOnly EndTime);
public record UpdateAvailabilityWeekdayRequest(Weekday Weekday);
public record UpdateAvailabilityTimeRangeRequest(TimeOnly StartTime, TimeOnly EndTime);

// Staff-only: the professional's own recurring weekly schedule. Customers
// never see these raw rows directly — they see derived free slots instead,
// via ServicesController's GetAvailableSlots action.
[ApiController]
[Route("api/backoffice/availabilities")]
[Authorize(Policy = JwtSchemes.Backoffice)]
public class BackofficeAvailabilitiesController : ControllerBase
{
    private readonly IMediator _mediator;

    public BackofficeAvailabilitiesController(IMediator mediator)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var availabilities = await _mediator.Send(new GetAllAvailabilitiesQuery(), cancellationToken);
        return Ok(availabilities);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var availability = await _mediator.Send(new GetAvailabilityByIdQuery(id), cancellationToken);
        return Ok(availability);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAvailabilityRequest request, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(
            new CreateAvailabilityCommand(request.Weekday, request.StartTime, request.EndTime),
            cancellationToken);
        return Created($"api/backoffice/availabilities/{id}", new { id });
    }

    [HttpPut("{id:guid}/weekday")]
    public async Task<IActionResult> UpdateWeekday(Guid id, [FromBody] UpdateAvailabilityWeekdayRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateAvailabilityWeekdayCommand(id, request.Weekday), cancellationToken);
        return NoContent();
    }

    [HttpPut("{id:guid}/time-range")]
    public async Task<IActionResult> UpdateTimeRange(Guid id, [FromBody] UpdateAvailabilityTimeRangeRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateAvailabilityTimeRangeCommand(id, request.StartTime, request.EndTime), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteAvailabilityCommand(id), cancellationToken);
        return NoContent();
    }
}
