using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.AvailabilityExceptions.Commands.UpdateAvailabilityExceptionReason;
public record UpdateAvailabilityExceptionReasonCommand(Guid AvailabilityId, string? Reason) : IRequest;