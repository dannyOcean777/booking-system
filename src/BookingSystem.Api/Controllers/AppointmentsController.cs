using BookingSystem.Api.Auth;
using BookingSystem.Application.Appointments.Commands.BookAppointment;
using BookingSystem.Application.Appointments.Commands.CancelAppointment;
using BookingSystem.Application.Appointments.Commands.RescheduleAppointment;
using BookingSystem.Application.Appointments.Queries.GetAppointmentById;
using BookingSystem.Application.Appointments.Queries.GetAppointmentsByCustomerId;
using BookingSystem.Application.Appointments.ReadModels;
using BookingSystem.Shared.Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.Api.Controllers;

public record BookAppointmentRequest(Guid ServiceId, DateOnly Date, TimeOnly StartTime);
public record RescheduleAppointmentRequest(DateOnly Date, TimeOnly StartTime);

// Customer self-service: a customer can only ever act on their own
// appointments. BookAppointmentCommand/GetAppointmentsByCustomerIdQuery
// already take the customer explicitly, so those are safe by construction;
// Reschedule/Cancel/GetById take only an AppointmentId (no CustomerId —
// they're also called from the staff-side controller, which may
// legitimately act on anyone's appointment), so this controller loads the
// appointment first and checks ownership itself before proceeding. Staff-side
// management (full schedule, act on anyone's appointment) lives in
// BackofficeAppointmentsController instead.
[ApiController]
[Route("api/public/appointments")]
[Authorize(Policy = JwtSchemes.Public)]
public class AppointmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AppointmentsController(IMediator mediator)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [HttpPost]
    public async Task<IActionResult> Book([FromBody] BookAppointmentRequest request, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(
            new BookAppointmentCommand(User.GetUserId(), request.ServiceId, request.Date, request.StartTime),
            cancellationToken);
        return Created($"api/public/appointments/{id}", new { id });
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMine(CancellationToken cancellationToken)
    {
        var appointments = await _mediator.Send(new GetAppointmentsByCustomerIdQuery(User.GetUserId()), cancellationToken);
        return Ok(appointments);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var appointment = await EnsureOwnedByCaller(id, cancellationToken);
        return Ok(appointment);
    }

    [HttpPut("{id:guid}/reschedule")]
    public async Task<IActionResult> Reschedule(Guid id, [FromBody] RescheduleAppointmentRequest request, CancellationToken cancellationToken)
    {
        await EnsureOwnedByCaller(id, cancellationToken);
        await _mediator.Send(new RescheduleAppointmentCommand(id, request.Date, request.StartTime), cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        await EnsureOwnedByCaller(id, cancellationToken);
        await _mediator.Send(new CancelAppointmentCommand(id), cancellationToken);
        return NoContent();
    }

    private async Task<AppointmentReadModel> EnsureOwnedByCaller(Guid appointmentId, CancellationToken cancellationToken)
    {
        var appointment = await _mediator.Send(new GetAppointmentByIdQuery(appointmentId), cancellationToken);
        if(appointment.CustomerId != User.GetUserId())
            throw new UnauthorizedAccessException("This appointment does not belong to the caller.");

        return appointment;
    }
}
