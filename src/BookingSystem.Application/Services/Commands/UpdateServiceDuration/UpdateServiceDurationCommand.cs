using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Services.Commands.UpdateServiceDuration;

public record UpdateServiceDurationCommand(Guid Id, int DurationInMinutes) : IRequest;
