using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;

namespace BookingSystem.Domain.Tests;

public class StaffRefreshTokenTests
{
    private static readonly Guid StaffUserId = Guid.NewGuid();

    private static StaffRefreshToken CreateToken(DateTime? expiresAt = null) =>
        StaffRefreshToken.Create(StaffUserId, "some-hash", expiresAt ?? DateTime.UtcNow.AddDays(7));

    [Fact]
    public void Create_ValidInput_SetsProperties()
    {
        var expiresAt = DateTime.UtcNow.AddDays(7);
        var token = StaffRefreshToken.Create(StaffUserId, "some-hash", expiresAt);

        Assert.Equal(StaffUserId, token.StaffUserId);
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
    public void Create_EmptyStaffUserId_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            StaffRefreshToken.Create(Guid.Empty, "some-hash", DateTime.UtcNow.AddDays(7)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_TokenHashNullOrWhitespace_ThrowsArgumentException(string? tokenHash)
    {
        Assert.Throws<ArgumentException>(() =>
            StaffRefreshToken.Create(StaffUserId, tokenHash!, DateTime.UtcNow.AddDays(7)));
    }

    [Fact]
    public void Create_ExpiresAtInThePast_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            StaffRefreshToken.Create(StaffUserId, "some-hash", DateTime.UtcNow.AddMinutes(-1)));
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
        var first = StaffRefreshToken.HashToken("raw-token");
        var second = StaffRefreshToken.HashToken("raw-token");

        Assert.Equal(first, second);
    }

    [Fact]
    public void HashToken_DifferentInput_ReturnsDifferentHash()
    {
        var first = StaffRefreshToken.HashToken("raw-token-1");
        var second = StaffRefreshToken.HashToken("raw-token-2");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void HashToken_NeverReturnsTheRawValue()
    {
        var hash = StaffRefreshToken.HashToken("raw-token");

        Assert.NotEqual("raw-token", hash);
    }
}
