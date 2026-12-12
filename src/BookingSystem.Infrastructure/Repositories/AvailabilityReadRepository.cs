using BookingSystem.Application.Availabilities.ReadModels;
using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Domain.Enums;
using BookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public class AvailabilityReadRepository : IAvailabilityReadRepository
{
    private readonly ReadDbContext _dbContext;

    public AvailabilityReadRepository(ReadDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<AvailabilityReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Availabilities.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<AvailabilityReadModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Availabilities.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<AvailabilityReadModel>> GetByWeekdayAsync(Weekday weekday, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Availabilities
            .Where(a => a.Weekday == weekday)
            .ToListAsync(cancellationToken);
    }
}
