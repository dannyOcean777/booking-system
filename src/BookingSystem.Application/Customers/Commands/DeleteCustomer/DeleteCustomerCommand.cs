using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Customers.Commands.DeleteCustomer;

public record DeleteCustomerCommand(Guid CustomerId) : IRequest;
