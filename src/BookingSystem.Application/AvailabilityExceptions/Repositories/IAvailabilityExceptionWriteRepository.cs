using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.AvailabilityExceptions.Repositories;

public interface IAvailabilityExceptionWriteRepository
{
    Task<AvailabilityException?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Guid> AddAsync(AvailabilityException availabilityException, CancellationToken cancellationToken = default);
    Task UpdateAsync(AvailabilityException availabilityException, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    // Used to reject booking/rescheduling an appointment on a day the business is closed.
    Task<bool> ExistsAsync(DateOnly date, CancellationToken cancellationToken = default);
}
