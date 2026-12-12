using BookingSystem.Application.Auth;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Auth.Commands.RefreshCustomerToken;

public record RefreshCustomerTokenCommand(string RefreshToken) : IRequest<AuthResult>;
