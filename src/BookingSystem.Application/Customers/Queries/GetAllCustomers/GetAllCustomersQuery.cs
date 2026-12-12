using BookingSystem.Application.Customers.ReadModels;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Customers.Queries.GetAllCustomers;

/// <summary>
/// <paramref name="IncludeDeleted"/>: <c>null</c> (default) returns only
/// active customers, <c>false</c> is equivalent, <c>true</c> also returns
/// soft-deleted ones. Three-valued rather than a plain <c>bool</c> so the
/// default can read as "active only" without callers having to pass
/// <c>false</c> explicitly.
/// </summary>
public record GetAllCustomersQuery(bool? IncludeDeleted = null) : IRequest<IEnumerable<CustomerReadModel>>;
