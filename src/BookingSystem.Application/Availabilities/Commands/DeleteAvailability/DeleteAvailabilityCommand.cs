using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Availabilities.Commands.DeleteAvailability;

public record DeleteAvailabilityCommand(Guid AvailabilityId) : IRequest;
