using BookingSystem.Application.Appointments.ReadModels;
using BookingSystem.Application.Appointments.Repositories;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Appointments.Queries.GetAllAppointments;

public class GetAllAppointmentsQueryHandler : IRequestHandler<GetAllAppointmentsQuery, IEnumerable<AppointmentReadModel>>
{
    private readonly IAppointmentReadRepository _appointmentReadRepository;

    public GetAllAppointmentsQueryHandler(IAppointmentReadRepository appointmentReadRepository)
    {
        _appointmentReadRepository = appointmentReadRepository ?? throw new ArgumentNullException(nameof(appointmentReadRepository));
    }

    public async Task<IEnumerable<AppointmentReadModel>> Handle(GetAllAppointmentsQuery request, CancellationToken cancellationToken)
    {
        return await _appointmentReadRepository.GetAllAsync(cancellationToken);
    }
}
