using BookingSystem.Application.Appointments.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public class AppointmentWriteRepository : IAppointmentWriteRepository
{
    private readonly WriteDbContext _dbContext;

    public AppointmentWriteRepository(WriteDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<Appointment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Appointments.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<Guid> AddAsync(Appointment appointment, CancellationToken cancellationToken = default)
    {
        await _dbContext.Appointments.AddAsync(appointment, cancellationToken);
        return appointment.Id;
    }

    public Task UpdateAsync(Appointment appointment, CancellationToken cancellationToken = default)
    {
        _dbContext.Appointments.Update(appointment);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<Appointment>> GetByDateAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Appointments
            .Where(a => a.Date == date)
            .ToListAsync(cancellationToken);
    }
}
