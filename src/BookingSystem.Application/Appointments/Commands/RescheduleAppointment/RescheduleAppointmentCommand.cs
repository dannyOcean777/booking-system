using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Appointments.Commands.RescheduleAppointment;

public record RescheduleAppointmentCommand(Guid AppointmentId, DateOnly Date, TimeOnly StartTime) : IRequest;
