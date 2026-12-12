using BookingSystem.Domain.Entities;

namespace BookingSystem.Domain.Tests;

public class AvailabilityExceptionTests
{
    private static readonly DateOnly Date = new(2026, 12, 25);

    private static AvailabilityException CreateAvailabilityException() =>
        AvailabilityException.Create(Date, "Natale");

    [Fact]
    public void Create_ValidInput_SetsProperties()
    {
        var exception = CreateAvailabilityException();

        Assert.Equal(Date, exception.Date);
        Assert.Equal("Natale", exception.Reason);
    }

    [Fact]
    public void Create_NullReason_IsAccepted()
    {
        var exception = AvailabilityException.Create(Date, null);

        Assert.Null(exception.Reason);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_ReasonEmptyOrWhitespace_ThrowsArgumentException(string reason)
    {
        Assert.Throws<ArgumentException>(() => AvailabilityException.Create(Date, reason));
    }

    [Fact]
    public void UpdateReason_ValidReason_UpdatesReason()
    {
        var exception = CreateAvailabilityException();

        exception.UpdateReason("Ferie");

        Assert.Equal("Ferie", exception.Reason);
    }

    [Fact]
    public void UpdateReason_NullReason_ClearsReason()
    {
        var exception = CreateAvailabilityException();

        exception.UpdateReason(null);

        Assert.Null(exception.Reason);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateReason_EmptyOrWhitespace_ThrowsArgumentException(string reason)
    {
        var exception = CreateAvailabilityException();

        Assert.Throws<ArgumentException>(() => exception.UpdateReason(reason));
    }
}
