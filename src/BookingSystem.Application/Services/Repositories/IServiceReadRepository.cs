using BookingSystem.Application.Services.ReadModels;

namespace BookingSystem.Application.Services.Repositories;

public interface IServiceReadRepository
{
    Task<ServiceReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<ServiceReadModel>> GetAllAsync(CancellationToken cancellationToken = default);
}
