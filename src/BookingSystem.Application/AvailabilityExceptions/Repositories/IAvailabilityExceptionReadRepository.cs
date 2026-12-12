using BookingSystem.Application.AvailabilityExceptions.ReadModels;

namespace BookingSystem.Application.AvailabilityExceptions.Repositories;

public interface IAvailabilityExceptionReadRepository
{
    Task<AvailabilityExceptionReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<AvailabilityExceptionReadModel>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(DateOnly date, CancellationToken cancellationToken = default);
}
