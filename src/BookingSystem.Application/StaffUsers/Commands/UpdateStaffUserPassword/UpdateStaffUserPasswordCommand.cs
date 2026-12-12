using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.StaffUsers.Commands.UpdateStaffUserPassword;

/// <summary>
/// Requires <see cref="CurrentPassword"/>, not just <see cref="NewPassword"/>:
/// the handler verifies it against the stored hash before allowing the
/// change, so a stolen/active session alone isn't enough to take over the
/// account.
/// </summary>
public record UpdateStaffUserPasswordCommand(Guid StaffUserId, string CurrentPassword, string NewPassword) : IRequest;
