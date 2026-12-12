using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Services.Commands.UpdateServiceDescription;

public record UpdateServiceDescriptionCommand(Guid Id, string? Description) : IRequest;
