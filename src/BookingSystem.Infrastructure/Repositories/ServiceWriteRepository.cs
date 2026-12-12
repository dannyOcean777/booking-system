using BookingSystem.Application.Services.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Infrastructure.Persistence;

namespace BookingSystem.Infrastructure.Repositories;

public class ServiceWriteRepository : IServiceWriteRepository
{
    private readonly WriteDbContext _dbContext;

    public ServiceWriteRepository(WriteDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<Service?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Services.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<Guid> AddAsync(Service service, CancellationToken cancellationToken = default)
    {
        await _dbContext.Services.AddAsync(service, cancellationToken);
        return service.Id;
    }

    public Task UpdateAsync(Service service, CancellationToken cancellationToken = default)
    {
        _dbContext.Services.Update(service);
        return Task.CompletedTask;
    }
}
