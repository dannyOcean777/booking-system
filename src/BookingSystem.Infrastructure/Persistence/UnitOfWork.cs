using BookingSystem.Application.Common;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly WriteDbContext _context;
    private readonly IMediator _mediator;
    private readonly List<INotification> _domainEvents = new();

    public UnitOfWork(WriteDbContext context, IMediator mediator)
    {
        _context = context;
        _mediator = mediator;
    }

    public Task RegisterDomainEvents(IEnumerable<INotification> events)
    {
        _domainEvents.AddRange(events);
        return Task.CompletedTask;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.SaveChangesAsync(cancellationToken);

        foreach (var domainEvent in _domainEvents)
        {
            await _mediator.Publish(domainEvent, cancellationToken);
        }

        _domainEvents.Clear();

        return result;
    }

    public async Task BeginTransactionAsync() => await _context.Database.BeginTransactionAsync();
    public async Task CommitTransactionAsync() => await _context.Database.CommitTransactionAsync();
    public async Task RollbackTransactionAsync() => await _context.Database.RollbackTransactionAsync();
}
