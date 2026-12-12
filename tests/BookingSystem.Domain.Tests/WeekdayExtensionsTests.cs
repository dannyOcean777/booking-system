using BookingSystem.Domain.Enums;

namespace BookingSystem.Domain.Tests;

public class WeekdayExtensionsTests
{
    [Theory]
    [InlineData(DayOfWeek.Monday, Weekday.Monday)]
    [InlineData(DayOfWeek.Tuesday, Weekday.Tuesday)]
    [InlineData(DayOfWeek.Wednesday, Weekday.Wednesday)]
    [InlineData(DayOfWeek.Thursday, Weekday.Thursday)]
    [InlineData(DayOfWeek.Friday, Weekday.Friday)]
    [InlineData(DayOfWeek.Saturday, Weekday.Saturday)]
    [InlineData(DayOfWeek.Sunday, Weekday.Sunday)]
    public void ToWeekday_MapsEachDay_ToMatchingWeekday(DayOfWeek dayOfWeek, Weekday expected)
    {
        Assert.Equal(expected, dayOfWeek.ToWeekday());
    }
}
