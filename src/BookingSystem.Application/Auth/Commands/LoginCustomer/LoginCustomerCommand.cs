using BookingSystem.Application.Auth;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Auth.Commands.LoginCustomer;

public record LoginCustomerCommand(string Email, string Password) : IRequest<AuthResult>;
