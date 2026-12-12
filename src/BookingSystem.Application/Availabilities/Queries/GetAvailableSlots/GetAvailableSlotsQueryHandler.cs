using BookingSystem.Application.Appointments.Repositories;
using BookingSystem.Application.Availabilities.ReadModels;
using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Application.AvailabilityExceptions.Repositories;
using BookingSystem.Application.Services.Repositories;
using BookingSystem.Domain.Enums;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Availabilities.Queries.GetAvailableSlots;

public class GetAvailableSlotsQueryHandler : IRequestHandler<GetAvailableSlotsQuery, IEnumerable<AvailableSlotReadModel>>
{
    private readonly IServiceReadRepository _serviceReadRepository;
    private readonly IAvailabilityReadRepository _availabilityReadRepository;
    private readonly IAvailabilityExceptionReadRepository _availabilityExceptionReadRepository;
    private readonly IAppointmentReadRepository _appointmentReadRepository;

    public GetAvailableSlotsQueryHandler(
        IServiceReadRepository serviceReadRepository,
        IAvailabilityReadRepository availabilityReadRepository,
        IAvailabilityExceptionReadRepository availabilityExceptionReadRepository,
        IAppointmentReadRepository appointmentReadRepository)
    {
        _serviceReadRepository = serviceReadRepository ?? throw new ArgumentNullException(nameof(serviceReadRepository));
        _availabilityReadRepository = availabilityReadRepository ?? throw new ArgumentNullException(nameof(availabilityReadRepository));
        _availabilityExceptionReadRepository = availabilityExceptionReadRepository ?? throw new ArgumentNullException(nameof(availabilityExceptionReadRepository));
        _appointmentReadRepository = appointmentReadRepository ?? throw new ArgumentNullException(nameof(appointmentReadRepository));
    }

    public async Task<IEnumerable<AvailableSlotReadModel>> Handle(GetAvailableSlotsQuery request, CancellationToken cancellationToken)
    {
        var service = await _serviceReadRepository.GetByIdAsync(request.ServiceId, cancellationToken);
        if(service is null)
            throw new NotFoundException($"Service with Id {request.ServiceId} not found.");

        var isClosed = await _availabilityExceptionReadRepository.ExistsAsync(request.Date, cancellationToken);
        if(isClosed)
            return Enumerable.Empty<AvailableSlotReadModel>();

        var weekday = request.Date.DayOfWeek.ToWeekday();
        var windows = await _availabilityReadRepository.GetByWeekdayAsync(weekday, cancellationToken);

        var appointments = await _appointmentReadRepository.GetByDateAsync(request.Date, cancellationToken);
        var occupied = appointments.Where(a => a.Status == AppointmentStatus.Confirmed).ToList();

        var duration = TimeSpan.FromMinutes(service.DurationInMinutes);
        var slots = new List<AvailableSlotReadModel>();

        foreach(var window in windows)
        {
            var slotStart = window.StartTime;
            while(true)
            {
                var slotEnd = slotStart.Add(duration);
                if(slotEnd > window.EndTime)
                    break;

                var overlapsAppointment = occupied.Any(a => slotStart < a.EndTime && a.StartTime < slotEnd);
                if(!overlapsAppointment)
                    slots.Add(new AvailableSlotReadModel { StartTime = slotStart, EndTime = slotEnd });

                slotStart = slotEnd;
            }
        }

        if(request.Date == DateOnly.FromDateTime(DateTime.Now))
        {
            var now = TimeOnly.FromDateTime(DateTime.Now);
            slots = slots.Where(s => s.StartTime > now).ToList();
        }

        return slots;
    }
}
