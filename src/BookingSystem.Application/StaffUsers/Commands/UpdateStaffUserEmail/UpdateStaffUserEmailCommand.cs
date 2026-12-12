using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.StaffUsers.Commands.UpdateStaffUserEmail;

public record UpdateStaffUserEmailCommand(Guid StaffUserId, string Email) : IRequest;
