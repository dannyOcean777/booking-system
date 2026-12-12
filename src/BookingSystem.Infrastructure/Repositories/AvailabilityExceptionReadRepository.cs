using BookingSystem.Application.AvailabilityExceptions.ReadModels;
using BookingSystem.Application.AvailabilityExceptions.Repositories;
using BookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public class AvailabilityExceptionReadRepository : IAvailabilityExceptionReadRepository
{
    private readonly ReadDbContext _dbContext;

    public AvailabilityExceptionReadRepository(ReadDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<AvailabilityExceptionReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.AvailabilityExceptions.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<AvailabilityExceptionReadModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.AvailabilityExceptions.ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        return await _dbContext.AvailabilityExceptions.AnyAsync(e => e.Date == date, cancellationToken);
    }
}
