using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Appointments.Commands.CancelAppointment;

public record CancelAppointmentCommand(Guid AppointmentId) : IRequest;
