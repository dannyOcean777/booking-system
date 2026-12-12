using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;

namespace BookingSystem.Domain.Tests;

public class CustomerRefreshTokenTests
{
    private static readonly Guid CustomerId = Guid.NewGuid();

    private static CustomerRefreshToken CreateToken(DateTime? expiresAt = null) =>
        CustomerRefreshToken.Create(CustomerId, "some-hash", expiresAt ?? DateTime.UtcNow.AddDays(7));

    [Fact]
    public void Create_ValidInput_SetsProperties()
    {
        var expiresAt = DateTime.UtcNow.AddDays(7);
        var token = CustomerRefreshToken.Create(CustomerId, "some-hash", expiresAt);

        Assert.Equal(CustomerId, token.CustomerId);
        Assert.Equal("some-hash", token.TokenHash);
        Assert.Equal(expiresAt, token.ExpiresAt);
        Assert.Null(token.RevokedAt);
    }

    [Fact]
    public void Create_ValidInput_SetsCreatedAt()
    {
        var token = CreateToken();

        Assert.True(token.CreatedAt <= DateTime.UtcNow);
        Assert.True(token.CreatedAt > DateTime.UtcNow.AddMinutes(-1));
    }

    [Fact]
    public void Create_EmptyCustomerId_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            CustomerRefreshToken.Create(Guid.Empty, "some-hash", DateTime.UtcNow.AddDays(7)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_TokenHashNullOrWhitespace_ThrowsArgumentException(string? tokenHash)
    {
        Assert.Throws<ArgumentException>(() =>
            CustomerRefreshToken.Create(CustomerId, tokenHash!, DateTime.UtcNow.AddDays(7)));
    }

    [Fact]
    public void Create_ExpiresAtInThePast_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            CustomerRefreshToken.Create(CustomerId, "some-hash", DateTime.UtcNow.AddMinutes(-1)));
    }

    [Fact]
    public void IsActive_NotRevokedAndNotExpired_ReturnsTrue()
    {
        var token = CreateToken();

        Assert.True(token.IsActive);
    }

    [Fact]
    public void IsActive_Revoked_ReturnsFalse()
    {
        var token = CreateToken();
        token.Revoke();

        Assert.False(token.IsActive);
    }

    [Fact]
    public void Revoke_Active_SetsRevokedAt()
    {
        var token = CreateToken();

        token.Revoke();

        Assert.NotNull(token.RevokedAt);
    }

    [Fact]
    public void Revoke_AlreadyRevoked_ThrowsConflictException()
    {
        var token = CreateToken();
        token.Revoke();

        Assert.Throws<ConflictException>(() => token.Revoke());
    }

    [Fact]
    public void HashToken_SameInput_ReturnsSameHash()
    {
        var first = CustomerRefreshToken.HashToken("raw-token");
        var second = CustomerRefreshToken.HashToken("raw-token");

        Assert.Equal(first, second);
    }
}
