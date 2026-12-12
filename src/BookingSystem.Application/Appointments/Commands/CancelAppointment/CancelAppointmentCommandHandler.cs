using BookingSystem.Application.Appointments.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.Appointments.Commands.CancelAppointment;

public class CancelAppointmentCommandHandler : IRequestHandler<CancelAppointmentCommand>
{
    private readonly IAppointmentWriteRepository _appointmentWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CancelAppointmentCommandHandler> _logger;

    public CancelAppointmentCommandHandler(
        IAppointmentWriteRepository appointmentWriteRepository,
        IUnitOfWork unitOfWork,
        ILogger<CancelAppointmentCommandHandler> logger
    )
    {
        _appointmentWriteRepository = appointmentWriteRepository ?? throw new ArgumentNullException(nameof(appointmentWriteRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = await _appointmentWriteRepository.GetByIdAsync(request.AppointmentId, cancellationToken);

        if(appointment is null)
        {
            _logger.LogWarning("Appointment {AppointmentId} not found.", request.AppointmentId);
            throw new NotFoundException($"Appointment {request.AppointmentId} not found. Impossible to cancel.");
        }

        appointment.Cancel();
        await _appointmentWriteRepository.UpdateAsync(appointment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Appointment {AppointmentId} cancelled successfully.", appointment.Id);

    }
}
