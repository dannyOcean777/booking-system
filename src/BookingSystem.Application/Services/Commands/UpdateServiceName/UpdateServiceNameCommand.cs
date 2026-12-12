using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Services.Commands.UpdateServiceName;
public record UpdateServiceNameCommand(Guid Id, string Name) : IRequest;