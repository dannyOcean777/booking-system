using BookingSystem.Api.Auth;
using BookingSystem.Application.Services.Commands.CreateService;
using BookingSystem.Application.Services.Commands.UpdateServiceDescription;
using BookingSystem.Application.Services.Commands.UpdateServiceDuration;
using BookingSystem.Application.Services.Commands.UpdateServiceName;
using BookingSystem.Application.Services.Commands.UpdateServicePrice;
using BookingSystem.Shared.Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.Api.Controllers;

public record CreateServiceRequest(string Name, int DurationInMinutes, decimal Price, string? Description = null);
public record UpdateServiceNameRequest(string Name);
public record UpdateServiceDurationRequest(int DurationInMinutes);
public record UpdateServicePriceRequest(decimal Price);
public record UpdateServiceDescriptionRequest(string? Description);

// Staff-only catalog management. One PUT action per field, not a single
// generic "update service" — mirrors the Application layer, which already
// models each field update as its own command.
[ApiController]
[Route("api/backoffice/services")]
[Authorize(Policy = JwtSchemes.Backoffice)]
public class BackofficeServicesController : ControllerBase
{
    private readonly IMediator _mediator;

    public BackofficeServicesController(IMediator mediator)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateServiceRequest request, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(
            new CreateServiceCommand(request.Name, request.DurationInMinutes, request.Price, request.Description),
            cancellationToken);
        return Created($"api/services/{id}", new { id });
    }

    [HttpPut("{id:guid}/name")]
    public async Task<IActionResult> UpdateName(Guid id, [FromBody] UpdateServiceNameRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateServiceNameCommand(id, request.Name), cancellationToken);
        return NoContent();
    }

    [HttpPut("{id:guid}/duration")]
    public async Task<IActionResult> UpdateDuration(Guid id, [FromBody] UpdateServiceDurationRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateServiceDurationCommand(id, request.DurationInMinutes), cancellationToken);
        return NoContent();
    }

    [HttpPut("{id:guid}/price")]
    public async Task<IActionResult> UpdatePrice(Guid id, [FromBody] UpdateServicePriceRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateServicePriceCommand(id, request.Price), cancellationToken);
        return NoContent();
    }

    [HttpPut("{id:guid}/description")]
    public async Task<IActionResult> UpdateDescription(Guid id, [FromBody] UpdateServiceDescriptionRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateServiceDescriptionCommand(id, request.Description), cancellationToken);
        return NoContent();
    }
}
