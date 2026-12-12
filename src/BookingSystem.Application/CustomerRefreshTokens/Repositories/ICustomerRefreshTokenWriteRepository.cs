using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.CustomerRefreshTokens.Repositories;

// Write-only: a refresh token is never queried from the read side (no feature
// needs to list sessions) and is never replicated (see
// docker/write-init/01-create-publication.sql).
public interface ICustomerRefreshTokenWriteRepository
{
    Task<Guid> AddAsync(CustomerRefreshToken refreshToken, CancellationToken cancellationToken = default);
    Task<CustomerRefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);
    Task UpdateAsync(CustomerRefreshToken refreshToken, CancellationToken cancellationToken = default);
}
