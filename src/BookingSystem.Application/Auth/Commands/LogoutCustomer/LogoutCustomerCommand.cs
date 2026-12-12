using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Auth.Commands.LogoutCustomer;

public record LogoutCustomerCommand(string RefreshToken) : IRequest;
