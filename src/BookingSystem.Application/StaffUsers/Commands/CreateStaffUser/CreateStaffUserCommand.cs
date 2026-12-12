using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.StaffUsers.Commands.CreateStaffUser;

public record CreateStaffUserCommand(string Email, string Password) : IRequest<Guid>;
