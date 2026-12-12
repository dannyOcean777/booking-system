using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.Appointments.Repositories;

public interface IAppointmentWriteRepository
{
    Task<Appointment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Guid> AddAsync(Appointment appointment, CancellationToken cancellationToken = default);
    Task UpdateAsync(Appointment appointment, CancellationToken cancellationToken = default);

    // Used to reject booking/rescheduling an appointment that overlaps an existing one.
    Task<IEnumerable<Appointment>> GetByDateAsync(DateOnly date, CancellationToken cancellationToken = default);
}
