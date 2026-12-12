using BookingSystem.Application.Appointments.Repositories;
using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Application.AvailabilityExceptions.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Domain.Enums;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.Appointments.Commands.RescheduleAppointment;

public class RescheduleAppointmentCommandHandler : IRequestHandler<RescheduleAppointmentCommand>
{
    private readonly IAppointmentWriteRepository _appointmentWriteRepository;
    private readonly IAvailabilityWriteRepository _availabilityWriteRepository;
    private readonly IAvailabilityExceptionWriteRepository _availabilityExceptionWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<RescheduleAppointmentCommandHandler> _logger;

    public RescheduleAppointmentCommandHandler(
        IAppointmentWriteRepository appointmentWriteRepository,
        IAvailabilityWriteRepository availabilityWriteRepository,
        IAvailabilityExceptionWriteRepository availabilityExceptionWriteRepository,
        IUnitOfWork unitOfWork,
        ILogger<RescheduleAppointmentCommandHandler> logger
    )
    {
        _appointmentWriteRepository = appointmentWriteRepository ?? throw new ArgumentNullException(nameof(appointmentWriteRepository));
        _availabilityWriteRepository = availabilityWriteRepository ?? throw new ArgumentNullException(nameof(availabilityWriteRepository));
        _availabilityExceptionWriteRepository = availabilityExceptionWriteRepository ?? throw new ArgumentNullException(nameof(availabilityExceptionWriteRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Handle(RescheduleAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = await _appointmentWriteRepository.GetByIdAsync(request.AppointmentId, cancellationToken);

        if(appointment is null)
        {
            _logger.LogWarning("Appointment {AppointmentId} not found.", request.AppointmentId);
            throw new NotFoundException($"Appointment {request.AppointmentId} not found. Impossible to reschedule.");
        }

        var duration = appointment.EndTime - appointment.StartTime;
        var endTime = request.StartTime.Add(duration);

        var isClosed = await _availabilityExceptionWriteRepository.ExistsAsync(request.Date, cancellationToken);
        if(isClosed)
        {
            _logger.LogWarning("Closed on {Date}.", request.Date);
            throw new ConflictException($"Closed on {request.Date}.");
        }

        var weekday = request.Date.DayOfWeek.ToWeekday();
        var windows = await _availabilityWriteRepository.GetByWeekdayAsync(weekday, cancellationToken);
        if(!windows.Any(w => w.Contains(request.StartTime, endTime)))
        {
            _logger.LogWarning("Requested slot {StartTime}-{EndTime} on {Date} is outside availability.", request.StartTime, endTime, request.Date);
            throw new ConflictException("Requested slot is outside availability.");
        }

        var appointmentsOnDate = await _appointmentWriteRepository.GetByDateAsync(request.Date, cancellationToken);
        var overlapsExistingAppointment = appointmentsOnDate
            .Where(a => a.Id != appointment.Id && a.Status == AppointmentStatus.Confirmed)
            .Any(a => a.StartTime < endTime && request.StartTime < a.EndTime);
        if(overlapsExistingAppointment)
        {
            _logger.LogWarning("Requested slot {StartTime}-{EndTime} on {Date} overlaps an existing appointment.", request.StartTime, endTime, request.Date);
            throw new ConflictException("Requested slot overlaps an existing appointment.");
        }

        appointment.Reschedule(request.Date, request.StartTime);

        await _appointmentWriteRepository.UpdateAsync(appointment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Appointment {AppointmentId} rescheduled successfully.", appointment.Id);
    }
}
