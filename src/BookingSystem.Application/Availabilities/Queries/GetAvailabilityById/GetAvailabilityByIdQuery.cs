using BookingSystem.Application.Availabilities.ReadModels;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Availabilities.Queries.GetAvailabilityById;
public record GetAvailabilityByIdQuery(Guid AvailabilityId) : IRequest<AvailabilityReadModel>;