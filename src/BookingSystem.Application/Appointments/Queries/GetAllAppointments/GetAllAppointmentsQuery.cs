using BookingSystem.Application.Appointments.ReadModels;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Appointments.Queries.GetAllAppointments;

public record GetAllAppointmentsQuery : IRequest<IEnumerable<AppointmentReadModel>>;
