using BookingSystem.Application.Services.ReadModels;
using BookingSystem.Application.Services.Repositories;
using BookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public class ServiceReadRepository : IServiceReadRepository
{
    private readonly ReadDbContext _dbContext;

    public ServiceReadRepository(ReadDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<ServiceReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Services.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<ServiceReadModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Services.ToListAsync(cancellationToken);
    }
}
