using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Services.Commands.CreateService;
public record CreateServiceCommand(
    string Name, 
    int DurationInMinutes, 
    decimal Price, 
    string? Description = null) : IRequest<Guid>;