using BookingSystem.Application.Customers.ReadModels;
using BookingSystem.Application.Customers.Repositories;
using BookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public class CustomerReadRepository : ICustomerReadRepository
{
    private readonly ReadDbContext _dbContext;

    public CustomerReadRepository(ReadDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<CustomerReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Customers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<CustomerReadModel>> GetAllAsync(bool? includeDeleted = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Customers.AsQueryable();

        if (includeDeleted != true)
            query = query.Where(c => c.DeletedAt == null);

        return await query.ToListAsync(cancellationToken);
    }
}
