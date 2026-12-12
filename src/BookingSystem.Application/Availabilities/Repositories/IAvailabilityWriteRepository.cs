using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;

namespace BookingSystem.Application.Availabilities.Repositories;

public interface IAvailabilityWriteRepository
{
    Task<Availability?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    // Used to check for overlapping windows before create/update, and by the
    // free-slot calculation.
    Task<IEnumerable<Availability>> GetByWeekdayAsync(Weekday weekday, CancellationToken cancellationToken = default);
    Task<Guid> AddAsync(Availability availability, CancellationToken cancellationToken = default);
    Task UpdateAsync(Availability availability, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
