using BookingSystem.Application.AvailabilityExceptions.ReadModels;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.AvailabilityExceptions.Queries.GetAllAvailabilityExceptions;

public record GetAllAvailabilityExceptionsQuery : IRequest<IEnumerable<AvailabilityExceptionReadModel>>;
