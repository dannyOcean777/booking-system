using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.Services.Repositories;

public interface IServiceWriteRepository
{
    Task<Service?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Guid> AddAsync(Service service, CancellationToken cancellationToken = default);
    Task UpdateAsync(Service service, CancellationToken cancellationToken = default);
}
