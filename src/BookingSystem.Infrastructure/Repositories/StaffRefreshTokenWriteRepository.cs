using BookingSystem.Application.StaffRefreshTokens.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public class StaffRefreshTokenWriteRepository : IStaffRefreshTokenWriteRepository
{
    private readonly WriteDbContext _dbContext;

    public StaffRefreshTokenWriteRepository(WriteDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<Guid> AddAsync(StaffRefreshToken refreshToken, CancellationToken cancellationToken = default)
    {
        await _dbContext.StaffRefreshTokens.AddAsync(refreshToken, cancellationToken);
        return refreshToken.Id;
    }

    public async Task<StaffRefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    {
        return await _dbContext.StaffRefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);
    }

    public Task UpdateAsync(StaffRefreshToken refreshToken, CancellationToken cancellationToken = default)
    {
        _dbContext.StaffRefreshTokens.Update(refreshToken);
        return Task.CompletedTask;
    }
}
