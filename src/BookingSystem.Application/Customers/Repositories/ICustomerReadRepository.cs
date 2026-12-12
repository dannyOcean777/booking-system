using BookingSystem.Application.Customers.ReadModels;

namespace BookingSystem.Application.Customers.Repositories;

public interface ICustomerReadRepository
{
    Task<CustomerReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<CustomerReadModel>> GetAllAsync(bool? includeDeleted = null, CancellationToken cancellationToken = default);
}
