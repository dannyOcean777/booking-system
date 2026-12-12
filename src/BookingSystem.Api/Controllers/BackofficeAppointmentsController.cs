using BookingSystem.Api.Auth;
using BookingSystem.Application.Appointments.Commands.CancelAppointment;
using BookingSystem.Application.Appointments.Commands.RescheduleAppointment;
using BookingSystem.Application.Appointments.Queries.GetAllAppointments;
using BookingSystem.Application.Appointments.Queries.GetAppointmentById;
using BookingSystem.Shared.Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.Api.Controllers;

// Staff-side appointment management: the full schedule, any customer's
// appointment (e.g. rescheduling/cancelling on their behalf after a phone
// call) — no ownership check needed, staff can act on anyone's booking by
// design. Customer self-service lives in AppointmentsController instead,
// under api/public, where that check does apply.
[ApiController]
[Route("api/backoffice/appointments")]
[Authorize(Policy = JwtSchemes.Backoffice)]
public class BackofficeAppointmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public BackofficeAppointmentsController(IMediator mediator)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var appointments = await _mediator.Send(new GetAllAppointmentsQuery(), cancellationToken);
        return Ok(appointments);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var appointment = await _mediator.Send(new GetAppointmentByIdQuery(id), cancellationToken);
        return Ok(appointment);
    }

    [HttpPut("{id:guid}/reschedule")]
    public async Task<IActionResult> Reschedule(Guid id, [FromBody] RescheduleAppointmentRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new RescheduleAppointmentCommand(id, request.Date, request.StartTime), cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new CancelAppointmentCommand(id), cancellationToken);
        return NoContent();
    }
}
