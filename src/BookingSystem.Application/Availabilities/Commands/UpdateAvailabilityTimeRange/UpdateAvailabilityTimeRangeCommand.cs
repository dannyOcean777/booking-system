using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Availabilities.Commands.UpdateAvailabilityTimeRange;


public record UpdateAvailabilityTimeRangeCommand(Guid Id, TimeOnly StartTime, TimeOnly EndTime) : IRequest;