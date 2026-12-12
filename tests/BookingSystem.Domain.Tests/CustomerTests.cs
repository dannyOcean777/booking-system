using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;

namespace BookingSystem.Domain.Tests;

public class CustomerTests
{

    private static Customer CreateCustomer() =>
        Customer.Create("Mario", "Rossi", "mario.rossi@email.it", "3331234567", "hashed-password");

    [Fact]
    public void Create_ValidInput_SetsProperties()
    {
        var customer = CreateCustomer();

        Assert.Equal("Mario", customer.Name);
        Assert.Equal("Rossi", customer.Surname);
        Assert.Equal("mario.rossi@email.it", customer.Email);
        Assert.Equal("3331234567", customer.Phone);
        Assert.Equal("hashed-password", customer.PasswordHash);
    }

    [Fact]
    public void Create_ValidNameAndSurname_DerivesFullName()
    {
        var customer = CreateCustomer();

        Assert.Equal("Mario Rossi", customer.FullName);
    }

    [Fact]
    public void Create_ValidInput_DeletedAtIsNull()
    {
        var customer = CreateCustomer();

        Assert.Null(customer.DeletedAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_NameNullOrWhitespace_ThrowsArgumentException(string? name)
    {
        Assert.Throws<ArgumentException>(() =>
            Customer.Create(name!, "Rossi", "mario.rossi@email.it", "3331234567", "hashed-password"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_SurnameNullOrWhitespace_ThrowsArgumentException(string? surname)
    {
        Assert.Throws<ArgumentException>(() =>
            Customer.Create("Mario", surname!, "mario.rossi@email.it", "3331234567", "hashed-password"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmailNullOrWhitespace_ThrowsArgumentException(string? email)
    {
        Assert.Throws<ArgumentException>(() =>
            Customer.Create("Mario", "Rossi", email!, "3331234567", "hashed-password"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_PhoneNullOrWhitespace_ThrowsArgumentException(string? phone)
    {
        Assert.Throws<ArgumentException>(() =>
            Customer.Create("Mario", "Rossi", "mario.rossi@email.it", phone!, "hashed-password"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_PasswordHashNullOrWhitespace_ThrowsArgumentException(string? passwordHash)
    {
        Assert.Throws<ArgumentException>(() =>
            Customer.Create("Mario", "Rossi", "mario.rossi@email.it", "3331234567", passwordHash!));
    }

    [Fact]
    public void UpdateContactInfo_ValidInput_UpdatesEmailAndPhone()
    {
        var customer = CreateCustomer();

        customer.UpdateContactInfo("nuovo@email.it", "3339876543");

        Assert.Equal("nuovo@email.it", customer.Email);
        Assert.Equal("3339876543", customer.Phone);
    }

    [Fact]
    public void UpdateContactInfo_WhitespaceEmail_ThrowsArgumentException()
    {
        var customer = CreateCustomer();

        Assert.Throws<ArgumentException>(() => customer.UpdateContactInfo("   ", "3339876543"));
    }

    [Fact]
    public void UpdateContactInfo_WhitespacePhone_ThrowsArgumentException()
    {
        var customer = CreateCustomer();

        Assert.Throws<ArgumentException>(() => customer.UpdateContactInfo("nuovo@email.it", "   "));
    }

    [Fact]
    public void Delete_ActiveCustomer_SetsDeletedAt()
    {
        var customer = CreateCustomer();

        customer.Delete();

        Assert.NotNull(customer.DeletedAt);
    }

    [Fact]
    public void Delete_AlreadyDeletedCustomer_ThrowsConflictException()
    {
        var customer = CreateCustomer();
        customer.Delete();

        Assert.Throws<ConflictException>(() => customer.Delete());
    }
}
