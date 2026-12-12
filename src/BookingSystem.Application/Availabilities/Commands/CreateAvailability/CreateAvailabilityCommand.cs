using BookingSystem.Domain.Enums;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Availabilities.Commands.CreateAvailability;


public record CreateAvailabilityCommand(
    Weekday Weekday,
    TimeOnly StartTime,
    TimeOnly EndTime ) : IRequest<Guid>;