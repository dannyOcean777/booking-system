using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Common;

public interface IUnitOfWork
{
    Task RegisterDomainEvents(IEnumerable<INotification> events);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
