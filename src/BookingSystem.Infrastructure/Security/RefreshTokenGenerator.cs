using System.Security.Cryptography;
using BookingSystem.Application.Common;

namespace BookingSystem.Infrastructure.Security;

// 32 bytes (256 bits) of cryptographically random data, base64url-encoded:
// high enough entropy that guessing a valid refresh token is infeasible.
// Hashing it before persisting is the caller's job (see
// StaffRefreshToken.HashToken/CustomerRefreshToken.HashToken in the Domain) —
// this type only ever produces the raw value handed to the client.
public class RefreshTokenGenerator : IRefreshTokenGenerator
{
    public string GenerateToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(bytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }
}
