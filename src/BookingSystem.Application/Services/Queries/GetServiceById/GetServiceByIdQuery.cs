using BookingSystem.Application.Services.ReadModels;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Services.Queries.GetServiceById;
public record GetServiceByIdQuery(Guid Id) : IRequest<ServiceReadModel>;