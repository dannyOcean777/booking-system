using BookingSystem.Application.Services.ReadModels;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Services.Queries.GetAllServices;

public record GetAllServicesQuery : IRequest<IEnumerable<ServiceReadModel>>;
