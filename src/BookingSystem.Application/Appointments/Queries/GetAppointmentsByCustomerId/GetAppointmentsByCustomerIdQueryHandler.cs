using BookingSystem.Application.Appointments.ReadModels;
using BookingSystem.Application.Appointments.Repositories;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Appointments.Queries.GetAppointmentsByCustomerId;

public class GetAppointmentsByCustomerIdQueryHandler : IRequestHandler<GetAppointmentsByCustomerIdQuery, IEnumerable<AppointmentReadModel>>
{
    private readonly IAppointmentReadRepository _appointmentReadRepository;

    public GetAppointmentsByCustomerIdQueryHandler(IAppointmentReadRepository appointmentReadRepository)
    {
        _appointmentReadRepository = appointmentReadRepository ?? throw new ArgumentNullException(nameof(appointmentReadRepository));
    }

    public async Task<IEnumerable<AppointmentReadModel>> Handle(GetAppointmentsByCustomerIdQuery request, CancellationToken cancellationToken)
    {
        return await _appointmentReadRepository.GetByCustomerIdAsync(request.CustomerId, cancellationToken);
    }
}
