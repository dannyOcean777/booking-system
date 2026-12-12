using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;

namespace BookingSystem.Domain.Tests;

public class StaffUserTests
{

    [Fact]
    public void Create_ValidInput_SetsProperties()
    {
        var staffUser = StaffUser.Create("owner@studiorossi.it", "hashed-password");

        Assert.Equal("owner@studiorossi.it", staffUser.Email);
        Assert.Equal("hashed-password", staffUser.PasswordHash);
    }

    [Fact]
    public void Create_ValidInput_SetsRoleToOwner()
    {
        var staffUser = StaffUser.Create("owner@studiorossi.it", "hashed-password");

        Assert.Equal(StaffRole.Owner, staffUser.Role);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmailNullOrWhitespace_ThrowsArgumentException(string? email)
    {
        Assert.Throws<ArgumentException>(() => StaffUser.Create(email!, "hashed-password"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_PasswordHashNullOrWhitespace_ThrowsArgumentException(string? passwordHash)
    {
        Assert.Throws<ArgumentException>(() =>
            StaffUser.Create("owner@studiorossi.it", passwordHash!));
    }

    [Fact]
    public void UpdateEmail_ValidEmail_UpdatesEmail()
    {
        var staffUser = StaffUser.Create("owner@studiorossi.it", "hashed-password");

        staffUser.UpdateEmail("nuovo@studiorossi.it");

        Assert.Equal("nuovo@studiorossi.it", staffUser.Email);
    }

    [Fact]
    public void UpdateEmail_WhitespaceEmail_ThrowsArgumentException()
    {
        var staffUser = StaffUser.Create("owner@studiorossi.it", "hashed-password");

        Assert.Throws<ArgumentException>(() => staffUser.UpdateEmail("   "));
    }

    [Fact]
    public void UpdatePassword_ValidHash_UpdatesPasswordHash()
    {
        var staffUser = StaffUser.Create("owner@studiorossi.it", "hashed-password");

        staffUser.UpdatePassword("new-hashed-password");

        Assert.Equal("new-hashed-password", staffUser.PasswordHash);
    }

    [Fact]
    public void UpdatePassword_WhitespaceHash_ThrowsArgumentException()
    {
        var staffUser = StaffUser.Create("owner@studiorossi.it", "hashed-password");

        Assert.Throws<ArgumentException>(() => staffUser.UpdatePassword("   "));
    }
}
