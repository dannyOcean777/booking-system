using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Customers.Commands.UpdateCustomerContactInfo;

public record UpdateCustomerContactInfoCommand(Guid CustomerId, string Email, string Phone) : IRequest;
