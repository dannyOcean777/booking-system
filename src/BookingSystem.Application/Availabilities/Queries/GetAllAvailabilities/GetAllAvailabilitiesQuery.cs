using BookingSystem.Application.Availabilities.ReadModels;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Availabilities.Queries.GetAllAvailabilities;

public record GetAllAvailabilitiesQuery() : IRequest<IEnumerable<AvailabilityReadModel>>;