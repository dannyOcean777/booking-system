using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Auth.Commands.LogoutStaff;

public record LogoutStaffCommand(string RefreshToken) : IRequest;
