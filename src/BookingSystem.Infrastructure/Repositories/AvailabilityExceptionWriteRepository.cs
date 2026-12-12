using BookingSystem.Application.AvailabilityExceptions.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public class AvailabilityExceptionWriteRepository : IAvailabilityExceptionWriteRepository
{
    private readonly WriteDbContext _dbContext;

    public AvailabilityExceptionWriteRepository(WriteDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<AvailabilityException?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.AvailabilityExceptions.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<Guid> AddAsync(AvailabilityException availabilityException, CancellationToken cancellationToken = default)
    {
        await _dbContext.AvailabilityExceptions.AddAsync(availabilityException, cancellationToken);
        return availabilityException.Id;
    }

    public Task UpdateAsync(AvailabilityException availabilityException, CancellationToken cancellationToken = default)
    {
        _dbContext.AvailabilityExceptions.Update(availabilityException);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var availabilityException = await _dbContext.AvailabilityExceptions.FindAsync(new object[] { id }, cancellationToken);
        if (availabilityException is not null)
            _dbContext.AvailabilityExceptions.Remove(availabilityException);
    }

    public async Task<bool> ExistsAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        return await _dbContext.AvailabilityExceptions.AnyAsync(e => e.Date == date, cancellationToken);
    }
}
