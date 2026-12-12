using BookingSystem.Domain.Common;
using BookingSystem.Domain.Enums;
using BookingSystem.Domain.Exceptions;

namespace BookingSystem.Domain.Entities;

public class Appointment : Entity
{
    /// <summary>
    /// The professional this appointment is with. Modeled as an explicit FK
    /// even though there is only ever one <see cref="StaffUser"/> in the whole
    /// platform: an appointment is conceptually "with a professional", and a
    /// real FK keeps that explicit rather than implied.
    /// </summary>
    public Guid StaffUserId { get; private set; }

    public Guid CustomerId { get; private set; }

    public Guid ServiceId { get; private set; }

    /// <summary>
    /// Kept as a separate <see cref="DateOnly"/> rather than combining it
    /// with <see cref="StartTime"/> into a single <c>DateTime</c>: same
    /// date/time-of-day split already used by <see cref="AvailabilityException.Date"/>
    /// and <see cref="Availability"/>'s <c>Weekday</c>/<c>StartTime</c> pair.
    /// </summary>
    public DateOnly Date { get; private set; }
    public TimeOnly StartTime { get; private set; }

    /// <summary>
    /// Computed once, from the duration passed in at creation or on
    /// <see cref="Reschedule"/>, then frozen: it does not follow later
    /// changes to <see cref="Service.DurationInMinutes"/>.
    /// </summary>
    public TimeOnly EndTime { get; private set; }
    public AppointmentStatus Status { get; private set; }

    // Parameterless constructor required by EF Core to materialize the entity
    private Appointment(){}

    private Appointment(
        Guid staffUserId,
        Guid customerId,
        Guid serviceId,
        DateOnly date,
        TimeOnly startTime,
        int durationInMinutes
    )
    {
        if(staffUserId == Guid.Empty)
            throw new ArgumentException("StaffUserId cannot be empty.", nameof(staffUserId));
        if(customerId == Guid.Empty)
            throw new ArgumentException("CustomerId cannot be empty.", nameof(customerId));
        if(serviceId == Guid.Empty)
            throw new ArgumentException("ServiceId cannot be empty.", nameof(serviceId));
        if(durationInMinutes <= 0)
            throw new ArgumentException("Duration cannot be zero or negative.", nameof(durationInMinutes));

        StaffUserId = staffUserId;
        CustomerId = customerId;
        ServiceId = serviceId;
        Date = date;
        StartTime = startTime;
        EndTime = startTime.AddMinutes(durationInMinutes);
        Status = AppointmentStatus.Confirmed;
    }

    public static Appointment Create(
        Guid staffUserId,
        Guid customerId,
        Guid serviceId,
        DateOnly date,
        TimeOnly startTime,
        int durationInMinutes
    ) => new Appointment(staffUserId, customerId, serviceId, date, startTime, durationInMinutes);

    public void Cancel()
    {
        if(Status != AppointmentStatus.Confirmed)
            throw new ConflictException("Only confirmed appointments can be cancelled.");
        Status = AppointmentStatus.Cancelled;
    }

    /// <summary>
    /// Moves the appointment to a new <see cref="Date"/>/<see cref="StartTime"/>
    /// while preserving its already-frozen duration, rather than re-deriving
    /// it from the service's current <see cref="Service.DurationInMinutes"/>.
    /// Accepts a new <see cref="Date"/>, not just a new <see cref="StartTime"/>:
    /// rescheduling to a different day is the common case, not an edge case.
    /// </summary>
    public void Reschedule(DateOnly date, TimeOnly startTime)
    {
        if(Status != AppointmentStatus.Confirmed)
            throw new ConflictException("Only confirmed appointments can be rescheduled.");
        var duration = EndTime - StartTime;
        Date = date;
        StartTime = startTime;
        EndTime = startTime.Add(duration);
    }


}