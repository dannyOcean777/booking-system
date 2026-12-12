using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Customers.Commands.CreateCustomer;

public record CreateCustomerCommand(string Name, string Surname, string Email, string Phone, string Password) : IRequest<Guid>;
