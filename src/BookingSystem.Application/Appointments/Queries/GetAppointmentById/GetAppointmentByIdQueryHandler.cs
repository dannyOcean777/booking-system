using BookingSystem.Application.Appointments.ReadModels;
using BookingSystem.Application.Appointments.Repositories;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Appointments.Queries.GetAppointmentById;

public class GetAppointmentByIdQueryHandler : IRequestHandler<GetAppointmentByIdQuery, AppointmentReadModel>
{
    private readonly IAppointmentReadRepository _appointmentReadRepository;

    public GetAppointmentByIdQueryHandler(IAppointmentReadRepository appointmentReadRepository)
    {
        _appointmentReadRepository = appointmentReadRepository ?? throw new ArgumentNullException(nameof(appointmentReadRepository));
    }

    public async Task<AppointmentReadModel> Handle(GetAppointmentByIdQuery request, CancellationToken cancellationToken)
    {
        var appointment = await _appointmentReadRepository.GetByIdAsync(request.AppointmentId, cancellationToken);

        if(appointment is null)
            throw new NotFoundException($"Appointment {request.AppointmentId} not found.");

        return appointment;
    }
}
