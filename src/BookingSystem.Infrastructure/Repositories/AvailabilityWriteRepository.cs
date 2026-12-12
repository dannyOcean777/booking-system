using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;
using BookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public class AvailabilityWriteRepository : IAvailabilityWriteRepository
{
    private readonly WriteDbContext _dbContext;

    public AvailabilityWriteRepository(WriteDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<Availability?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Availabilities.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<IEnumerable<Availability>> GetByWeekdayAsync(Weekday weekday, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Availabilities
            .Where(a => a.Weekday == weekday)
            .ToListAsync(cancellationToken);
    }

    public async Task<Guid> AddAsync(Availability availability, CancellationToken cancellationToken = default)
    {
        await _dbContext.Availabilities.AddAsync(availability, cancellationToken);
        return availability.Id;
    }

    public Task UpdateAsync(Availability availability, CancellationToken cancellationToken = default)
    {
        _dbContext.Availabilities.Update(availability);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var availability = await _dbContext.Availabilities.FindAsync(new object[] { id }, cancellationToken);
        if (availability is not null)
            _dbContext.Availabilities.Remove(availability);
    }
}
