namespace BookingSystem.Application.Common;

// Generates the raw, high-entropy refresh token string handed to the client.
// Hashing it before persisting is the caller's job (StaffRefreshToken.HashToken /
// CustomerRefreshToken.HashToken), not this port's — generation and hashing are
// separate concerns, same split as elsewhere (IPasswordHasher only hashes, never
// generates passwords).
public interface IRefreshTokenGenerator
{
    string GenerateToken();
}
