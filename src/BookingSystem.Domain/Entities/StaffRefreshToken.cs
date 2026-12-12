using System.Security.Cryptography;
using System.Text;
using BookingSystem.Domain.Common;
using BookingSystem.Domain.Exceptions;

namespace BookingSystem.Domain.Entities;

/// <summary>
/// One row per issued refresh token for a <see cref="StaffUser"/> login
/// session. A login or a refresh never updates an existing row in place
/// (other than <see cref="Revoke"/>): each one creates a brand new token,
/// so a stolen-and-reused token is detectable (it would already be
/// revoked). Kept as its own entity rather than a shared/discriminated
/// one with <see cref="CustomerRefreshToken"/>: a real FK to
/// <see cref="StaffUser"/> is possible this way, consistent with how FKs
/// are used everywhere else in this project.
/// </summary>
public class StaffRefreshToken : Entity
{
    public Guid StaffUserId { get; private set; }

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
    private StaffRefreshToken() { }

    private StaffRefreshToken(Guid staffUserId, string tokenHash, DateTime expiresAt)
    {
        if(staffUserId == Guid.Empty)
            throw new ArgumentException("StaffUserId cannot be empty.", nameof(staffUserId));
        if(string.IsNullOrWhiteSpace(tokenHash))
            throw new ArgumentException("TokenHash cannot be null or empty.", nameof(tokenHash));
        if(expiresAt <= DateTime.UtcNow)
            throw new ArgumentException("ExpiresAt must be in the future.", nameof(expiresAt));

        StaffUserId = staffUserId;
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
        CreatedAt = DateTime.UtcNow;
    }

    public static StaffRefreshToken Create(Guid staffUserId, string tokenHash, DateTime expiresAt) =>
        new StaffRefreshToken(staffUserId, tokenHash, expiresAt);

    public void Revoke()
    {
        if(RevokedAt is not null)
            throw new ConflictException("Refresh token already revoked.");

        RevokedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deterministic, pure hash — no external dependency needed (same
    /// reasoning as <c>WeekdayExtensions</c>), unlike password hashing which
    /// needs a slow, salted algorithm and therefore lives behind a port
    /// implemented in Infrastructure. A refresh token is already
    /// high-entropy random data generated outside the Domain, so a plain
    /// fast hash is enough here, only to avoid storing the raw value.
    /// </summary>
    public static string HashToken(string rawToken) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));
}
