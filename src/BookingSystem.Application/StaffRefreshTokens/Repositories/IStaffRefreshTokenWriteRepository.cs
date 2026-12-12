using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.StaffRefreshTokens.Repositories;

// Write-only: a refresh token is never queried from the read side (no feature
// needs to list sessions) and is never replicated (see
// docker/write-init/01-create-publication.sql).
public interface IStaffRefreshTokenWriteRepository
{
    Task<Guid> AddAsync(StaffRefreshToken refreshToken, CancellationToken cancellationToken = default);
    Task<StaffRefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);
    Task UpdateAsync(StaffRefreshToken refreshToken, CancellationToken cancellationToken = default);
}
