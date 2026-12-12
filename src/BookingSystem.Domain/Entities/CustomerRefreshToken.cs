using System.Security.Cryptography;
using System.Text;
using BookingSystem.Domain.Common;
using BookingSystem.Domain.Exceptions;

namespace BookingSystem.Domain.Entities;

/// <summary>
/// One row per issued refresh token for a <see cref="Customer"/> login
/// session. Mirrors <see cref="StaffRefreshToken"/> exactly, kept as a
/// separate entity (not a shared/discriminated one) for the same reason: a
/// real FK to <see cref="Customer"/>.
/// </summary>
public class CustomerRefreshToken : Entity
{
    public Guid CustomerId { get; private set; }

    /// <summary>
    /// SHA-256 hash of the raw token (see <see cref="HashToken"/>), never the
    /// raw value itself: the raw token only ever exists on the client, inside
    /// an HttpOnly cookie.
    /// </summary>
    public string TokenHash { get; private set; } = string.Empty;

    public DateTime ExpiresAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }

    public bool IsActive => RevokedAt is null && ExpiresAt > DateTime.UtcNow;

    // Parameterless constructor required by EF Core to materialize the entity
    private CustomerRefreshToken() { }

    private CustomerRefreshToken(Guid customerId, string tokenHash, DateTime expiresAt)
    {
        if(customerId == Guid.Empty)
            throw new ArgumentException("CustomerId cannot be empty.", nameof(customerId));
        if(string.IsNullOrWhiteSpace(tokenHash))
            throw new ArgumentException("TokenHash cannot be null or empty.", nameof(tokenHash));
        if(expiresAt <= DateTime.UtcNow)
            throw new ArgumentException("ExpiresAt must be in the future.", nameof(expiresAt));

        CustomerId = customerId;
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
        CreatedAt = DateTime.UtcNow;
    }

    public static CustomerRefreshToken Create(Guid customerId, string tokenHash, DateTime expiresAt) =>
        new CustomerRefreshToken(customerId, tokenHash, expiresAt);

    public void Revoke()
    {
        if(RevokedAt is not null)
            throw new ConflictException("Refresh token already revoked.");

        RevokedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deterministic, pure hash — see <see cref="StaffRefreshToken.HashToken"/>
    /// for the reasoning.
    /// </summary>
    public static string HashToken(string rawToken) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));
}
