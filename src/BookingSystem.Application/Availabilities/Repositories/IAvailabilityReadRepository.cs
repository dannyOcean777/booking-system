using BookingSystem.Application.Availabilities.ReadModels;
using BookingSystem.Domain.Enums;

namespace BookingSystem.Application.Availabilities.Repositories;

public interface IAvailabilityReadRepository
{
    Task<AvailabilityReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<AvailabilityReadModel>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<AvailabilityReadModel>> GetByWeekdayAsync(Weekday weekday, CancellationToken cancellationToken = default);
}
