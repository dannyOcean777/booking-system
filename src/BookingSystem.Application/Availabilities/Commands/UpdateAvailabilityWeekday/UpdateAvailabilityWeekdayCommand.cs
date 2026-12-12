using BookingSystem.Domain.Enums;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Availabilities.Commands.UpdateAvailabilityWeekday;

public record UpdateAvailabilityWeekdayCommand(Guid AvailabilityId, Weekday Weekday) : IRequest;
