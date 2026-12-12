using BookingSystem.Domain.Common;
using BookingSystem.Domain.Enums;

namespace BookingSystem.Domain.Entities;

/// <summary>
/// A recurring weekly time window, identified by <see cref="Weekday"/>, during
/// which the professional accepts appointments. A weekday is not limited to one
/// window: multiple rows for the same <see cref="Weekday"/> are allowed, e.g.
/// a morning and an afternoon window around a lunch break.
/// </summary>
public class Availability : Entity
{
    public Weekday Weekday { get; private set; }
    public TimeOnly StartTime { get; private set; }
    public TimeOnly EndTime { get; private set; }

    // Parameterless constructor required by EF Core to materialize the entity
    private Availability(){}

    private Availability(
        Weekday weekday,
        TimeOnly startTime,
        TimeOnly endTime
    )
    {
        if(!Enum.IsDefined(typeof(Weekday), weekday))
            throw new ArgumentException("Weekday undefined.", nameof(weekday));
        if(startTime >= endTime)
            throw new ArgumentException("StartTime cannot be greater or equal than EndTime.");

        Weekday = weekday;
        StartTime = startTime;
        EndTime = endTime;
    }

    public static Availability Create(
        Weekday weekday,
        TimeOnly startTime,
        TimeOnly endTime
    ) => new Availability(weekday, startTime, endTime);

    public void UpdateWeekday(Weekday weekday)
    {
        if(!Enum.IsDefined(typeof(Weekday), weekday))
            throw new ArgumentException("Weekday undefined.", nameof(weekday));   
        Weekday = weekday; 
    }

    /// <summary>
    /// Updates <see cref="StartTime"/> and <see cref="EndTime"/> together,
    /// since the invariant <c>StartTime &lt; EndTime</c> applies to the pair:
    /// changing either one alone could leave the range invalid.
    /// </summary>
    public void UpdateTimeRange(TimeOnly startTime, TimeOnly endTime)
    {
        if(startTime >= endTime)
            throw new ArgumentException("StartTime cannot be greater or equal than EndTime.");
        StartTime = startTime;
        EndTime = endTime;
    }

    /// <summary>
    /// Whether a candidate <paramref name="weekday"/>/<paramref name="startTime"/>/
    /// <paramref name="endTime"/> would overlap this window. Used by the
    /// Application layer to reject overlapping <see cref="Availability"/> rows:
    /// with a single professional (no parallel "chairs"), two overlapping
    /// windows on the same weekday are never legitimate.
    /// </summary>
    public bool OverlapsWith(Weekday weekday, TimeOnly startTime, TimeOnly endTime)
    {
        if(Weekday != weekday)
            return false;
        return StartTime < endTime && startTime < EndTime;
    }

    /// <summary>
    /// Whether a candidate <paramref name="startTime"/>/<paramref name="endTime"/>
    /// range fits entirely within this window. Used by the Application layer to
    /// reject booking/rescheduling an appointment outside the professional's
    /// working hours. Does not check <see cref="Weekday"/>: callers are expected to have
    /// already fetched only same-weekday windows.
    /// </summary>
    public bool Contains(TimeOnly startTime, TimeOnly endTime) =>
        StartTime <= startTime && endTime <= EndTime;

}