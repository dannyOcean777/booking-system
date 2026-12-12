using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public class StaffUserWriteRepository : IStaffUserWriteRepository
{
    private readonly WriteDbContext _dbContext;

    public StaffUserWriteRepository(WriteDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<StaffUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.StaffUsers.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<StaffUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbContext.StaffUsers.FirstOrDefaultAsync(s => s.Email == email, cancellationToken);
    }

    public async Task<StaffUser?> GetSingleAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.StaffUsers.SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<Guid> AddAsync(StaffUser staffUser, CancellationToken cancellationToken = default)
    {
        await _dbContext.StaffUsers.AddAsync(staffUser, cancellationToken);
        return staffUser.Id;
    }

    public Task UpdateAsync(StaffUser staffUser, CancellationToken cancellationToken = default)
    {
        _dbContext.StaffUsers.Update(staffUser);
        return Task.CompletedTask;
    }
}
