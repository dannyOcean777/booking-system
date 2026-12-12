using BookingSystem.Application.Appointments.ReadModels;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Appointments.Queries.GetAppointmentById;

public record GetAppointmentByIdQuery(Guid AppointmentId) : IRequest<AppointmentReadModel>;
