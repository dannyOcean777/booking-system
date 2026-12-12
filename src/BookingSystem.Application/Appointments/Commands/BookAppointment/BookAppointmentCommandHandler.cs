using BookingSystem.Application.Appointments.Repositories;
using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Application.AvailabilityExceptions.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Application.Services.Repositories;
using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.Appointments.Commands.BookAppointment;

public class BookAppointmentCommandHandler : IRequestHandler<BookAppointmentCommand, Guid>
{
    private readonly IAppointmentWriteRepository _appointmentWriteRepository;
    private readonly IServiceWriteRepository _serviceWriteRepository;
    private readonly IStaffUserWriteRepository _staffUserWriteRepository;
    private readonly IAvailabilityWriteRepository _availabilityWriteRepository;
    private readonly IAvailabilityExceptionWriteRepository _availabilityExceptionWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<BookAppointmentCommandHandler> _logger;

    public BookAppointmentCommandHandler(
        IAppointmentWriteRepository appointmentWriteRepository,
        IServiceWriteRepository serviceWriteRepository,
        IStaffUserWriteRepository staffUserWriteRepository,
        IAvailabilityWriteRepository availabilityWriteRepository,
        IAvailabilityExceptionWriteRepository availabilityExceptionWriteRepository,
        IUnitOfWork unitOfWork,
        ILogger<BookAppointmentCommandHandler> logger
    )
    {
        _appointmentWriteRepository = appointmentWriteRepository ?? throw new ArgumentNullException(nameof(appointmentWriteRepository));
        _serviceWriteRepository = serviceWriteRepository ?? throw new ArgumentNullException(nameof(serviceWriteRepository));
        _staffUserWriteRepository = staffUserWriteRepository ?? throw new ArgumentNullException(nameof(staffUserWriteRepository));
        _availabilityWriteRepository = availabilityWriteRepository ?? throw new ArgumentNullException(nameof(availabilityWriteRepository));
        _availabilityExceptionWriteRepository = availabilityExceptionWriteRepository ?? throw new ArgumentNullException(nameof(availabilityExceptionWriteRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Guid> Handle(BookAppointmentCommand request, CancellationToken cancellationToken)
    {
        var service = await _serviceWriteRepository.GetByIdAsync(request.ServiceId, cancellationToken);
        var staffUser = await _staffUserWriteRepository.GetSingleAsync(cancellationToken);

        if(service is null)
        {
            _logger.LogWarning("Service with Id {ServiceId} not found.", request.ServiceId);
            throw new NotFoundException($"Service with Id {request.ServiceId} not found.");
        }
        if(staffUser is null)
        {
            _logger.LogWarning("No StaffUser configured yet.");
            throw new NotFoundException("No StaffUser configured yet.");
        }

        int durationInMinutes = service.DurationInMinutes;
        Guid staffUserId = staffUser.Id;
        var endTime = request.StartTime.AddMinutes(durationInMinutes);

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
            .Where(a => a.Status == AppointmentStatus.Confirmed)
            .Any(a => a.StartTime < endTime && request.StartTime < a.EndTime);
        if(overlapsExistingAppointment)
        {
            _logger.LogWarning("Requested slot {StartTime}-{EndTime} on {Date} overlaps an existing appointment.", request.StartTime, endTime, request.Date);
            throw new ConflictException("Requested slot overlaps an existing appointment.");
        }

        var appointment = Appointment.Create(
            staffUserId,
            request.CustomerId,
            request.ServiceId,
            request.Date,
            request.StartTime,
            durationInMinutes
        );

        await _appointmentWriteRepository.AddAsync(appointment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Appointment {AppointmentId} created successfully.", appointment.Id);

        return appointment.Id;

    }
}
