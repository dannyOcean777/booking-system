using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Services.Commands.UpdateServicePrice;

public record UpdateServicePriceCommand(Guid Id, decimal Price) : IRequest;
