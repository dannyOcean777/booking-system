using BookingSystem.Application.Customers.ReadModels;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Customers.Queries.GetCustomerById;

public record GetCustomerByIdQuery(Guid CustomerId) : IRequest<CustomerReadModel>;
