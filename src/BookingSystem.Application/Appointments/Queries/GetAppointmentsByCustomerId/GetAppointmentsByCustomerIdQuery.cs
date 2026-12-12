using BookingSystem.Application.Appointments.ReadModels;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Appointments.Queries.GetAppointmentsByCustomerId;

// Backs the customer-facing "my appointments" endpoint (api/public/appointments/me):
// GetAllAppointmentsQuery is the staff-only full schedule, this is scoped to one
// customer so the public surface never has to filter someone else's bookings
// out after the fact.
public record GetAppointmentsByCustomerIdQuery(Guid CustomerId) : IRequest<IEnumerable<AppointmentReadModel>>;
