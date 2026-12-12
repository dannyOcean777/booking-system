using BookingSystem.Domain.Entities;

namespace BookingSystem.Domain.Tests;

public class ServiceTests
{

    private static Service CreateService() =>
        Service.Create("Taglio", 30, 25.00m, "Taglio capelli uomo");

    [Fact]
    public void Create_ValidInput_SetsProperties()
    {
        var service = CreateService();

        Assert.Equal("Taglio", service.Name);
        Assert.Equal(30, service.DurationInMinutes);
        Assert.Equal(25.00m, service.Price);
        Assert.Equal("Taglio capelli uomo", service.Description);
    }

    [Fact]
    public void Create_NullDescription_IsAccepted()
    {
        var service = Service.Create("Taglio", 30, 25.00m, null);

        Assert.Null(service.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_NameNullOrWhitespace_ThrowsArgumentException(string? name)
    {
        Assert.Throws<ArgumentException>(() =>
            Service.Create(name!, 30, 25.00m, "Taglio capelli uomo"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_DurationInMinutesZeroOrNegative_ThrowsArgumentException(int durationInMinutes)
    {
        Assert.Throws<ArgumentException>(() =>
            Service.Create("Taglio", durationInMinutes, 25.00m, "Taglio capelli uomo"));
    }

    [Fact]
    public void Create_NegativePrice_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            Service.Create("Taglio", 30, -1.00m, "Taglio capelli uomo"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_DescriptionEmptyOrWhitespace_ThrowsArgumentException(string description)
    {
        Assert.Throws<ArgumentException>(() =>
            Service.Create("Taglio", 30, 25.00m, description));
    }

    [Fact]
    public void UpdateName_ValidName_UpdatesName()
    {
        var service = CreateService();

        service.UpdateName("Taglio e barba");

        Assert.Equal("Taglio e barba", service.Name);
    }

    [Fact]
    public void UpdateName_WhitespaceName_ThrowsArgumentException()
    {
        var service = CreateService();

        Assert.Throws<ArgumentException>(() => service.UpdateName("   "));
    }

    [Fact]
    public void UpdateDurationInMinutes_PositiveValue_UpdatesDuration()
    {
        var service = CreateService();

        service.UpdateDurationInMinutes(45);

        Assert.Equal(45, service.DurationInMinutes);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void UpdateDurationInMinutes_ZeroOrNegative_ThrowsArgumentException(int durationInMinutes)
    {
        var service = CreateService();

        Assert.Throws<ArgumentException>(() => service.UpdateDurationInMinutes(durationInMinutes));
    }

    [Fact]
    public void UpdatePrice_ValidPrice_UpdatesPrice()
    {
        var service = CreateService();

        service.UpdatePrice(30.00m);

        Assert.Equal(30.00m, service.Price);
    }

    [Fact]
    public void UpdatePrice_NegativePrice_ThrowsArgumentException()
    {
        var service = CreateService();

        Assert.Throws<ArgumentException>(() => service.UpdatePrice(-1.00m));
    }

    [Fact]
    public void UpdateDescription_NullDescription_ClearsDescription()
    {
        var service = CreateService();

        service.UpdateDescription(null);

        Assert.Null(service.Description);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateDescription_EmptyOrWhitespace_ThrowsArgumentException(string description)
    {
        var service = CreateService();

        Assert.Throws<ArgumentException>(() => service.UpdateDescription(description));
    }
}
