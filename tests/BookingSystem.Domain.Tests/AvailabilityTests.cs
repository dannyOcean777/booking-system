using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;

namespace BookingSystem.Domain.Tests;

public class AvailabilityTests
{
    private static readonly TimeOnly NineAm = new(9, 0);
    private static readonly TimeOnly OnePm = new(13, 0);

    private static Availability CreateAvailability() =>
        Availability.Create(Weekday.Monday, NineAm, OnePm);

    [Fact]
    public void Create_ValidInput_SetsProperties()
    {
        var availability = CreateAvailability();

        Assert.Equal(Weekday.Monday, availability.Weekday);
        Assert.Equal(NineAm, availability.StartTime);
        Assert.Equal(OnePm, availability.EndTime);
    }

    [Fact]
    public void Create_UndefinedWeekday_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            Availability.Create((Weekday)99, NineAm, OnePm));
    }

    [Fact]
    public void Create_StartTimeEqualToEndTime_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            Availability.Create(Weekday.Monday, NineAm, NineAm));
    }

    [Fact]
    public void Create_StartTimeAfterEndTime_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            Availability.Create(Weekday.Monday, OnePm, NineAm));
    }

    [Fact]
    public void UpdateWeekday_ValidWeekday_UpdatesWeekday()
    {
        var availability = CreateAvailability();

        availability.UpdateWeekday(Weekday.Tuesday);

        Assert.Equal(Weekday.Tuesday, availability.Weekday);
    }

    [Fact]
    public void UpdateWeekday_UndefinedWeekday_ThrowsArgumentException()
    {
        var availability = CreateAvailability();

        Assert.Throws<ArgumentException>(() => availability.UpdateWeekday((Weekday)99));
    }

    [Fact]
    public void UpdateTimeRange_ValidRange_UpdatesStartAndEndTime()
    {
        var availability = CreateAvailability();
        var newStart = new TimeOnly(14, 0);
        var newEnd = new TimeOnly(18, 0);

        availability.UpdateTimeRange(newStart, newEnd);

        Assert.Equal(newStart, availability.StartTime);
        Assert.Equal(newEnd, availability.EndTime);
    }

    [Fact]
    public void UpdateTimeRange_StartTimeEqualToEndTime_ThrowsArgumentException()
    {
        var availability = CreateAvailability();

        Assert.Throws<ArgumentException>(() => availability.UpdateTimeRange(NineAm, NineAm));
    }

    [Fact]
    public void UpdateTimeRange_StartTimeAfterEndTime_ThrowsArgumentException()
    {
        var availability = CreateAvailability();

        Assert.Throws<ArgumentException>(() => availability.UpdateTimeRange(OnePm, NineAm));
    }

    [Fact]
    public void OverlapsWith_DifferentWeekday_ReturnsFalse()
    {
        var availability = CreateAvailability();

        Assert.False(availability.OverlapsWith(Weekday.Tuesday, NineAm, OnePm));
    }

    [Fact]
    public void OverlapsWith_SameWeekdayFullyBefore_ReturnsFalse()
    {
        var availability = CreateAvailability();

        Assert.False(availability.OverlapsWith(Weekday.Monday, new TimeOnly(7, 0), new TimeOnly(8, 0)));
    }

    [Fact]
    public void OverlapsWith_SameWeekdayFullyAfter_ReturnsFalse()
    {
        var availability = CreateAvailability();

        Assert.False(availability.OverlapsWith(Weekday.Monday, new TimeOnly(14, 0), new TimeOnly(15, 0)));
    }

    [Fact]
    public void OverlapsWith_SameWeekdayTouchingAtBoundary_ReturnsFalse()
    {
        var availability = CreateAvailability();

        Assert.False(availability.OverlapsWith(Weekday.Monday, OnePm, new TimeOnly(14, 0)));
    }

    [Fact]
    public void OverlapsWith_SameWeekdayPartialOverlap_ReturnsTrue()
    {
        var availability = CreateAvailability();

        Assert.True(availability.OverlapsWith(Weekday.Monday, new TimeOnly(12, 0), new TimeOnly(14, 0)));
    }

    [Fact]
    public void OverlapsWith_SameWeekdayFullyContains_ReturnsTrue()
    {
        var availability = CreateAvailability();

        Assert.True(availability.OverlapsWith(Weekday.Monday, new TimeOnly(8, 0), new TimeOnly(14, 0)));
    }

    [Fact]
    public void OverlapsWith_SameWeekdayIdenticalRange_ReturnsTrue()
    {
        var availability = CreateAvailability();

        Assert.True(availability.OverlapsWith(Weekday.Monday, NineAm, OnePm));
    }
}
