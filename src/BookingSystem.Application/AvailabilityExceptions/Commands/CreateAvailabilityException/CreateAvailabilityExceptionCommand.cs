using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.AvailabilityExceptions.Commands.CreateAvailabilityException;

public record CreateAvailabilityExceptionCommand(DateOnly Date, string? Reason) : IRequest<Guid>;