namespace BookingSystem.Domain.Enums;

/// <summary>
/// Maps <see cref="System.DayOfWeek"/> (<c>Sunday = 0</c>) to this
/// project's <see cref="Weekday"/> (<c>Monday = 0</c>): the two enums
/// number days differently, so a direct cast silently produces the
/// wrong weekday.
/// </summary>
public static class WeekdayExtensions
{
    public static Weekday ToWeekday(this DayOfWeek dayOfWeek) => dayOfWeek switch
    {
        DayOfWeek.Monday => Weekday.Monday,
        DayOfWeek.Tuesday => Weekday.Tuesday,
        DayOfWeek.Wednesday => Weekday.Wednesday,
        DayOfWeek.Thursday => Weekday.Thursday,
        DayOfWeek.Friday => Weekday.Friday,
        DayOfWeek.Saturday => Weekday.Saturday,
        DayOfWeek.Sunday => Weekday.Sunday,
        _ => throw new ArgumentOutOfRangeException(nameof(dayOfWeek), dayOfWeek, null)
    };
}
