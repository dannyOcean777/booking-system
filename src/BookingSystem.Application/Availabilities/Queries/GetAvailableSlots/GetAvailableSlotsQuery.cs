using BookingSystem.Application.Availabilities.ReadModels;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Availabilities.Queries.GetAvailableSlots;

public record GetAvailableSlotsQuery(Guid ServiceId, DateOnly Date) : IRequest<IEnumerable<AvailableSlotReadModel>>;
