using BookingSystem.Application.Auth;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Auth.Commands.RefreshStaffToken;

public record RefreshStaffTokenCommand(string RefreshToken) : IRequest<AuthResult>;
