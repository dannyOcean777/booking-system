using BookingSystem.Application.Appointments.ReadModels;
using BookingSystem.Application.Appointments.Repositories;
using BookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public class AppointmentReadRepository : IAppointmentReadRepository
{
    private readonly ReadDbContext _dbContext;

    public AppointmentReadRepository(ReadDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<AppointmentReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Appointments.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<AppointmentReadModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Appointments.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<AppointmentReadModel>> GetByDateAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Appointments
            .Where(a => a.Date == date)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<AppointmentReadModel>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Appointments
            .Where(a => a.CustomerId == customerId)
            .ToListAsync(cancellationToken);
    }
}
