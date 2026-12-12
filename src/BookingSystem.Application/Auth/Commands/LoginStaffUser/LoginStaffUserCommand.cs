using BookingSystem.Application.Auth;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Auth.Commands.LoginStaffUser;

public record LoginStaffUserCommand(string Email, string Password) : IRequest<AuthResult>;
