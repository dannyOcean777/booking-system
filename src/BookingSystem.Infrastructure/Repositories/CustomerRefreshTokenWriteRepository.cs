using BookingSystem.Application.CustomerRefreshTokens.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public class CustomerRefreshTokenWriteRepository : ICustomerRefreshTokenWriteRepository
{
    private readonly WriteDbContext _dbContext;

    public CustomerRefreshTokenWriteRepository(WriteDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<Guid> AddAsync(CustomerRefreshToken refreshToken, CancellationToken cancellationToken = default)
    {
        await _dbContext.CustomerRefreshTokens.AddAsync(refreshToken, cancellationToken);
        return refreshToken.Id;
    }

    public async Task<CustomerRefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    {
        return await _dbContext.CustomerRefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);
    }

    public Task UpdateAsync(CustomerRefreshToken refreshToken, CancellationToken cancellationToken = default)
    {
        _dbContext.CustomerRefreshTokens.Update(refreshToken);
        return Task.CompletedTask;
    }
}
