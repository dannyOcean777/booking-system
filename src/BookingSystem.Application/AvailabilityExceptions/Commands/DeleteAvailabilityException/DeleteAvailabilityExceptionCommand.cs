using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.AvailabilityExceptions.Commands.DeleteAvailabilityException;

public record DeleteAvailabilityExceptionCommand(Guid AvailabilityExceptionId) : IRequest;
