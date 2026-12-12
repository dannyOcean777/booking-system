using BookingSystem.Application.StaffUsers.ReadModels;
using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public class StaffUserReadRepository : IStaffUserReadRepository
{
    private readonly ReadDbContext _dbContext;

    public StaffUserReadRepository(ReadDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<StaffUserReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.StaffUsers.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<StaffUserReadModel?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbContext.StaffUsers.FirstOrDefaultAsync(s => s.Email == email, cancellationToken);
    }
}
