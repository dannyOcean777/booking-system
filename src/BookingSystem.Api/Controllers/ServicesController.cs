using BookingSystem.Application.Availabilities.Queries.GetAvailableSlots;
using BookingSystem.Application.Services.Queries.GetAllServices;
using BookingSystem.Application.Services.Queries.GetServiceById;
using BookingSystem.Shared.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.Api.Controllers;

// Public catalog: a prospective customer can browse what's on offer, and
// check free slots for a given day, before ever logging in — same as
// browsing a price list, no account needed. Entirely anonymous; writes
// (creating/editing a service) are staff-only, in BackofficeServicesController.
[ApiController]
[Route("api/services")]
public class ServicesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ServicesController(IMediator mediator)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var services = await _mediator.Send(new GetAllServicesQuery(), cancellationToken);
        return Ok(services);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var service = await _mediator.Send(new GetServiceByIdQuery(id), cancellationToken);
        return Ok(service);
    }

    [HttpGet("{id:guid}/available-slots")]
    public async Task<IActionResult> GetAvailableSlots(Guid id, [FromQuery] DateOnly date, CancellationToken cancellationToken)
    {
        var slots = await _mediator.Send(new GetAvailableSlotsQuery(id, date), cancellationToken);
        return Ok(slots);
    }
}
