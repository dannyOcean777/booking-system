using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Appointments.Commands.BookAppointment;

/// <summary>
/// No <c>StaffUserId</c>/<c>DurationInMinutes</c> here: the handler resolves
/// both itself (the platform's one <see cref="BookingSystem.Domain.Entities.StaffUser"/>,
/// <see cref="BookingSystem.Domain.Entities.Service.DurationInMinutes"/>)
/// before calling <see cref="BookingSystem.Domain.Entities.Appointment.Create"/>
/// — the duration is frozen on the appointment and does not change if the
/// service's own duration changes later.
/// </summary>
public record BookAppointmentCommand(Guid CustomerId, Guid ServiceId, DateOnly Date, TimeOnly StartTime) : IRequest<Guid>;
